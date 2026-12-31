using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Application_Layer.DTOs.IzbDTOs;

namespace Application_Layer.Interfaces
{
    public interface IPaymentService
    {
        Task<string> GetTokenAsync();
        Task<VerifyAccountResponse> VerifyAccountAsync(VerifyAccountRequest request);
        Task<CreateBatchResponse> CreateBatchAsync(CreateBatchRequest request, string bclnumber);
        Task<CreateBatchResponse> CreateBatchFromBCLAsync(string bclnumber);
        Task HandleCallbackAsync(PaymentCallbackRequest request);


    }
}
