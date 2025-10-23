using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presistence.Repositories
{
    internal static class SpecificationEvluator
    {
      public static IQueryable<TEntity> CreateQuery<TEntity,TKey>(IQueryable<TEntity>inputQuery, 
          ISpecification<TEntity,TKey>specification) where TEntity : BaseEntity<TKey>
        {
            var query = inputQuery;

            if (specification.Criteria != null ) 
            {
                query = query.Where(specification.Criteria); 
            }
            if (specification.Criteria != null&&specification.IncludExpressions.Count()>0) 
            {
                //foreach (var exxpression in specification.IncludExpressions) 
                //{
                //    query = query.Include(exxpression);
                //}
                query = specification.IncludExpressions.Aggregate  (query, (currentQuery, expression) => currentQuery.Include(expression));
            }
            if(specification.OrderBy != null) 
            {
                query = query.OrderBy(specification.OrderBy);
            }
            if (specification.OrderByDescending != null)
            {
                query = query.OrderByDescending(specification.OrderByDescending);
            }

            if (specification.IsPaginated)
            {
                query=query.Skip(specification.Skip).Take(specification.Take);
            }
            return query;
        }
    }
}
