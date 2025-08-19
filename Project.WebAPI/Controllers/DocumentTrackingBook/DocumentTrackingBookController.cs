using Microsoft.AspNetCore.Mvc;
using Project.Service.Service.DocumentTrackingBookManager;
using Project.Model.Model.DocumentTrackingBookModel;

namespace Project.WebAPI.Controllers.Doc
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentTrackingBookController : ControllerBase
    {
        private readonly IDocumentTrackingBookService _documentTrackingBookService;

        public DocumentTrackingBookController(IDocumentTrackingBookService documentTrackingBookService)
        {
            _documentTrackingBookService = documentTrackingBookService;
        }

        //[HttpPost]
        //public async Task<IActionResult> AddDocumentTrackingBook([FromBody] DocumentTrackingBookAddModel administratorAdd)
        //{
        //    var result = await _documentTrackingBookService.CreateDocumentTrackingBook(administratorAdd);

        //    if (result.IsSuccess)
        //    {
        //        return Ok(new
        //        {
        //            success = true,
        //            message = "Add successfully",
        //            data = result.Data
        //        });
        //    }

        //    return BadRequest(new
        //    {
        //        success = false,
        //        message = result.Error
        //    });
        //}

        //[HttpGet("{id}")]
        //public async Task<IActionResult> GetDocumentTrackingBookById([FromRoute] int id)
        //{
        //    if (id <= 0)
        //    {
        //        return BadRequest(new
        //        {
        //            success = false,
        //            message = "Id invalid"
        //        });
        //    }

        //    var result = await _documentTrackingBookService.GetDocumentTrackingBookById(id);

        //    if (result.IsSuccess)
        //    {
        //        return Ok(new
        //        {
        //            success = true,
        //            message = "Get document trackingbook successfully",
        //            data = result.Data
        //        });
        //    }

        //    return BadRequest(new
        //    {
        //        success = false,
        //        message = result.Error
        //    });
        //}
    }
}
