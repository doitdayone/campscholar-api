using Core.Entities;
using Core.Identity.Constants.Authorization;
using Core.IdentityServer.Constants.Authorization;
using IdentityModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SystemConstant = Core.Constants.System;

namespace Infrastructure.Context
{
    public class AppDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
    {
        private const string _adminPassword = "THHuog56Oxl8I19dpy44AP1E5";

        public DbSet<SubmissionHistory> SubmissionHistory { get; set; }
        public DbSet<Notification> Notification { get; set; }
        public DbSet<NotificationMapping> NotificationMapping { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
           : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseNpgsql("NPGCNTSTRING");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            SeedData(ref modelBuilder);
            ConfigureEntity(ref modelBuilder);
        }

        private void SeedData(ref ModelBuilder modelBuilder)
        {
            var user = new User
            {
                Id = new Guid(SystemConstant.AdminId),
                Name = "FPTU admin",
                Code = "fptu_admin",
                Email = "admin@fpt.edu.vn",
                InitialPassword = _adminPassword,
                NormalizedEmail = "ADMIN@FPT.EDU.VN",
                UserName = "FPTU admin",
                NormalizedUserName = "FPTU ADMIN",
                SecurityStamp = "4adc6db7-2d45-40dc-833e-7899b48199da",
                ConcurrencyStamp = "3de6fb89-2f36-44d2-b019-ae0e7dbf979a"
            };

            var password = new PasswordHasher<User>();
            user.PasswordHash = password.HashPassword(user, _adminPassword);

            modelBuilder.Entity<User>().HasData(user);

            modelBuilder.Entity<IdentityUserClaim<Guid>>().HasData([
                new IdentityUserClaim<Guid>{
                    Id = 1,
                    UserId = user.Id,
                    ClaimType = "USER_ID",
                    ClaimValue = user.Id.ToString()
                },
                new IdentityUserClaim<Guid>
                {
                    Id = 2,
                    UserId = user.Id,
                    ClaimType = "PREFERRED_USERNAME",
                    ClaimValue = user.Code
                },
                new IdentityUserClaim<Guid>
                {
                    Id = 3,
                    UserId = user.Id,
                    ClaimType = JwtClaimTypes.IdentityProvider,
                    ClaimValue = IdentityProvider.Local
                },
                new IdentityUserClaim<Guid>
                {
                    Id = 4,
                    UserId = user.Id,
                    ClaimType = JwtClaimTypes.Name,
                    ClaimValue = user.Name
                },
                new IdentityUserClaim<Guid>
                {
                    Id = 5,
                    UserId = user.Id,
                    ClaimType = JwtClaimTypes.Email,
                    ClaimValue = user.Email
                },
                new IdentityUserClaim<Guid>
                {
                    Id = 6,
                    UserId = user.Id,
                    ClaimType = JwtClaimTypes.Scope,
                    ClaimValue = ApiScope.AdminRead
                },
                new IdentityUserClaim<Guid>
                {
                    Id = 7,
                    UserId = user.Id,
                    ClaimType = JwtClaimTypes.Scope,
                    ClaimValue = ApiScope.AdminWrite
                },
                new IdentityUserClaim<Guid>
                {
                    Id = 8,
                    UserId = user.Id,
                    ClaimType = JwtClaimTypes.Scope,
                    ClaimValue = ApiScope.AdminUpdate
                },
                new IdentityUserClaim<Guid>
                {
                    Id = 9,
                    UserId = user.Id,
                    ClaimType = JwtClaimTypes.Scope,
                    ClaimValue = ApiScope.AdminUpdate
                },
                ]);
        }

        private void ConfigureEntity(ref ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Contest>().Property(c => c.Name).IsRequired();

            modelBuilder.Entity<Collaboration>()
               .HasKey(ctr => new { ctr.ContestId, ctr.CollaboratorId });

            modelBuilder.Entity<ClassroomTopic>()
               .HasKey(ctr => new { ctr.ClassroomId, ctr.TopicId });

            modelBuilder.Entity<ClassroomStudent>()
               .HasKey(ctr => new { ctr.ClassroomId, ctr.StudentId });

            modelBuilder.Entity<ProblemCategory>()
               .HasKey(pc => new { pc.ProblemId, pc.CategoryId });

            modelBuilder.Entity<TeamInvolvement>()
               .HasKey(ti => new { ti.TeamId, ti.MemberId });

            modelBuilder.Entity<UserAchievement>()
               .HasKey(ti => new { ti.UserId, ti.AchievementId });

            modelBuilder.Entity<Achievement>()
               .HasDiscriminator<string>("Discriminator")
               .HasValue<Achievement>("Achievement")
               .HasValue<ScoreAchievement>("ScoreAchievement")
               .HasValue<ContestAchievement>("ContestAchievement");

            modelBuilder.Entity<Problem>()
                .HasDiscriminator<string>("Discriminator")
                .HasValue<Problem>("Problem")
                .HasValue<ProblemInClassroom>("ProblemInClassroom")
                .HasValue<ProblemInContest>("ProblemInContest");

            modelBuilder.Entity<Submission>()
                 .HasOne(u => u.Problem)
                 .WithMany(p => p.Submissions)
                 .HasForeignKey(s => s.ProblemId)
                 .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Submission>()
                 .HasOne(u => u.Grading)
                 .WithOne(p => p.Submission)
                 .HasForeignKey<Grading>(p => p.SubmissionId)
                 .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProblemInClassroom>()
                .HasOne(pc => pc.Parent)
                .WithMany(p => p.ProblemInClassrooms)
                .HasForeignKey(pc => pc.ParentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ProblemInClassroom>()
                .HasOne(pc => pc.Topic)
                .WithMany(p => p.Problems)
                .HasForeignKey(pc => pc.TopicId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProblemInContest>()
                .HasOne(d => d.Parent)
                .WithMany(e => e.ProblemInContests)
                .HasForeignKey(d => d.ParentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ProblemInContest>()
                .HasOne(d => d.Contest)
                .WithMany(e => e.Problems)
                .HasForeignKey(d => d.ContestId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<NotificationMapping>()
                .HasKey(c => new { c.NotificationId, c.ReceiverId });
        }
    }
}
