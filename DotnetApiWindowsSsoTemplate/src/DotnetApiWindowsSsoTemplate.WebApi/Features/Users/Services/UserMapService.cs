using System.Security.Principal;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Errors;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Services.Contracts;
using ErrorOr;
using Microsoft.EntityFrameworkCore;
using TemplateDbContext = DotnetApiWindowsSsoTemplate.WebApi.Persistence.TemplateDb.TemplateDbContext;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Services;

public class UserMapService(TemplateDbContext dbContext) : IUserMapService
{
    public async Task<ErrorOr<Guid>> GetIdBySidAsync(
        SecurityIdentifier sid,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var map = await dbContext.UserMaps.FirstOrDefaultAsync(um => um.Sid == sid, cancellationToken);
            if (map is null)
                return DomainAppUserMapErrors.NotFoundBySid(sid);

            return map.Id;
        }
        catch (Exception)
        {
            return DomainAppUserMapErrors.DatabaseFailure();
        }
    }

    public async Task<ErrorOr<SecurityIdentifier>> GetSidByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var map = await dbContext.UserMaps.FirstOrDefaultAsync(um => um.Id == id, cancellationToken);
            if (map is null)
                return DomainAppUserMapErrors.NotFoundById(id);

            return map.Sid;
        }
        catch (Exception)
        {
            return DomainAppUserMapErrors.DatabaseFailure();
        }
    }
}
