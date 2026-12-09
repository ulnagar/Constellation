namespace Constellation.Application.Models.Identity.Errors;

using Auth;
using Core.Shared;
using System;

public static class AuthErrors
{
    public static readonly Error UnknownUser = new(
        "Auth.UnknownUser",
        "Cannot identify the current user");

    public static Func<Guid, Error> RoleNotFound = roleId => new(
        "Auth.Role.NotFound",
        $"The role with ID '{roleId}' was not found.");

    public static Func<string, AuthPermission, Error> PermissionAlreadyAdded = (roleName, permission) => new(
        "Auth.Role.PermissionAlreadyAdded",
        $"The Role {roleName} has already been granted the permission {permission.Name}");

    public static Func<string, AuthPermission, Error> PermissionNotFoundInRole = (roleName, permission) => new(
        "Auth.Role.PermissionNotFoundInRole",
        $"The Role {roleName} does not include the permission {permission.Name}");

    public static readonly Error NotAuthorised = new(
        "Auth.NotAuthorised",
        "User is not authorised to access this function");

    public static Func<Guid, Error> UserNotFound = userId => new(
        "Auth.User.NotFound",
        $"The user with Id '{userId}' was not found.");

    public static Func<string, Error> UserNotFoundByEmail = email => new(
        "Auth.User.NotFound",
        $"A user with the email '{email}' could not be found");

    public static Func<string, Error> StaffUserNotFound = staffId => new(
        "Auth.User.NotFound",
        $"A user with the Staff Id '{staffId}' could not be found");

    public static readonly Func<string, Error> CannotUpdateRole = (role) => new Error(
        "Auth.CannotUpdateRole",
        $"Cannot update role {role}");
}
