using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Endpoints.GetUsers;

namespace DotnetApiWindowsSsoTemplate.WebApi.Tests.Features.Users.Endpoints.GetUsers;

public class GetUsersRequestValidatorTests
{
    private readonly GetUsersRequestValidator validator = new();

    [Fact]
    public void Validate_Returns_No_Errors_For_Default_Request()
    {
        var result = validator.Validate(new GetUsersRequest());

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Validate_Returns_Error_For_Invalid_Page(int page)
    {
        var result = validator.Validate(new GetUsersRequest(Page: page));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(GetUsersRequest.Page));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void Validate_Returns_Error_For_Invalid_PageSize(int pageSize)
    {
        var result = validator.Validate(new GetUsersRequest(PageSize: pageSize));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(GetUsersRequest.PageSize));
    }

    [Fact]
    public void Validate_Returns_Error_For_Empty_RoleId()
    {
        var result = validator.Validate(new GetUsersRequest(RoleId: Guid.Empty));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(GetUsersRequest.RoleId));
    }
}
