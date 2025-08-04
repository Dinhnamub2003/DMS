using Microsoft.AspNetCore.Mvc;
using Project.Model.Model.WorkflowModel;
using Project.Service.Service.WorkflowManager;
using Project.Shared.Common;
using System.Threading.Tasks;

namespace Project.WebAPI.Controllers.Workflow
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkflowController : ControllerBase
    {
        private readonly IWorkflowService _workflowService;

        public WorkflowController(IWorkflowService workflowService)
        {
            _workflowService = workflowService;
        }

        [HttpPost("start")]
        public async Task<IActionResult> StartProcess([FromBody] StartWorkflowRequest request)
        {
            var result = await _workflowService.StartProcess(request);
            if (result.IsSuccess)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Error);
        }

        [HttpPost("task/{documentId}/process")]
        public async Task<IActionResult> ProcessTask(long documentId, [FromBody] ProcessTaskRequest request)
        {
            var result = await _workflowService.ProcessTask(documentId, request);
            if (result.IsSuccess)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Error);
        }
    }
} 