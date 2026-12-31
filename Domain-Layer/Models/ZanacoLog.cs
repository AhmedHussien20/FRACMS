using System;
using System.Collections.Generic;
using System.Text;

namespace Domain_Layer.Models
{
    public class ZanacoLog
    {
        public int Id { get; set; }
        public string RequestType { get; set; }           // e.g., "VerifyCustomer"
        public string RequestPayload { get; set; }        // Raw JSON or cleaned object
        public string ResponsePayload { get; set; }
        public string ResponseCode { get; set; }          // e.g., ZWS-00 or error
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public bool IsSuccess { get; set; }
    }

}
