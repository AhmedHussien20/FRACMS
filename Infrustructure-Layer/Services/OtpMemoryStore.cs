using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Application_Layer.Interfaces;

namespace Infrustructure_Layer.Services
{
    public class OtpMemoryStore : IOtpMemoryStore
    {
        private readonly Dictionary<string, OtpEntry> _otpStorage = new Dictionary<string, OtpEntry>();
        private readonly HashSet<string> _activeOtps = new HashSet<string>(); // to prevent duplicate OTPs
        private readonly object _lock = new object();

        public string GenerateUniqueOtp(string userNumber)
        {
            lock (_lock)
            {
                // Clean expired entries first (e.g., older than 5 minutes)
                var expired = _otpStorage
                    .Where(kv => (DateTime.UtcNow - kv.Value.CreatedAt).TotalMinutes > 5)
                    .Select(kv => kv.Key)
                    .ToList();

                foreach (var key in expired)
                {
                    _activeOtps.Remove(_otpStorage[key].Otp);
                    _otpStorage.Remove(key);
                }

                string otp;
                var rnd = new Random();
                do
                {
                    otp = rnd.Next(1000, 9999).ToString();
                }
                while (_activeOtps.Contains(otp));

                _otpStorage[userNumber] = new OtpEntry
                {
                    Otp = otp,
                    CreatedAt = DateTime.UtcNow
                };

                _activeOtps.Add(otp);
                return otp;
            }
        }

        public bool ValidateOtp(string userNumber, string otp)
        {
            lock (_lock)
            {
                if (!_otpStorage.ContainsKey(userNumber))
                    return false;

                var entry = _otpStorage[userNumber];
                var valid = entry.Otp == otp && (DateTime.UtcNow - entry.CreatedAt).TotalMinutes <= 5;

                if (valid)
                {
                    _otpStorage.Remove(userNumber);
                    _activeOtps.Remove(otp);
                }

                return valid;
            }
        }
    }

    public class OtpEntry
    {
        public string Otp { get; set; }
        public DateTime CreatedAt { get; set; }
    }


}
