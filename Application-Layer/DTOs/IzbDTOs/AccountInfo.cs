using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.DTOs.IzbDTOs
{
    public class AccountInfo
    {
        public string farmer_nrc { get; set; }
        public string account_holder_name { get; set; }
        public string nrc_number { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string province { get; set; }
        public string district { get; set; }
        public string account_number { get; set; }
        public string payment_method { get; set; }
    }
}
