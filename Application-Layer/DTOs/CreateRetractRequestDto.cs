using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.DTOs
{
    public class CreateRetractRequestDto
    {
        public string PrcnId { get; set; }
        public string Reason { get; set; }
        public int RequestedBy { get; set; }
    }

    public class ApproveRetractRequestDto
    {
        public int Id { get; set; }
        public string Action { get; set; }
        public string RejectionReason { get; set; }
        public int ApproverId { get; set; }

    }
    public class RetractRequestFilterDto
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string SearchTerm { get; set; } = "";
        public string Status { get; set; } = "";
        public int UserId { get; set; }
        public string District { get; set; } = "";
        public string Province { get; set; } = "";
        public string Satellite { get; set; } = "";
    }
}
