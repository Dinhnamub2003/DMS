using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Data.Constants
{
    internal static class TableNames
    {
        // Identity Tables
        internal const string Users = "user";
        internal const string Roles = "role";
        internal const string UserClaims = "user_claims";
        internal const string UserLogins = "user_logins";
        internal const string UserTokens = "user_tokens";
        internal const string RoleClaims = "role_claims";

        // Business Tables
        internal const string Organizations = "organizations";
        internal const string Departments = "departments";
        internal const string Categories = "categories";
        internal const string Documents = "documents";
        internal const string DocumentStatuses = "documents_status";
        internal const string FileUploads = "file_uploads";

        // Permission Tables
        internal const string Permissions = "permission";
        internal const string RolePermissions = "role_permission";
        internal const string UserPermissions = "user_permission";

        // Notification Tables

        internal const string Notifications = "notifications";


    }
}
