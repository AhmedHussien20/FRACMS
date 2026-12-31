using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.DTOs.IzbDTOs
{
    public class BatchTransaction
    {
        public string farmer_nrc { get; set; }
        public string farmer_name { get; set; }
        public string account_number { get; set; }
        public decimal amount { get; set; }
        public string prcn_number { get; set; }
        public string institution_id { get; set; }
        public string sort_code { get; set; }
        public int is_retry { get; set; }
        public int retry_count { get; set; }
    }
}
