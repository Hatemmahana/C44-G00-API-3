using Domain;
using Domain.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Services.Specification
{
    public class BaseSpecification<TEntity, TKey> : ISpecification<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        #region Criteria [Where]
        protected BaseSpecification(Expression<Func<TEntity, bool>>? criteria)
        {
            Criteria = criteria;

        }
        public Expression<Func<TEntity, bool>>? Criteria { get; }
        #endregion

        #region Include 
        public List<Expression<Func<TEntity, object>>> IncludExpressions { get; } = new();



        protected void AddIncludes(Expression<Func<TEntity, object>> includeExpressions)
        {
            IncludExpressions.Add(includeExpressions);
        }
        #endregion
        #region OrderBy
        public Expression<Func<TEntity, object>> OrderBy { get; private set; }

        public Expression<Func<TEntity, object>> OrderByDescending { get; private set; }

      

        protected void AddOrderBy(Expression<Func<TEntity, object>> orderByExpression) => OrderBy = orderByExpression;
        protected void AddOrderByDescending(Expression<Func<TEntity, object>> orderByDescendingExpression) => OrderByDescending = orderByDescendingExpression;

        #endregion
        public int Skip {  get; private set; }

        public int Take { get; private set; }

        public bool IsPaginated { get; private set; }
        public void ApplyPagination (int pageSize,int pageIndex)
        {
            IsPaginated=true;
            Take = pageSize;
            Skip = (pageIndex - 1) * pageSize;

        }

    }
}
 