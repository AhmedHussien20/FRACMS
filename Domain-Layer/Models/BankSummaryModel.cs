using System;
using System.Collections.Generic;
using System.Text;

namespace Domain_Layer.Models
{
    public class BankSummaryModel
    {
        public byte Type { get; set; }
        public decimal BankBal { get; set; }
        public string BankName { get; set; }
    }

    public class BankCodeModel
    { 
        public string BANKCODE { get; set; }
    }
}
