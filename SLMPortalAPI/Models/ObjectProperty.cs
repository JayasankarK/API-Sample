namespace SLMPortalAPI.Models
{
    public class ObjectProperty
    {
        public int Id { get; set; } 
        public string? Name { get; set; } = string.Empty;
        public string? Group { get; set; } = string.Empty;
        public string? Type { get; set; } = string.Empty;
        public string? DefaultValue { get; set; } = string.Empty;
    }
}
