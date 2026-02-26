namespace SLMPortalAPI.Models
{
    public class SLAFunction
    {
        public int IdTable { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Dependencies { get; set; } = string.Empty;
        public string Exceptions { get; set; } = string.Empty;
    }
}
