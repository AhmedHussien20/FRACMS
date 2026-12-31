using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.Interfaces
{
    public interface IOtpMemoryStore
    {
        string GenerateUniqueOtp(string userNumber);
        bool ValidateOtp(string userNumber, string otp);
    }

}
