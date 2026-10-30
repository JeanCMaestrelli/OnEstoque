using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using OnEstoque.Models;
using OnEstoque.Service;

namespace OnEstoque.Service
{
    public class TokenService
    {
        ConfigToken _configToken;
        public TokenService(ConfigToken configToken)
        {
            _configToken = configToken; 
        }
        public ResponseDtoWithData<string> GerarToken(Usuarios user, Perfis perfil, List<Permissoes> permissoes)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Convert.FromBase64String(_configToken.GetSecret());
            string? Issuer = _configToken.GetIssuer();
            string? Audience = _configToken.GetAudience();

            var claims = new List<Claim>
            {
                new Claim("UserId", user.Id.ToString()),
                new Claim(ClaimTypes.Name, user?.Login ?? string.Empty),
                new Claim("TenantId", user.TenantId.ToString()),
                new Claim("FilialId", user.FilialId?.ToString() ?? string.Empty)
            };

            // Adiciona permissões como claims customizadas
            foreach (var perm in permissoes)
            {
                claims.Add(new Claim($"{perm.CodTela}_Ler", perm.Ler.ToString()));
                claims.Add(new Claim($"{perm.CodTela}_Salvar", perm.Salvar.ToString()));
                claims.Add(new Claim($"{perm.CodTela}_Editar", perm.Editar.ToString()));
                claims.Add(new Claim($"{perm.CodTela}_Excluir", perm.Excluir.ToString()));
            }

            claims.Add(new Claim("VerFiliais", user.VerOutrasFiliais.ToString()));
            claims.Add(new Claim("AprovaES", user.AprovaES.ToString()));
            claims.Add(new Claim("AprovaOC", user.AprovaOC.ToString()));
            claims.Add(new Claim("AprovaOE", user.AprovaOE.ToString()));


            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(1),
                Issuer = Issuer,
                Audience = Audience,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key), 
                    SecurityAlgorithms.HmacSha512Signature),
            };

            var token = tokenHandler.WriteToken(tokenHandler.CreateToken(tokenDescriptor));

            return new ResponseDtoWithData<string>
            {
                IsOk = true,
                Data = new List<string> { token }
            };
        }

    }
}
