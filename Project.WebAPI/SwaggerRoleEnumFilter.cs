using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Collections.Generic;
using System.Linq;

namespace Project.WebAPI.Filters
{
    public class SwaggerRoleEnumFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            // Kiểm tra nếu đây là endpoint "login-seeded-role"
            if (operation.OperationId != null && operation.OperationId.ToLower().Contains("loginseededrole"))
            {
                // Tìm tham số "roleName"
                var roleNameParameter = operation.Parameters.FirstOrDefault(p => p.Name.ToLower() == "rolename");

                if (roleNameParameter != null)
                {
                    // Định nghĩa các giá trị enum cho roleName
                    roleNameParameter.Schema = new OpenApiSchema
                    {
                        Type = "string",
                        Enum = new List<IOpenApiAny>
                        {
                            new OpenApiString("Org_leader"),
                            new OpenApiString("Sub_org_leader"),
                            new OpenApiString("Dept_leader"),
                            new OpenApiString("Sub_dept_leader"),
                            new OpenApiString("Team_leader"),
                            new OpenApiString("Doc_handler"),
                            new OpenApiString("Doc_officer"),
                            new OpenApiString("Admin_org")
                        }
                    };
                    roleNameParameter.Description = "Chọn vai trò mẫu để đăng nhập.";
                }
            }
        }
    }
}
