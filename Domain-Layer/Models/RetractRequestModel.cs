using System;
using System.Collections.Generic;
using System.Text;

namespace Domain_Layer.Models
{
    public class RetractRequestModel
    {
        public int Id { get; set; }
        public string PrcnId { get; set; }
        public string Reason { get; set; }
        public int RequestedBy { get; set; }
        public string RequestedByName { get; set; } = string.Empty;
        public DateTime RequestedAt { get; set; }
        public string PrcnStatus { get; set; } = "Pending";
        public string Status { get; set; } = "Pending";
        public string CurrentApprover { get; set; } = "MA";
        public int? ApprovedByMA { get; set; }
        public int? ApprovedByRA { get; set; }
        public int? ApprovedByPMC { get; set; }
        public int? RejectedBy { get; set; }
        public string? RejectionReason { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string Province { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string Satellite { get; set; } = string.Empty;
        public int TotalCount { get; set; }

    }
}
