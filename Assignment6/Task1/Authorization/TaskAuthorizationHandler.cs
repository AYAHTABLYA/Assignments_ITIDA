using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using System.Security.Claims;
using Task1.DTOs;
using Task1.Enums;
using Task1.Helper;

namespace Task1.Authorization
{
    public class TaskAuthorizationHandler
        : AuthorizationHandler<OperationAuthorizationRequirement, TaskItemDTO>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            OperationAuthorizationRequirement requirement,
            TaskItemDTO resource)
        {
            var currentUserId = context.User
                .FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var currentUserRole = context.User
                .FindFirst(ClaimTypes.Role)?.Value;

            // Admin can do everything
            if (currentUserRole == Role.Admin.ToString())
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            // Moderator can update ANY task
            if (currentUserRole == Role.Moderator.ToString()
                && requirement.Name == Operation.Update.Name)
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            // Moderator can delete tasks
            // EXCEPT tasks owned by Admins
            if (currentUserRole == Role.Moderator.ToString()
                && requirement.Name == Operation.Delete.Name)
            {
                if (resource.UserRole != Role.Admin)
                {
                    context.Succeed(requirement);
                }

                return Task.CompletedTask;
            }

            // Normal User can access only his own task
            if (resource.UserId.ToString() == currentUserId)
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}