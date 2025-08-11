using Project.Data.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.DocumentTrackingBookModel
{
    public class DocumentTrackingBookViewModel
    {
        public int documentId { get; set; }
        public int trackingBookId { get; set; }
        public DateTime publishDate { get; set; }
        public int numberVersion { get; set; }
        public int numberPage { get; set; }
        public string signer { get; set; }
        public string[]? organizations { get; set; } = Array.Empty<string>();
        public string[]? departments { get; set; } = Array.Empty<string>();
        public string[]? receivers { get; set; } = Array.Empty<string>();
        public int Id { get; set; }
    }
}
