using FirstWebAPIProject.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace FirstWebAPIProject
{
    public class ValidationService : IValidationService
    {
        private readonly ApplicationDbContext _appdbContext;

        public ValidationService(ApplicationDbContext appdbContext)
        {
            _appdbContext = appdbContext;
        }

        public bool IsEmailExist(string Email)
        {
            bool IsExist = _appdbContext.Users.Where(e => e.EmailId == Email).Count() > 0;

            return IsExist;
            
        }

        public bool IsUserExist(string UserName)
        {
            bool IsExist = _appdbContext.Users.Where(e => e.UserName == UserName).Count() > 0;

            return IsExist;
        }

        public string CreateJwt(User user)
        {

            var jwtTokenHandler = new JwtSecurityTokenHandler();

            var key = Encoding.ASCII.GetBytes("MyVeryLongRandomJwtSecretKey_2026_XYZ_123456789");

            var identity = new ClaimsIdentity(new Claim[]
            {
                new Claim(ClaimTypes.Role,user.Role),
                new Claim(ClaimTypes.Name,$"{user.UserName}")

            });

            var credentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256);

            var tokenDescriptor = new SecurityTokenDescriptor()
            {
                Subject = identity,
                Expires = DateTime.UtcNow.AddMinutes(30),
                SigningCredentials = credentials
            };
            var token = jwtTokenHandler.CreateToken(tokenDescriptor);
            return jwtTokenHandler.WriteToken(token);
        }


        public string CreateRefreshToken()
        {

            var RandomNo = RandomNumberGenerator.GetInt32(64);

            byte[] tokenBytes = BitConverter.GetBytes(RandomNo);

            var refreshToken = Convert.ToBase64String(tokenBytes);

            var tokenInUser = _appdbContext.Users.Any(e => e.RefreshToken == refreshToken);

            if (tokenInUser)
            {
                return CreateRefreshToken();
            }

            return refreshToken;
        }

        public ClaimsPrincipal GetPrincipalFromExireToken(string token)
        {
            var key = Encoding.ASCII.GetBytes("veryverysecret.....");

            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateAudience = false,
                ValidateIssuer = false,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateLifetime = false
            };
            var tokenHandler = new JwtSecurityTokenHandler();
            SecurityToken securityToken;
            var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out securityToken);
            var jwtSecurityToken = securityToken as JwtSecurityToken;

            if (jwtSecurityToken == null || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
                throw new SecurityTokenException("This is Invalid Token");

            return principal;
        }



    }
}
