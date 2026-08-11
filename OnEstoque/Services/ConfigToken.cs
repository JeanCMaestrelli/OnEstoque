using System.Diagnostics;
using System.Text;
using System.Security.Cryptography;
using Microsoft.IdentityModel.Tokens;
using static System.Net.Mime.MediaTypeNames;

namespace OnEstoque.Service
{
    public class ConfigToken
    {
        private readonly IConfiguration _config;
        public ConfigToken(IConfiguration config)
        {
            _config = config;
        }
        public string GetSecret()
        {
            string? Secret = _config.GetSection("ConfigToken").GetSection("Secret").Value;
            return Secret == null ? "" : Secret;
        }

        public string GetIssuer()
        {
            string? Issuer = _config.GetSection("ConfigToken").GetSection("Issuer").Value;
            return Issuer == null ? "" : Issuer;
        }

        public string GetAudience()
        {
            string? Audience = _config.GetSection("ConfigToken").GetSection("Audience").Value;
            return Audience == null ? "" : Audience;
        }

        private string GenerateSecretKey(int size = 64)
        {
            var bytes = RandomNumberGenerator.GetBytes(size);
            return Convert.ToBase64String(bytes);
        }
    }
}
