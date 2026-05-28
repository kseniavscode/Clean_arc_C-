using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Yaroshevich.Domain.Entities;

namespace Yaroshevich.Domain.Abstractions
{
    public interface IRepository<T> where T : Entity
    {
        /// <summary>
        /// Find entity by id
        /// </summary>
        /// <param name="id">Id of entity</param>
        /// <param name="cancellationToken">Token for canceling</param>
        /// <param name="includesProperties">Delegate for connection navigating properties</param>
        /// <returns></returns>
        Task<T> GetByIdAsync(int id, CancellationToken cancellationToken = default, params Expression<Func<T, object>>[]? includesProperties);


        /// <summary>
        /// Get all list of entities for reading 
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<IReadOnlyList<T>> ListAllAsync(CancellationToken cancellationToken = default);


        /// <summary>
        /// Get a sorted list
        /// </summary>
        /// <param name="filter">Delegate-condition for selection</param>
        /// <param name="includesProperties">Delegate for connection navigation properties</param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<IReadOnlyList<T>> ListAsync(Expression<Func<T, bool>>? filter, CancellationToken cancellationToken = default, params Expression<Func<T, object>>[] includesProperties);


        /// <summary>
        /// Add entity
        /// </summary>
        /// <param name="entity">Entity</param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task AddAsync(T entity, CancellationToken cancellationToken = default);

        /// <summary>
        /// Update entity
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task UpdateAsync(T entity, CancellationToken cancellationToken = default);


        /// <summary>
        /// Delete entity
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task DeleteAsync(T entity, CancellationToken cancellationToken = default);

        /// <summary>
        /// Searching of first entity satisfies the condition
        /// </summary>
        /// <param name="filter">Condition of searching</param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> filter, CancellationToken cancellationToken = default);
    }
}
