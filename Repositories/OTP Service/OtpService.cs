using System;
using System.Linq;
using Microsoft.Extensions.Caching.Memory;

namespace WebApplication3.Repositories.OTPService
{
    public class OtpService
    {
        private readonly IMemoryCache _memoryCache;

        public OtpService(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
        }

        public string GenerateOtp(string key, int length = 6)
        {
            var random = new Random();
            var otp = string.Join("", Enumerable.Range(0, length).Select(_ => random.Next(0, 10)));
            _memoryCache.Set(key, otp, TimeSpan.FromMinutes(5)); // Expires in 5 minutes
            return otp;
        }

        public bool VerifyOtp(string key, string inputOtp)
        {
            if (_memoryCache.TryGetValue(key, out string? cachedOtp))
            {
                return cachedOtp == inputOtp;
            }
            return false;
        }
    }
}
