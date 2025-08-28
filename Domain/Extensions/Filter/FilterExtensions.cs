
using CleanBase.Core.CustomAttribute;
using CleanBase.Core.Entities.Base;
using System.Reflection;

namespace Domain.Extensions.Filter
{
    public static class FilterExtensions
    {
        public static Dictionary<string, object> GetFilterPropertiesWithValues(this IFilterRequestBase filter)
        {
            var result = new Dictionary<string, object>();

            var properties = filter.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var property in properties)
            {
                var filterFieldAttribute = property.GetCustomAttribute<FilterFieldAttribute>();

                if (filterFieldAttribute == null) continue;

                var value = property.GetValue(filter);

                if (value == null || (value is IEnumerable<string> collection && !collection.Any())) continue;

                var propertyName = filterFieldAttribute.BindingField ?? property.Name;

                result.Add(propertyName, value);
            }

            return result;
        }
    }
}
