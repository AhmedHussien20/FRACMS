using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Application_Layer.Interfaces
{
    public interface ISwishOtpService
    {
        Task<bool> SendOtpAsync(string userNumber, string message);
    }


}
