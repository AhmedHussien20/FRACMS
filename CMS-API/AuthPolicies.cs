namespace CMS_API
{
    /// <summary>Names of the authorization policies registered in Startup.</summary>
    public static class AuthPolicies
    {
        /// <summary>Only the bank's token from api/auth/login (BankCallback user), not a portal user's token.</summary>
        public const string BankCallback = "BankCallback";
    }
}
