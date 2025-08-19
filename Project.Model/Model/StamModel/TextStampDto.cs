using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.StamModel
{
    public class TextStampDto
    {
        public int Page { get; set; }      // 1-based
        public string Text { get; set; } = "";
        public double XPercent { get; set; } // 0..1 (từ trái)
        public double YPercent { get; set; } // 0..1 (từ trên)
        public float FontSize { get; set; }
        public string Color { get; set; } = "#111827"; // hex
        public bool Bold { get; set; }
    }
    public class StampRequest
    {
        public int FileId { get; set; }
        public List<TextStampDto> Stamps { get; set; } = new();
        public bool CreateNewVersion { get; set; } = true;
    }
}
