namespace SLMPortalAPI.Models
{
    [Keyless]
    public class SLANumber
    {
        public string number { get; set; }=string.Empty;
        public string Ident { get; set; } = string.Empty;
        public string FormattedNumber { get; set; } = string.Empty;
    }
}
