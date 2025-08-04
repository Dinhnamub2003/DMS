using Microsoft.Extensions.Configuration;
using Project.Model.Model.WorkflowModel;
using Project.Shared.Common;
using System;
using System.Threading.Tasks;

namespace Project.Service.Service.WorkflowManager
{
    public class WorkflowService : IWorkflowService
    {
        private readonly IJavaWorkflowApi _javaWorkflowApi;

        public WorkflowService(IJavaWorkflowApi javaWorkflowApi)
        {
            _javaWorkflowApi = javaWorkflowApi;
        }

        public async Task<Result<ProcessTaskResponse>> StartProcess(StartWorkflowRequest request)
        {
            try
            {
                var response = await _javaWorkflowApi.StartProcess(request);
                
                if (response.Success)
                {
                    return Result<ProcessTaskResponse>.Success(response.Data);
                }
                else
                {
                    return Result<ProcessTaskResponse>.Failure(response.Message ?? "Unknown error");
                }
            }
            catch (Exception ex)
            {
                return Result<ProcessTaskResponse>.Failure($"Error starting process: {ex.Message}");
            }
        }

        public async Task<Result<ProcessTaskResponse>> ProcessTask(long documentId, ProcessTaskRequest request)
        {
            try
            {
                var response = await _javaWorkflowApi.ProcessTask(documentId, request);
                
                if (response.Success)
                {
                    return Result<ProcessTaskResponse>.Success(response.Data);
                }
                else
                {
                    return Result<ProcessTaskResponse>.Failure(response.Message ?? "Unknown error");
                }
            }
            catch (Exception ex)
            {
                return Result<ProcessTaskResponse>.Failure($"Error processing task: {ex.Message}");
            }
        }
    }
} 