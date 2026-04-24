using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Models;

namespace DotnetApiWindowsSsoTemplate.WebApi.Tests.Features.Users.Models;

public class EmailTests
{
    [Fact]
    public void From_Normalizes_Email_Value()
    {
        var email = Email.From(" ADMIN@LOCAL.DEV ");

        Assert.Equal("admin@local.dev", email.Value);
    }

    [Fact]
    public void Validate_Returns_Error_For_Invalid_Email()
    {
        var result = Email.Validate("not-an-email");

        Assert.True(result.IsError);
        Assert.Contains(result.Errors, error => error.Description == "Invalid email format.");
    }
}
