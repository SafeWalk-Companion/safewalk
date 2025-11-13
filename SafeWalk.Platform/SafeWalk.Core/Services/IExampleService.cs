using SafeWalk.Core.Responses;
using SafeWalk.Domain.DTOs;

namespace SafeWalk.Core.Services;

/// <summary>
/// Example service interface defining various API response methods.
/// </summary>
public interface IExampleService : ICoreService
{
    ApiResponse<TestDTO> GetExample();
    ApiResponse GetNotFound();
    ApiResponse GetValidationError();
    ApiResponse<string> GetGreeting(string? name);
}

