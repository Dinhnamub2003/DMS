using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.DocumentModel
{
    public class DocumentTransferAddModel
    {
        public int? DocumentId { get; set; }
        public int? OrganizationSenderId { get; set; }
        public List<int>? OrganizationIds { get; set; }
        public List<DepartmentModel>? Departments { get; set; }
        public List<UserModel>? Users { get; set; }

        /// <summary>
        /// Tạo hashmap với key là organizationId và value là string chứa thông tin dept và user
        /// </summary>
        /// <returns>Dictionary với key là organizationId, value là string format theo quy tắc</returns>
        public Dictionary<int, string> CreateOrganizationHashMap()
        {
            var result = new Dictionary<int, string>();

            // Thêm các tổ chức nhận chung (value rỗng)
            if (OrganizationIds != null)
            {
                foreach (var orgId in OrganizationIds)
                {
                    result[orgId] = "";
                }
            }

            // Thêm các phòng ban cụ thể
            if (Departments != null)
            {
                foreach (var dept in Departments)
                {
                    if (!result.ContainsKey(dept.OrganizationId))
                    {
                        result[dept.OrganizationId] = "";
                    }

                    var currentValue = result[dept.OrganizationId];
                    if (string.IsNullOrEmpty(currentValue))
                    {
                        currentValue = "dept:" + dept.DepartmentId.ToString();
                    }
                    else if (currentValue.StartsWith("dept:"))
                    {
                        currentValue += "," + dept.DepartmentId.ToString();
                    }
                    else
                    {
                        currentValue = "dept:" + dept.DepartmentId.ToString() + ";" + currentValue;
                    }
                    result[dept.OrganizationId] = currentValue;
                }
            }

            // Thêm các user cụ thể
            if (Users != null)
            {
                foreach (var user in Users)
                {
                    if (!result.ContainsKey(user.OrganizationId))
                    {
                        result[user.OrganizationId] = "";
                    }

                    var currentValue = result[user.OrganizationId];
                    if (string.IsNullOrEmpty(currentValue))
                    {
                        currentValue = "user:" + user.UserId.ToString();
                    }
                    else if (currentValue.StartsWith("user:"))
                    {
                        currentValue += "," + user.UserId.ToString();
                    }
                    else if (currentValue.StartsWith("dept:"))
                    {
                        currentValue += ";user:" + user.UserId.ToString();
                    }
                    else
                    {
                        currentValue = "user:" + user.UserId.ToString() + ";" + currentValue;
                    }
                    result[user.OrganizationId] = currentValue;
                }
            }

            return result;
        }
    }

    public class DepartmentModel
    {
        public int DepartmentId { get; set; }   
        public int OrganizationId { get; set; }
    }
    
    public class UserModel
    {
        public int UserId { get; set; }
        public int OrganizationId { get; set; }
    }
}
