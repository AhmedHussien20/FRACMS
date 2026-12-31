using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.DTOs.IzbDTOs
{
    public class PaymentCallbackRequest
    {
        public string prcn_number { get; set; }
        public string reference { get; set; }
        public string bankRef { get; set; }
        public int status_code { get; set; }
    }

    public class PaymentCallbackResponse
    {
        public int status_code { get; set; }
        public string message { get; set; }
    }
}
