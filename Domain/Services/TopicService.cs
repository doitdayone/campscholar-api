using CleanBase.Core.Data.Repositories;
using CleanBase.Core.Data.UnitOfWorks;
using CleanBase.Core.Domain.Domain.Services.GenericBase;
using CleanBase.Core.Domain.Exceptions;
using CleanBase.Core.Domain.Extension;
using CleanBase.Core.Domain.Generic;
using CleanBase.Core.Extensions;
using CleanBase.Core.Filter;
using CleanBase.Core.Services.Core.Base;
using Core.Entities;
using Core.Services;
using Core.ViewModels.Requests.Topic;
using Core.ViewModels.Responses.Topic;
using Domain.Extensions.Linq;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Domain.Services
{
    public class TopicService : ServiceBase<Topic, TopicRequest, TopicResponse, GetAllTopicRequest>, ITopicService
    {
        private readonly IRepository<ClassroomTopic> _classroomTopicRepository;
        private readonly IFilterFactory _filterFactory;

        public TopicService(ICoreProvider coreProvider, IUnitOfWork unitOfWork, IFilterFactory filterFactory) : base(coreProvider, unitOfWork)
        {
            _classroomTopicRepository = unitOfWork.GetRepositoryByEntityType<ClassroomTopic>();
            _filterFactory = filterFactory;
        }

        protected override Expression<Func<Topic, bool>> GetFilterExpressionForGetAll(GetAllTopicRequest request)
        {
            var query = base.GetFilterExpressionForGetAll(request);
            var filters = request.Filter.BuildFiltersSafely(_filterFactory);

            foreach (var filter in filters)
            {
                var filterExpression = filter.BuildExpression<Topic>();
                query = query == null
                    ? filterExpression
                    : query.AndAlso(filterExpression);
            }

            return query;
        }

        public async Task<TopicResponse> CreateOrUpdateAsync(TopicRequest request)
        {
            var authorId = IdentityProvider.Identity.UserId;

            if (request.Name == null) throw new DomainException("Topic name should not be empty");
            if (request!.Id is not null)
            {
                var existingTopic = await Repository.FindAsync(request.Id);
                if (existingTopic is not null &&
                    existingTopic.AuthorId == authorId)
                {
                    existingTopic.Name = request.Name;
                    await Repository.UpdateAsync(existingTopic);
                }
                await UnitOfWork.SaveChangesAsync();
                return Mapper.Map<TopicResponse>(existingTopic);
            }

            var newTopic = Mapper.Map<Topic>(request);
            newTopic.AuthorId = authorId;

            await Repository.AddAsync(newTopic);
            await UnitOfWork.SaveChangesAsync();
            return Mapper.Map<TopicResponse>(newTopic);
        }

        public async Task<bool> DeActiveTopicAsync(Guid id)
        {
            var existingTopic = await Repository.FindAsync(id);
            if (existingTopic?.AuthorId == IdentityProvider.Identity.UserId)
            {
                await Repository.DeleteAsync(existingTopic);
                await UnitOfWork.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<List<TopicResponse>> GetTopicsByClassroomAsync(Guid classroomId)
        {
            var topicIds = _classroomTopicRepository.Where(ct => ct.ClassroomId == classroomId)
                    .Select(ct => ct.TopicId);
            var topics = await Repository.Where(t => topicIds.Contains(t.Id)).Include(t => t.Problems).ToListAsync();
            return Mapper.Map<List<TopicResponse>>(topics);
        }

        public async Task<ListResult<TopicResponse>> GetTopicsByInstructorAsync(Guid instructorId, GetAllTopicRequest request)
        {
            IQueryable<Topic> query = (await Repository.GetAllAsync())
                .Where(t => t.CreatedBy == instructorId)
                .Include(p => p.Author!)
                .Include(p => p.Problems);

            var result = await FilterTopics(query, request);
            var topics = await result.Queryable.ToListAsync();

            var listResult = new ListResult<Topic>(topics, result.TotalCount);
            return Mapper.Map<ListResult<TopicResponse>>(listResult);
        }

        public async Task<TopicResponse?> GetTopicDetailsByIdAsync(Guid id)
        {
            var topic = await Repository.Where(t => t.Id == id).Include(t => t.Problems).FirstOrDefaultAsync();
            return Mapper.Map<TopicResponse?>(topic);
        }

        private async Task<(IQueryable<Topic> Queryable, int TotalCount)> FilterTopics(IQueryable<Topic> query, GetAllTopicRequest request)
        {
            var baseFilter = GetFilterExpressionForGetAll(request);
            query = query.Where(baseFilter);

            request.Asc ??= false;

            query = string.IsNullOrEmpty(request.SortField)
                        ? query.OrderByDescending(p => p.CreatedDate)
                        : query.OrderDynamic(request.SortField, request.Asc.Value);

            var totalCount = await query.CountAsync();

            if (request.PageIndex is not null && request.PageSize > 0)
            {
                var skip = (request.PageIndex - 1) * request.PageSize;
                skip = Math.Max(0, skip.Value);
                query = query.Skip(skip.Value).Take(request.PageSize);
            }

            return (query, totalCount);
        }

        public async Task<ListResult<TopicResponse>> GetAssignableTopicsAsync(Guid classroomId, GetAllTopicRequest request)
        {
            var userId = IdentityProvider.Identity.UserId;

            IQueryable<Guid> existingInClassroomTopicIds = (await _classroomTopicRepository.GetAllAsync())
                .Where(ct => ct.ClassroomId == classroomId)
                .Select(ct => ct.TopicId);

            IQueryable<Topic> query = (await Repository.GetAllAsync())
                .Where(t => t.CreatedBy == userId && !existingInClassroomTopicIds.Contains(t.Id))
                .Include(p => p.Author!)
                .Include(p => p.Problems);

            var result = await FilterTopics(query, request);
            var topics = await result.Queryable.ToListAsync();

            return Mapper.Map<ListResult<TopicResponse>>(new ListResult<Topic>(topics, result.TotalCount));
        }
    }
}
