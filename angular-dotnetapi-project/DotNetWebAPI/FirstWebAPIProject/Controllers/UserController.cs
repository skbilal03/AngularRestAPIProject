using FirstWebAPIProject;
using FirstWebAPIProject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace FirstWebAPIProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly ApplicationDbContext _appdbContext;

        private readonly IValidationService _validationService;

        public UserController(ApplicationDbContext appdbContext, IValidationService validationService)
        {
            _appdbContext = appdbContext;
            _validationService = validationService;
        }

        // GET: api/<UserController>
        //[HttpGet]
        //public IEnumerable<string> Get()
        //{
        //    return new string[] { "value1", "value2" };
        //}

        // GET api/<UserController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<UserController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<UserController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<UserController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }

        [HttpPost("authenticate")]
        public async Task<IActionResult> Authenticate([FromBody] User userObj)
        {
            try
            {

                if (userObj == null)
                {
                    return BadRequest();
                }

                var user = await _appdbContext.Users.FirstOrDefaultAsync
                                        (x => x.UserName == userObj.UserName);

                if (user == null)
                {
                    return NotFound(new { Message = "User Not Found" });
                }
                if (!PasswordHasher.VerifyPassword(userObj.Password, user.Password))
                {
                    return BadRequest(new { Message = "Password Is Incorrect!" });
                }

                user.Token = _validationService.CreateJwt(user);
                var newAccessToken = user.Token;
                var newRefreshToken = _validationService.CreateRefreshToken();
                user.RefreshToken = newRefreshToken;
                user.RefreshTokenExpiryTime = DateTime.Now.AddDays(5);
                await _appdbContext.SaveChangesAsync();

                //return Ok(new { Token=user.Token,
                //    Message = "Login Success!" });

                return Ok(new TokenApiDto()
                {
                    AccessToken = newAccessToken,
                    RefreshToken = newRefreshToken
                });

            }

            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterUser([FromBody] User userObj)
        {
            if (userObj == null)
            {
                return BadRequest();
            }
            if (_validationService.IsUserExist(userObj.UserName))
            {
                return BadRequest(new { Message = "User Already Exist!" });
            }
            if (_validationService.IsEmailExist(userObj.email))
            {
                return BadRequest(new { Message = "Email Already Exist!" });
            }

            userObj.EmailId = userObj.EmailId;
            userObj.Password = PasswordHasher.HashPassword(userObj.Password);
            userObj.Role = "Admin";
            userObj.Token = "";
            await _appdbContext.Users.AddAsync(userObj);
            await _appdbContext.SaveChangesAsync();

            return Ok(new { Message = "User Registered!" });
        }

       
        [HttpGet]
        //[ResponseType(typeof(List<User>))]
        [Authorize]
        public async Task<IActionResult> GetAllUsers()
        {
            //return Ok(await _authdbContext.Users.ToListAsync());
            var modelTemp = await _appdbContext.Users.ToListAsync();
            var data = JsonConvert.SerializeObject(modelTemp);
            return Ok(data);
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh(TokenApiDto tokenApiDto)
        {
            try
            {
                if (tokenApiDto is null)
                    return BadRequest("Invalid Client Request");

                string accessToken = tokenApiDto.AccessToken;
                string refreshToken = tokenApiDto.RefreshToken;
                var principal = _validationService.GetPrincipalFromExireToken(accessToken);
                var username = principal.Identity.Name;
                var user = await _appdbContext.Users.FirstOrDefaultAsync(u => u.UserName == username);
                if (user is null || user.RefreshToken != refreshToken || user.RefreshTokenExpiryTime <= DateTime.Now)
                    return BadRequest("Invalid Request");
                var newAccessToken = _validationService.CreateJwt(user);
                var newRefreshToken = _validationService.CreateRefreshToken();
                user.RefreshToken = newRefreshToken;
                await _appdbContext.SaveChangesAsync();
                return Ok(new TokenApiDto()
                {
                    AccessToken = newAccessToken,
                    RefreshToken = newRefreshToken
                });

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
    }
}
