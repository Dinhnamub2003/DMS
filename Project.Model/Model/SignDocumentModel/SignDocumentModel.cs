using System;
using System.ComponentModel.DataAnnotations;

namespace Project.Model.Model.SignDocumentModel
{


    public class SignDocumentUpdateModel
    {
        public int Id { get; set; }
        public string Status { get; set; }
        public bool IsCompleted { get; set; }
        public int SingNowDocumentId { get; set; }
    }

    public class SignNowEmbeddedLinkModel
    {
        public string Url { get; set; }
        public int ExpireInMinutes { get; set; }
    }

    public class SingNowConnectiveModel
    {

   
        [Required]
        public string UserName { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public string AuthorizationCode { get; set; }
    }
   

}