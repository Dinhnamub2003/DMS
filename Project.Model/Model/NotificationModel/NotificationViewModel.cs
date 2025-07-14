// Project.Model.Model.NotificationModel/NotificationViewModel.cs
using System;

namespace Project.Model.Model.NotificationModel
{
    public class NotificationViewModel
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Type { get; set; }
        public string Message { get; set; }
        public bool IsRead { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public int? RelatedEntityId { get; set; }
        public string RelatedEntityType { get; set; }
        public string Link { get; set; }
    }
}
