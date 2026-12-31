using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.DTOs.IzbDTOs
{
    public class CreateBatchResponse
    {
        public int status { get; set; }
        public string service_id { get; set; }
        public string reference { get; set; }
        public string message { get; set; }
    }

    public class ProcessPaymentRequest
    {
        public string BclNumber { get; set; }
    }
}
