using Library.Application.DTOs.Auther;

namespace Library.Application.Interfaces.Services;

public interface IAuthorService
{
    Task<List<AuthorResponse>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ServiceResult<AuthorResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ServiceResult<AuthorResponse>> CreateAsync(CreateAuthorRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default);
}