using DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Models;
using ErrorOr;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Repositories.Contracts;

public interface IRoleRepository
{
    ErrorOr<IEnumerable<Role>> GetAll();
    ErrorOr<Role> GetById(Guid id);
    ErrorOr<Guid> Create(string name, bool isAdmin = false);
    ErrorOr<Updated> Update(Guid id, string name);
    ErrorOr<Deleted> Delete(Guid id);
}
