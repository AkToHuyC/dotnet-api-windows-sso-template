namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.PolicyRequirements;

public static class PolicyNames
{
    public const string OnlyRegisteredUsers = "OnlyRegisteredUsersPolicy";
    public const string CanModifyData = "CanModifyDataPolicy";
    public const string OnlyAdmins = "OnlyAdminsPolicy";
}