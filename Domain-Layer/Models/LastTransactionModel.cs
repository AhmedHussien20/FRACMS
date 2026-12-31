using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain_Layer.Models
{
    public class LastTransactionModel
    {
        public int? GinMaxId { get; set; }
        public string? GinMaxTran { get; set; }

    }

    public class LastTransactionModelV2
    {
        public int? RefValue { get; set; }
        public string? TranNo { get; set; }
        public string? Type { get; set; }

    }
}
