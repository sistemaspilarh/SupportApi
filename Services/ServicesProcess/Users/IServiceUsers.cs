using Microsoft.AspNetCore.Mvc;
using SupportApi.Models.DTO;

namespace SupportApi.Services.ServicesProcess.Users
{
    public interface IServiceUsers
    {
        Task<ActionResult<object>> CreateUser(DtoUser request);
        Task<ActionResult<object>> AddRoles(DtoRoles request);
        Task<ActionResult<object>> UpdateRoles(DtoRoles request);
        Task<ActionResult<object>> AddUserRoles(DtoUserRoles request);
        Task<ActionResult<object>> UpdateUserRoles(DtoUserRoles request);
        Task<ActionResult<object>> ValidateUser(string email, string pass, string pushToken);
        //Task<object> ValidateUserAsync(string email, string pass, HttpContext httpContext);
        Task<IEnumerable<dynamic>> GetUserList(int? userId = null);
        Task<ActionResult<object>> UpdateUser(DtoUser request);
        Task<ActionResult<object>> ResetUserPass(DtoResetPass request);
        Task<ActionResult<object>> ValidateToken(string token);
        Task<ActionResult<object>> GetFromToken(string token);
        Task<IEnumerable<dynamic>> GetRoles();
        Task<ActionResult<object>> GenerateOTP(string email);
         Task<ActionResult<object>> ValidateOTP(string email, string secureOTP);
    }
}
