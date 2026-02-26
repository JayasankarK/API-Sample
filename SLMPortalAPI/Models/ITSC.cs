using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace SLMPortalAPI.Models
{
    public class ITSC
    {
        public int ID { get; set; }
        public int? RTO { get; set; } 
        public int? RPO { get; set; } 
        public string? RTO_Measure { get; set; } = string.Empty;
        public string? RPO_Measure { get; set; } = string.Empty;
        public DateTime? LastPerformedContinuityTest { get; set; }
        public DateTime? LastUpdateOfITContinuityPlan { get; set; }
    }
}
