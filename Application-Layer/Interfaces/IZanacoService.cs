using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Application_Layer.DTOs;

namespace Application_Layer.Interfaces
{
    public interface IZanacoService
    {
        Task<VerifyCustomerResponse> VerifyCustomerAsync(string instId, string accountNumber);
        Task<string> SendBankTransferAsync(
    string debitAccount,
    string creditAccount,
    string externalTranRef,
    string amount,
    string name,
    string address,
    string bicCode
);
    }

}
