using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.DTOs.IzbDTOs
{
    public class VerifyAccountResponse
    {
        public string status { get; set; }
        public bool kyc_verified { get; set; }
        public AccountInfo account_info { get; set; }
        public string error_code { get; set; }
        public string message { get; set; }
    }
}
