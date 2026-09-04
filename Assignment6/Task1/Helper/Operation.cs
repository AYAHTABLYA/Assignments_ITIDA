using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace Task1.Helper
{
    public class Operation
    {
        public static readonly OperationAuthorizationRequirement Read =
           new OperationAuthorizationRequirement { Name = "Read" };
        public static readonly OperationAuthorizationRequirement Update =
            new () { Name = "Update" };

        public static readonly OperationAuthorizationRequirement Delete = new () { Name = "Delete" };
    }
}
