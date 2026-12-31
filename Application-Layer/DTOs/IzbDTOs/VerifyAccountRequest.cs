using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.DTOs.IzbDTOs
{
    public class VerifyAccountRequest
    {
        public string account_number { get; set; }
        public string institution_code { get; set; }
        public string account_holder_name { get; set; }
    }
}
