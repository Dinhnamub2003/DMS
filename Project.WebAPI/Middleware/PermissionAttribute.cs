//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Filters;

//namespace Project.WebAPI.Middleware
//{
//    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
//    public class PermissionAttribute : Attribute, IAsyncActionFilter
//    {
//        private readonly string _permissionCode;

//        public PermissionAttribute(string permissionCode)
//        {
//            _permissionCode = permissionCode;
//        }

//        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
//        {
//            var userId = context.HttpContext.User.GetUserId(); // Tự viết extension để lấy từ JWT
//            var checker = context.HttpContext.RequestServices.GetRequiredService<IPermissionChecker>();

//            var hasPermission = await checker.HasPermissionAsync(userId, _permissionCode);
//            if (!hasPermission)
//            {
//                context.Result = new ForbidResult();
//                return;
//            }

//            await next();
//        }
//    }

//}
