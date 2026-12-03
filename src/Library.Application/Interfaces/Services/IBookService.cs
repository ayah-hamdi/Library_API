using Library.Application.DTOs.Book;
using Library.Domain.Entities;
namespace Library.Application.Interfaces.Services;

public enum ServiceError
{
    None,
    NotFound,
    Validation,
    Conflict,
}

public sealed record ServiceResult<T>(T? Value,ServiceError Error,string ? Message)
{
    public bool IsSuccess => Error == ServiceError.None;
    public static ServiceResult<T>Success(T value)=>new (value,ServiceError.None,null);
    public static ServiceResult<T> Fail(ServiceError error, string message)
        => new(default, error, message);
}

public interface IBookService
{
    Task<List<BookResponce>>GetAllAsync(CancellationToken cancellationToken = default);
 Task<ServiceResult<BookResponce>> CreateAsync(CreateBookRequest request, CancellationToken cancellationToken = default);
 Task<ServiceResult<bool>> UpdateAsync(int id, UpdateBookRequest request, CancellationToken cancellationToken = default);
 Task<ServiceResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default);
Task<ServiceResult<BookResponce>>GetByIdAsync(int id, CancellationToken cancellationToken = default);

}