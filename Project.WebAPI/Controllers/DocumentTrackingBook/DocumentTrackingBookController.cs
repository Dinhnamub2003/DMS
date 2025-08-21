using Microsoft.AspNetCore.Mvc;
using Project.Service.Service.DocumentTrackingBookManager;
using Project.Model.Model.DocumentTrackingBookModel;
using Project.Service.Service.ReferenceTemplateManager;
using System.Security.Claims;
using Project.Service.Service.Permissons;
namespace Project.WebAPI.Controllers.Doc
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentTrackingBookController(
        IDocumentTrackingBookService documentTrackingBookService, 
        IPermissionService permissionService) : ControllerBase
    {

        private int UserId
        {
            get
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                return int.TryParse(claim, out int id) ? id : 0;
            }
        }
    

        [HttpPost("store-document-go-into-tracking-book")]
        public async Task<IActionResult> StoreDocumentGoIntoTrackingBook([FromForm] DocumentTrackingBookAddModel model)
        {
            if (UserId <= 0)
            {
                return StatusCode(StatusCodes.Status401Unauthorized, new
                {
                    success = false,
                    message = "Unauthorized"
                });
            }
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "PUBLISH_DOCUMENT");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "You don't have permission to publish document"
                });
            }
            if (model.DocumentId <= 0 || model.TrackingBookId <= 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new
                {
                    success = false,
                    message = "Invalid document or tracking book id"
                });
            }

            var result = await documentTrackingBookService.StoreDocumentGoIntoTrackingBook(model, UserId);
            if (result.IsSuccess)
            {
                return StatusCode(StatusCodes.Status200OK, new
                {
                    success = true,
                    message = "Store document go into tracking book successfully",
                    data = result.Data.DocumentId
                });
            }
            return StatusCode(StatusCodes.Status400BadRequest, new
            {
                success = false,
                message = result.Error
            });
        }
        
        [HttpPut("update-document-tracking-book")]
        public async Task<IActionResult> UpdateDocumentTrackingBook([FromBody] DocumentTrackingBookUpdateModel model)
        {
            if (UserId <= 0)
            {
                return StatusCode(StatusCodes.Status401Unauthorized, new
                {
                    success = false,
                    message = "Unauthorized"
                });
            }

            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "PUBLISH_DOCUMENT");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "You don't have permission to publish document"
                });
            }

            if (model == null || model.DocumentId <= 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new
                {
                    success = false,
                    message = "Invalid document id"
                });
            }

            var result = await documentTrackingBookService.UpdateDocumentTrackingBook(model);
            if (result.IsSuccess)
            {
                return StatusCode(StatusCodes.Status200OK, new
                {
                    success = true,
                    message = "Update document tracking book successfully",
                    data = result.Data
                });
            }

            return StatusCode(StatusCodes.Status400BadRequest, new
            {
                success = false,
                message = result.Error
            });
        }
        [HttpPost("store-document-arrive-into-tracking-book")]
        public async Task<IActionResult> StoreDocumentArriveIntoTrackingBook(int documentId, int trackingBook, int userId)
        {
            if (UserId <= 0)
            {
                return StatusCode(StatusCodes.Status401Unauthorized, new
                {
                    success = false,
                    message = "Unauthorized"
                });
            }
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "PUBLISH_DOCUMENT");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "You don't have permission to publish document"
                });
            }
            if (documentId <= 0 || trackingBook <= 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new
                {
                    success = false,
                    message = "Invalid document id"
                });
            }
            var result = await documentTrackingBookService.StoreDocumentArriveIntoTrackingBook(documentId, trackingBook, UserId);
            if (result.IsSuccess)
            {
                return StatusCode(StatusCodes.Status200OK, new
                {
                    success = true,
                    message = "Store document arrive into tracking book successfully",
                    data = result.Data
                });
            }
            return StatusCode(StatusCodes.Status400BadRequest, new
            {
                success = false,
                message = result.Error
            });
        }
        
    }
}
