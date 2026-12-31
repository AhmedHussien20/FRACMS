using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Crop_Management_System.Pages.Transactions
{
    public class BCLTransactionItem
    {
        public int Slno { get; set; }
        public string FarmerNrc { get; set; }
        public string FarmerName { get; set; }
        public decimal Amount { get; set; }
        public string PrcnNumber { get; set; }
        public string AccountNumber { get; set; }
        public string InstitutionId { get; set; }
        public int IsValid { get; set; }
    }

    public class BCLTransactionsModel : PageModel
    {
        private readonly IConfiguration _config;

        public BCLTransactionsModel(IConfiguration config)
        {
            _config = config;
        }

        public List<BCLTransactionItem> Transactions { get; set; } 
        public string ErrorMessage { get; set; }
        public int CurrentPage { get; set; } = 1;
        public int BatchSize { get; set; } = 10; 

        public void OnGet(string _bclnumber, int _page = 1)
        {
            CurrentPage = _page;
            int startIndex = (_page - 1) * BatchSize;

            string connStr = _config.GetConnectionString("DefaultConnection");

            using var conn = new SqlConnection(connStr);
            using var cmd = new SqlCommand("BCLGetTransactions", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@bclnumber", _bclnumber);
            cmd.Parameters.AddWithValue("@startIndex", startIndex);
            cmd.Parameters.AddWithValue("@batchSize", BatchSize);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            // لو الـ SP رجع error column
            if (reader.GetName(0) == "result")
            {
                ErrorMessage = "BCL number not found.";
                return;
            }

            while (reader.Read())
            {
                Transactions.Add(new BCLTransactionItem
                {
                    Slno = reader.GetInt32(reader.GetOrdinal("slno")),
                    FarmerNrc = reader["farmer_nrc"]?.ToString(),
                    FarmerName = reader["farmer_name"]?.ToString(),
                    Amount = reader.GetDecimal(reader.GetOrdinal("amount")),
                    PrcnNumber = reader["prcn_number"]?.ToString(),
                    AccountNumber = reader["account_number"]?.ToString(),
                    InstitutionId = reader["institution_id"]?.ToString(),
                    IsValid = (int)reader["IsValid"]
                });
            }
        }
    }
}