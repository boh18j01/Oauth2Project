using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebApplication2.Entity;
using WebApplication2.Helper;
using WebApplication2.Model;

namespace WebApplication2.Service
{
    public class AuthService : IAuthService
    {
        private readonly UserManager <ApplicationUser> _userManager;
        private readonly JWT jwt;
        public AuthService(UserManager<ApplicationUser> userManager, IOptions<JWT> jwt)
        {

            _userManager = userManager;
            this.jwt = jwt.Value;


        }
        public async Task<AuthModel> AuthenticateAsync(TokenRequest request)
        {


            var user = await _userManager.FindByEmailAsync(request.Email);

            
            if (user== null || !await _userManager.CheckPasswordAsync(user, request.Password))
            {
                return new AuthModel
                {

                    Message = "Email or Password not correct."
                };


            }

            var JWTToken = await CreateToken(user);
            var roleList = await _userManager.GetRolesAsync(user);
              
            AuthModel authModel = new AuthModel
            {
                Email = user.Email,
                FirstName = user.FirstName.ToString(),
                LastName = user.LastName.ToString(),
                Token = new JwtSecurityTokenHandler().WriteToken(JWTToken),
                TokenExpiration = JWTToken.ValidTo,
                IsAuthenticated = true,
                Message = "User authenticated successfully."
            };

            return authModel;

        }
        public async Task<AuthModel> RegisterAsync(RegisterModel model)
        {
            if (await _userManager.FindByEmailAsync(model.Email) != null)
            {
                return new AuthModel
                {

                    Message = "Email already exists."
                };


            }
            if (await _userManager.FindByNameAsync(model.Username) != null)
            {
                return new AuthModel
                {

                    Message = "Name already exists."
                };


            }
            var user = new ApplicationUser
            {
                UserName = model.Username,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName
            };
            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                var problem = string.Empty;
                // cause result is from type usermanager we can found the erorrs (mothod of freamwork to show all the errors of registration that we can have)
                foreach (var error in result.Errors)
                {
                    // to separat between the errors add $ "" {}
                    problem += $"{error.Description},";

                }
                return new AuthModel { Message = problem };
            }
            await _userManager.AddToRoleAsync(user, "User");



            var token = await CreateToken(user);

            return new AuthModel
            {
                Email = user.Email,
                FirstName = user.FirstName.ToString(),
                LastName = user.LastName.ToString(),    
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                TokenExpiration = token.ValidTo,
                IsAuthenticated = true,
                Message = "User registered successfully."
            };


        }

        public async Task<JwtSecurityToken> CreateToken(ApplicationUser user)
        {

            var userClaims = await _userManager.GetClaimsAsync(user);
            var roles = await _userManager.GetRolesAsync(user);
            var roleClaimsList = new List<Claim>();

            foreach (var role in roles)
            {
                roleClaimsList.Add(new Claim("role", role));
            }

            var claims = new []
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim("Uid", user.Id),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())   
            }
            .Union(userClaims)
            .Union(roleClaimsList);


            var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key));
            var sgningCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

            var jwtSecurityToken = new JwtSecurityToken(
                issuer: jwt.Issuer,
                audience: jwt.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(jwt.ExpirationMinutes),
                signingCredentials: sgningCredentials);
            return jwtSecurityToken;
               
           


        }
    }





 }
    
    
    


