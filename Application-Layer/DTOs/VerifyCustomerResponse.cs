using System;

namespace Application_Layer.DTOs
{
    public class VerifyCustomerResponse
    {
        public string RespCode { get; set; }
        public string RespDesc { get; set; }
        public string Name { get; set; }
        public string AccountNumber { get; set; }
        public string InstitutionId { get; set; }
        public string InstitutionName { get; set; }
        public string RRN { get; set; }
        public DateTime Timestamp { get; set; }
    }

}
