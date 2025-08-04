using Project.Model.Model.WorkflowModel;
using Project.Shared.Common;
using System.Threading.Tasks;

namespace Project.Service.Service.WorkflowManager
{
    public interface IWorkflowService
    {
        Task<Result<ProcessTaskResponse>> StartProcess(StartWorkflowRequest request);
        Task<Result<ProcessTaskResponse>> ProcessTask(long documentId, ProcessTaskRequest request);
    }
} 