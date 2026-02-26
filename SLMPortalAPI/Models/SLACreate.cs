namespace SLMPortalAPI.Models
{
    [Keyless]
    public class SLACreate
    {
        public int typeId { get; set; }
        public string SLANumber { get; set; } = string.Empty;
        public int LE_Id { get; set; }
        public string description { get; set; } = string.Empty;
        public string version { get; set; } = string.Empty;
        public int contractorId { get; set; }

    }
}
