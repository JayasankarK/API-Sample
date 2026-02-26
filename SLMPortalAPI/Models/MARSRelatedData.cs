namespace SLMPortalAPI.Models
{
    [Keyless]
    public class MARSRelatedData
    {
        public int iD_Customer { get; set; }
        public string customer { get; set; } = string.Empty;
        public int iD_BA { get; set; }
        public string BA { get; set; } = string.Empty;
        public int iD_MA { get; set; }
        public string master_agreement { get; set; } = string.Empty;
    }
}
