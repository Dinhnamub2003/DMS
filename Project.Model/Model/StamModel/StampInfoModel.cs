using Project.Data.Enum;

namespace Project.Model.Model.StamModel
{
    public class StampInfoModel
    {
        public int DocumentId { get; set; }
        public int? FileId { get; set; }
        public DocumentStatus? Status { get; set; }
        public string? ValueReferenceNumber { get; set; }
    }
}
