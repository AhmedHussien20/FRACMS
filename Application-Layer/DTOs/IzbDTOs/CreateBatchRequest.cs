using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.DTOs.IzbDTOs
{
    public class CreateBatchRequest
    {
        public string reference { get; set; }
        public int count { get; set; }
        public string region_code { get; set; }
        public string service_id { get; set; }
        public decimal total_amount { get; set; }
        public List<BatchTransaction> transactions { get; set; }
    }
}
