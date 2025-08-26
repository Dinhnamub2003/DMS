using Project.Model.Model.CommonModel;

namespace Project.Model.Model.UserModel.PermissionModel
{
    public class UserPermissionPagingRequest : PagingRequest
    {
        public int UserId { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsExpired { get; set; }
        public bool? IsForever { get; set; }
    }
}
