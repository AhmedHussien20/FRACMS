using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.DTOs.IzbDTOs
{
    public class IzbAuthRequest
    {
        public string client_id { get; set; }
        public string client_secret { get; set; }
        public string grant_type { get; set; } = "client_credentials";
    }
}
