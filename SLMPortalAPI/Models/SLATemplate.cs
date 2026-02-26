using Newtonsoft.Json;

namespace SLMPortalAPI.Models
{
    public class SLATemplate
    {
        public int Id { get; set; }
        public string Contract_Id { get; set; }
        public int? ID_Type { get; set; }
        public int? ID_LE { get; set; }
        public int? BU_ID { get; set; }
        public int? ID_Contractor { get; set; }
        public int? ID_MARS { get; set; }
        public string? MARS { get; set; }
        public int? Service_ID { get; set; }
        public int? CriteriaBundle_ID { get; set; }
        public int? BIO_ID { get; set; }
        public string? BIO_Account { get; set; }
        public string? BIO_Email { get; set; }
        public string? BIO_Name { get; set; }
        public int? SPOC_ID { get; set; }
        public string? SPOC_Name { get; set; }
        public int? Service_Manager_ID { get; set; }
        public string? Service_Manager_Name { get; set; }
        public int? System_Manager_ID { get; set; }
        public string? System_Manager_Name { get; set; }
        public int? System_Owner_ID { get; set; }
        public string? System_Owner_Account { get; set; }
        public string? System_Owner_Email { get; set; }
        public string? System_Owner_Name { get; set; }
        public int Prop_Critical { get; set; }
        public int? RTO { get; set; }
        public string? RTO_Measure { get; set; }
        public int? RPO { get; set; }
        public string? RPO_Measure { get; set; }
        public string? Functional_Description { get; set; }
    }
}
