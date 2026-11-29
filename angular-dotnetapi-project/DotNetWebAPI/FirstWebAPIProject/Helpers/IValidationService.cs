using System.Security.Claims;
using FirstWebAPIProject.Models;
namespace FirstWebAPIProject
{
    public interface IValidationService
    {
        bool IsUserExist(string UserName);
        bool IsEmailExist(string Email);
        string CreateJwt(User user);
        string CreateRefreshToken();
        ClaimsPrincipal GetPrincipalFromExireToken(string token);
    }
}
