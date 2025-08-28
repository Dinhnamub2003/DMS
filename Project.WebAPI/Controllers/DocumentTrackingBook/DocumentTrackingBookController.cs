using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Mvc;
using Project.Data.Entity;
using Project.Model.Model.DocumentTrackingBookModel;
using Project.Model.Model.TrackingBookModel;
using Project.Service.Service.DocumentTrackingBookManager;
using Project.Service.Service.Permissons;
using Project.Service.Service.ReferenceTemplateManager;
using Project.Service.Service.TrackingBookNumberManager;
using System.Security.Claims;

namespace Project.WebAPI.Controllers.Doc
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentTrackingBookController(
        IDocumentTrackingBookService documentTrackingBookService,
        IPermissionService permissionService, ITrackingBookNumberService trackingBookNumberService) : ControllerBase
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
        public async Task<IActionResult> StoreDocumentGoIntoTrackingBook([FromBody] DocumentTrackingBookAddModel model)
        {
            if (UserId <= 0)
            {
                return StatusCode(StatusCodes.Status401Unauthorized, new
                {
                    success = false,
                    message = "Unauthorized"
                });
            }
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "WRITE_DOC_BOOK");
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
            int numberSequence = trackingBookNumberService.ReassignMinExpiredNumberAsync(model.TrackingBookId, UserId).Result.Data;
            var checkExisting = await trackingBookNumberService.CheckNumberExistsAsync(UserId, model.TrackingBookId, numberSequence);
            if (!checkExisting.IsSuccess)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new
                {
                    success = false,
                    message = "Number has expired, please try again"
                });
            }
            var result = await documentTrackingBookService.StoreDocumentGoIntoTrackingBook(model, UserId);
            if (result.IsSuccess)
            {
                return StatusCode(StatusCodes.Status200OK, new
                {
                    success = true,
                    message = "Store document go into tracking book successfully",
                });
            }
            return StatusCode(StatusCodes.Status400BadRequest, new
            {
                success = false,
                message = result.Error
            });
        }

        [HttpPost("store-document-arrive-into-tracking-book")]
        public async Task<IActionResult> StoreDocumentArriveIntoTrackingBook(string sequenceNumber, int documentId, int trackingBook)
        {
            if (UserId <= 0)
            {
                return StatusCode(StatusCodes.Status401Unauthorized, new
                {
                    success = false,
                    message = "Unauthorized"
                });
            }
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "WRITE_DOC_BOOK");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "You don't have permission to publish document"
                });
            }
            var checkExisting = await trackingBookNumberService.CheckNumberExistsAsync(UserId, trackingBook, int.Parse(sequenceNumber));
            if (!checkExisting.IsSuccess)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new
                {
                    success = false,
                    message = "Number has expired, please try again"
                });
            }
            var result = await documentTrackingBookService.StoreDocumentArriveIntoTrackingBook(sequenceNumber , documentId, trackingBook, UserId);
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

        [HttpPost("create-document-arrive-into-tracking-book")]
        public async Task<IActionResult> CreateDocumentArriveIntoTrackingBook(StoreDocumentArriveIntoTrackingBook model, string sequenceNumber)
        {
            if (UserId <= 0)
            {
                return StatusCode(StatusCodes.Status401Unauthorized, new
                {
                    success = false,
                    message = "Unauthorized"
                });
            }
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "WRITE_DOC_BOOK");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "You don't have permission to publish document"
                });
            }
            var checkExisting = await trackingBookNumberService.CheckNumberExistsAsync(UserId, model.TrackingBookId, int.Parse(sequenceNumber));
            if (!checkExisting.IsSuccess)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new
                {
                    success = false,
                    message = "Number has expired, please try again"
                });
            }
            var result = await documentTrackingBookService.CreateDocumentArriveIntoTrackingBook(model, UserId);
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

        [HttpGet("get-documents-in-tracking-book")]
        public async Task<IActionResult> GetListDocumentsInDocumentTrackingBook(int pageSize = 10, int pageIndex = 1)
        {
            if (UserId <= 0)
            {
                return StatusCode(StatusCodes.Status401Unauthorized, new
                {
                    success = false,
                    message = "Unauthorized"
                });
            }
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "VIEW_DOC_BOOK");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "You don't have permission to view document book"
                });
            }

            var result = await documentTrackingBookService.GetAllDocumentTrackingBooksAsync(pageSize, pageIndex);
            return StatusCode(StatusCodes.Status200OK, new
            {
                success = true,
                message = "Get documents in tracking book successfully",
                data = result.Data
            });
        }

        [HttpGet("get-stamp-info")]
        public async Task<IActionResult> GetStampInfoAsync(int documentId)
        {
            if (UserId <= 0)
            {
                return StatusCode(StatusCodes.Status401Unauthorized, new
                {
                    success = false,
                    message = "Unauthorized"
                });
            }

            // Check WRITE_DOC_BOOK permission
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "WRITE_DOC_BOOK");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "You don't have permission to access document tracking book"
                });
            }

            if (documentId <= 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new
                {
                    success = false,
                    message = "Invalid document id"
                });
            }

            var result = await documentTrackingBookService.GetStampInfoAsync(documentId);

            if (result.IsSuccess)
            {
                return StatusCode(StatusCodes.Status200OK, new
                {
                    success = true,
                    message = "Get document tracking book info successfully",
                    data = result.Data
                });
            }

            return StatusCode(StatusCodes.Status400BadRequest, new
            {
                success = false,
                message = result.Error
            });
        }
        [HttpPost("publish-document-tracking-book")]
        public async Task<IActionResult> PublishDocumentTrackingBook(int documentId, int trackingBookId)
        {
            if (UserId <= 0)
            {
                return StatusCode(StatusCodes.Status401Unauthorized, new
                {
                    success = false,
                    message = "Unauthorized"
                });
            }

            // Check WRITE_DOC_BOOK permission
            var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "WRITE_DOC_BOOK");
            if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    message = "You don't have permission to publish document tracking book"
                });
            }

            if (documentId <= 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new
                {
                    success = false,
                    message = "Invalid document id"
                });
            }

            var result = await documentTrackingBookService.PublishDocumentTrackingBook(documentId, UserId);
       
            if (result.IsSuccess)
            {
                return StatusCode(StatusCodes.Status200OK, new
                {
                    success = true,
                    message = "Document tracking book published successfully",
                    data = result.Data
                });
            }

            return StatusCode(StatusCodes.Status400BadRequest, new
            {
                success = false,
                message = result.Error
            });
        }
        [HttpGet("get-document-tracking-book-detail")]
        public async Task<IActionResult> GetDocumentTrackingBookDetail(int documentId)
        {
            if (UserId <= 0)
            {
                return StatusCode(StatusCodes.Status401Unauthorized, new
                {
                    success = false,
                    message = "Unauthorized"
                });
            }
            if (documentId <= 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new
                {
                    success = false,
                    message = "Invalid document id"
                });
            }
                var hasPermissionResult = await permissionService.HasPermissionAsync(UserId, "VIEW_DOC_BOOK");
                if (!hasPermissionResult.IsSuccess || !hasPermissionResult.Data)
                {
                    return StatusCode(StatusCodes.Status403Forbidden, new
                    {
                        success = false,
                        message = "You don't have permission to view document tracking book"
                    });
                }
            var result = await documentTrackingBookService.GetDocumentTrackingBookDetail(documentId, UserId);
            if (result.IsSuccess)
            {
                return StatusCode(StatusCodes.Status200OK, new
                {
                    success = true,
                    message = "Get document tracking book detail successfully",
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
