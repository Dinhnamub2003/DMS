using Project.Model.Model.WorkflowModel;
using Refit;
using System.Threading.Tasks;

namespace Project.Service.Service.WorkflowManager
{
    public interface IJavaWorkflowApi
    {
        [Post("/api/workflow/start")]
        Task<BaseResponseDto<ProcessTaskResponse>> StartProcess([Body] StartWorkflowRequest request);

        [Post("/api/task/{documentId}/process")]
        Task<BaseResponseDto<ProcessTaskResponse>> ProcessTask(long documentId, [Body] ProcessTaskRequest request);
    }

    public class BaseResponseDto<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
    }
} 