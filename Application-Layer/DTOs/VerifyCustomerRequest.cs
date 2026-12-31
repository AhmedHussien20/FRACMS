namespace Application_Layer.DTOs
{
    public class VerifyCustomerRequest
    {
        public string InstId { get; set; }
        public string AccountNumber { get; set; }
        public string account_holder_name { get; set; }
    }

    public class ZanacoBankTransferRequest
    {
        public string DebitAccount { get; set; }
        public string CreditAccount { get; set; }
        public string ExternalTranRef { get; set; }
        public string Amount { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string BicCode { get; set; }
    }
}
