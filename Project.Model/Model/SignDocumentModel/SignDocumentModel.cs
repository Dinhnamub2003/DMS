using System;

namespace Project.Model.Model.SignDocumentModel
{


    public class SignDocumentUpdateModel
    {
        public int Id { get; set; }
        public string Status { get; set; }
        public bool IsCompleted { get; set; }
        public int SingNowDocumentId { get; set; }
    }

 

    public class SignDocumentCallbackModel
    {
        public int SignDocumentId { get; set; }
        public string Status { get; set; }
        public string CallbackData { get; set; }
        public DateTime CallbackTime { get; set; }
    }

    public class SignNowEmbeddedLinkModel
    {
        public string Url { get; set; }
        public int ExpireInMinutes { get; set; }
    }
    public class SignNowEmbeddedLinkResponse
    {
        public string url { get; set; }
    }

}