using System;
using System.Threading;
using System.Threading.Tasks;

namespace GtMotive.Estimate.Microservice.Domain.Interfaces
{
    /// <summary>
    /// Unit Of Work. Should only be used by Use Cases.
    /// </summary>
    public interface IUnitOfWork
    {
        /// <summary>
        /// Applies all database changes.
        /// </summary>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>Number of affected rows.</returns>
        Task<int> Save(CancellationToken cancellationToken = default);

        /// <summary>Runs a read-modify-write operation within a single transaction.</summary>
        /// <typeparam name="T">Result of the operation.</typeparam>
        /// <param name="operation">Operation that checks the current state and saves its changes.</param>
        /// <param name="cancellationToken">Token to cancel the transaction.</param>
        /// <returns>The result after commit.</returns>
        Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> operation, CancellationToken cancellationToken);
    }
}
