using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Contracts
{
    public interface ISpecification<TEntity,TKey >where TEntity:BaseEntity<TKey>
    {
        //Signature for Where Expression
        public Expression<Func<TEntity, bool>>? Criteria { get; }
        //Signature for include expression
        public List< Expression<Func<TEntity, object>>> IncludExpressions { get; }
        public Expression<Func<TEntity, object>> OrderBy { get; }
        public Expression<Func<TEntity, object>> OrderByDescending { get; }
        //Signature for Pagenation [Skip-Take]
        public int Skip {  get; }
        public int Take { get; }
        public bool IsPaginated { get; }

    }
}
