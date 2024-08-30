using Microsoft.AspNetCore.Mvc;
using SupportApi.Models.DTO;

namespace SupportApi.Services.ServicesProcess.Functions
{
    public interface IServiceFunctions
    {
        Task<ActionResult<object>> CreateFunction(DtoFunction request);
        Task<ActionResult<object>> UpdateFunction(DtoFunction request);
        Task<dynamic> GetFunctionList();
        Task<ActionResult<object>> CreateFunctionCategory(DtoFunctionCategory request);
        Task<ActionResult<object>> UpdateFunctionCategory(DtoFunctionCategory request);
        Task<IEnumerable<dynamic>> GetFunctionCategory(int id);
        Task<ActionResult<object>> CreateUserFunction(DtoUserFunction request);
        Task<ActionResult<object>> UpdateUserFunction(DtoUserFunction request);
        Task<IEnumerable<dynamic>> GetUserFunctions(int id);
    }
}
