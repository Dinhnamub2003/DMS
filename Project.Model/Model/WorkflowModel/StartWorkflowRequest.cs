using System.ComponentModel.DataAnnotations;

namespace Project.Model.Model.WorkflowModel
{
    public class StartWorkflowRequest
    {
        [Required]
        public long WorkflowId { get; set; }

        [Required]
        public long DocumentId { get; set; }

        public string Condition { get; set; } = "DEFAULT";

        [Required]
        public long StartUser { get; set; }

        [Required]
        public long ProcessUser { get; set; }
    }
} 