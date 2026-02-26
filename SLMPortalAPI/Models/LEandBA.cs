namespace SLMPortalAPI.Models
{
    public class LEandBA
    {
        public int ID { get; set; }
        public string LE { get; set; } = string.Empty;
        public int? BA_ID { get; set; }
        public string? BACode { get; set; } = string.Empty;
        public string? BA { get; set; } = string.Empty;
    }
}
