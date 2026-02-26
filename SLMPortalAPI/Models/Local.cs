using System.ComponentModel.DataAnnotations;

namespace SLMPortalAPI.Models
{
    public class Local
    {
        [Key]
        public int TNID { get; set; }
        public string Value1031 { get; set; } = string.Empty;
        public string Value1033 { get; set; } = string.Empty;
        public string TN { get; set; } = string.Empty;
    }
}
