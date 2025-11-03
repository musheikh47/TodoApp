using Microsoft.Extensions.Logging;
using TodoApp.Application.Common;

namespace TodoApp.Application.Contracts
{
    public interface ISafeExecuter
    {
        Task<Result<T>> TryCatchAsync<T>(Func<Task<Result<T>>> action, ILogger logger, string context = "");
    }
}
