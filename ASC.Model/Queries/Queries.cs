using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using ASC.Model.Models;

namespace ASC.Model.Queries
{
    public static class Queries
    {
        public static Expression<Func<ServiceRequest, bool>> GetDashboardQuery(
            DateTime? requestedDate,
            List<string> status = null,
            string email = "",
            string serviceEngineerEmail = "")
        {
            Expression<Func<ServiceRequest, bool>> query = u => true;

            // Date filter
            if (requestedDate.HasValue)
            {
                query = query.AndAlso(u =>
                    u.RequestedDate.HasValue &&
                    u.RequestedDate.Value >= requestedDate.Value);
            }

            // Email filter
            if (!string.IsNullOrWhiteSpace(email))
            {
                query = query.AndAlso(u => u.PartitionKey == email);
            }

            if (!string.IsNullOrWhiteSpace(serviceEngineerEmail))
            {
                query = query.AndAlso(u => u.PartitionKey == serviceEngineerEmail);
            }

            // Status filter
            if (status != null && status.Any())
            {
                Expression<Func<ServiceRequest, bool>> statusQuery = u => false;

                foreach (var s in status)
                {
                    statusQuery = statusQuery.OrElse(u => u.Status == s);
                }

                query = query.AndAlso(statusQuery);
            }

            return query;
        }
    }

    // ===== SAFE EXTENSION METHODS (NO UTILITIES NEEDED) =====
    public static class ExpressionExtensions
    {
        public static Expression<Func<T, bool>> AndAlso<T>(
            this Expression<Func<T, bool>> expr1,
            Expression<Func<T, bool>> expr2)
        {
            var param = Expression.Parameter(typeof(T));

            var body = Expression.AndAlso(
                Expression.Invoke(expr1, param),
                Expression.Invoke(expr2, param)
            );

            return Expression.Lambda<Func<T, bool>>(body, param);
        }

        public static Expression<Func<T, bool>> OrElse<T>(
            this Expression<Func<T, bool>> expr1,
            Expression<Func<T, bool>> expr2)
        {
            var param = Expression.Parameter(typeof(T));

            var body = Expression.OrElse(
                Expression.Invoke(expr1, param),
                Expression.Invoke(expr2, param)
            );

            return Expression.Lambda<Func<T, bool>>(body, param);
        }
    }
}