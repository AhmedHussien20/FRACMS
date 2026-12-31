using System;
using System.Collections.Generic;
using System.Text;

namespace Domain_Layer.Models
{
    public class BclListingCombinedDto
    {
        public string sTranNo { get; set; }
        public string RcpNo { get; set; }
        public DateTime DtDateTime { get; set; }
        public DateTime? DateVerify { get; set; }
        public string SVendorID { get; set; }
        public string SVendorName { get; set; }
        public string SItemNo { get; set; }
        public string SItemDescr { get; set; }
        public string Province { get; set; }
        public string District { get; set; }
        public string Satelite { get; set; }
        public string SUnit { get; set; }
        public decimal SUnitCost { get; set; }
        public decimal NoOfBags { get; set; }
        public decimal DDocTotal { get; set; }
        public decimal RunningTotal { get; set; }
    }

}
