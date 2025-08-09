using System.ComponentModel.DataAnnotations;

namespace Project.Model.Model.WorkflowModel
{
    public class ProcessTaskRequest
    {
        public long? ProcessUser { get; set; }
        public string Condition { get; set; } = "DEFAULT";
    }
} 