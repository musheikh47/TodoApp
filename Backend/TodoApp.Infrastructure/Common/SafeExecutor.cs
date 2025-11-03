using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TodoApp.Application.Common;
using TodoApp.Application.Contracts;

namespace TodoApp.Infrastructure.Common
{
    public class SafeExecutor : ISafeExecuter
    {
        public async Task<Result<T>> TryCatchAsync<T>(Func<Task<Result<T>>> action, ILogger logger, string context = "")
        {
            var errorResult = default(Result<T>);
            try
            {
                var result = await action();
                return result;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                logger.LogError(ex, "Concurrency conflict in {Context}", context);
            }
            catch (DbUpdateException ex)
            {
                logger.LogError(ex, "Database update error in {Context}", context);
            }
            catch (SqlException ex)
            {
                logger.LogError(ex, "SQL error in {Context}", context);
            }
            catch (TimeoutException ex)
            {
                logger.LogError(ex, "Timeout in {Context}", context);
            }
            catch (InvalidOperationException ex)
            {
                logger.LogError(ex, "Invalid operation in {Context}", context);
            }
            catch (ArgumentNullException ex)
            {
                logger.LogError(ex, "Missing argument in {Context}", context);
            }
            catch (ArgumentException ex)
            {
                logger.LogError(ex, "Invalid argument in {Context}", context);
            }
            catch (KeyNotFoundException ex)
            {
                logger.LogError(ex, "Missing key in {Context}", context);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Unhandled exception in {Context}", context);
            }
            finally
            {
                errorResult = Result<T>.Failure("An unexpected error occurred. Please contact support.");
            }

            return errorResult;
        }
    }
}
