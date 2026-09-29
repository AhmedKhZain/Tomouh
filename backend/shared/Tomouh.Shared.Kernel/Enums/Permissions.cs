namespace Tomouh.Shared.Kernel.Enums;

public static class Permissions
{
    public static class User
    {
        private const string UserPrefixName = "User.";
        private const string PermissionPrefixName = "User.Permission.";
        private const string StatusPrefixName = "User.Status.";
        private const string RolePrefixName = "User.Role.";

        public const string Read = $"{UserPrefixName}Read";
        public const string ReadAll = $"{UserPrefixName}ReadAll";
        public const string Add = $"{UserPrefixName}Add";
        public const string Update = $"{UserPrefixName}Update";
        public const string Delete = $"{UserPrefixName}Delete";
        public const string Restore = $"{UserPrefixName}Restore";

        public const string ReadPrivates = $"{UserPrefixName}ReadPrivates";

        public const string AddPermission = $"{PermissionPrefixName}Add";
        public const string DeletePermission = $"{PermissionPrefixName}Delete";


        public const string SetBlockStatus = $"{StatusPrefixName}SetBlock";
        public const string SetActivationStatus = $"{StatusPrefixName}SetActivation";
        public const string SetCommentingStatus = $"{StatusPrefixName}SetCommenting";
        public const string AddRole = $"{RolePrefixName}Add";
        public const string RemoveRole = $"{RolePrefixName}Remove";

        // Lists
        public static readonly IReadOnlyList<string> UserAll = [Read, ReadAll, Add, Update, Delete, Restore, ReadPrivates];
        public static readonly IReadOnlyList<string> PermissionAll = [AddPermission, DeletePermission];
        public static readonly IReadOnlyList<string> StatusAll = [SetBlockStatus, SetActivationStatus, SetCommentingStatus];

        // Combined List
        public static readonly IReadOnlyList<string> All = [.. UserAll, .. PermissionAll, .. StatusAll];
    }
}

public static class RolesNames
{
    public const string SystemOwnerName = "SystemOwner";
    public const string SystemAdminName = "SystemAdmin";
    public const string UserName = "User";
}