namespace SLMPortalAPI.Models
{
    [Keyless]
    public class CostSplit
    {
        public int? ID_Customer { get; set; }
        public string? Customer { get; set; }
        public int? ID_BA { get; set; }
        public string? BA { get; set; }
        public int? Id_Mars { get; set; }
        public decimal? Percentage { get; set; }
        public int? Id_Ma { get; set; }
        public string? Master_agreement { get; set; }
    }
}
