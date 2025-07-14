using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.UserManager.Permissons
{
    public class PermissionNotificationOptions
    {
        // Tên của phần cấu hình trong appsettings.json
        public const string PermissionNotification = "PermissionNotification";

        public string BasePermissionUrl { get; set; }
        public string MyPermissionsUrl { get; set; }
        public string GrantedByMePermissionsUrl { get; set; }
    }
}
