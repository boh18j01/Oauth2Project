using System.IdentityModel.Tokens.Jwt;
using WebApplication2.Entity;
using WebApplication2.Model;

namespace WebApplication2.Service
{
    public interface IAuthService 
    {
        Task<AuthModel> AuthenticateAsync(TokenRequest request);
        Task<AuthModel> RegisterAsync(RegisterModel model);
        Task<JwtSecurityToken> CreateToken(ApplicationUser user);                   

    }
}
