using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.DTOs
{
    public class BCLTransactionDto
    {
        public int Slno { get; set; }
        public string FarmerNRC { get; set; } = string.Empty;
        public string FarmerName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string PRCNNumber { get; set; } = string.Empty;
        public string AccountNumber { get; set; } = string.Empty;
        public string InstitutionId { get; set; } = string.Empty;
        public bool IsValid { get; set; }
    }
    public class BCLRequestDto
    {
        public string Bclnumber { get; set; } = string.Empty;
        public int? StartIndex {  get; set; }
        public int? BatchSize { get; set; }
    }
}
