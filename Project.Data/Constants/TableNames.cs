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
        internal const string RefreshTokens = "refresh_tokens";
        internal const string InvitationTokens = "invitation_tokens";
        
        
        // Business Tables
        internal const string Organizations = "organizations";
        internal const string Departments = "departments";
        internal const string Categories = "categories";
        internal const string Documents = "documents";
        internal const string DocumentProcess = "documents_process";

        internal const string DocumentShareds = "documents_shared";

        internal const string FileUploads = "file_uploads";
        internal const string DocumentAction = "documents_action";
        internal const string OrganizationInvitations = "organization_invitations";
        internal const string OrganizationLinks = "organization_links";
        internal const string SignDocuments = "sign_documents";
        internal const string SignNowAccounts = "sign_now_accounts";
        internal const string DocumentTransfers = "document_transfers";
        internal const string TrackingBooks = "tracking_books";
        internal const string DocumentTrackingBooks = "document_tracking_books";
        internal const string ReferenceTemplates = "reference_templates";
        internal const string ComponentReferenceTemplate = "component_reference_template";
        internal const string TrackingBookCategories = "tracking_book_categories";
        internal const string TrackingBookNumbers = "tracking_book_numbers";
        internal const string Administrators = "administrators";
        internal const string Followers = "followers";
        internal const string OrganizationRole = "organization_roles";

        // Permission Tables
        internal const string Permissions = "permission";
        internal const string RolePermissions = "role_permission";
        internal const string UserPermissions = "user_permission";

        // Notification Tables

        internal const string Notifications = "notifications";


        //Email Table
        internal const   string EmailRequestQueues = "email_request_queue";
        internal const string EmailTemplates = "email_template";


    }
}
