using System.Security.Principal;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace DotnetApiWindowsSsoTemplate.Infrastructure.Persistence.TemplateDb.Converters;

public class SecurityIdentifierConverter : ValueConverter<SecurityIdentifier?, string?>
{
    public SecurityIdentifierConverter()
        : base(
            sid => sid == null ? null : sid.Value,
            str => str == null ? null : new SecurityIdentifier(str)
        )
    {
    }
}
