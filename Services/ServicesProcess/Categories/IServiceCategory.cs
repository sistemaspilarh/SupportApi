using Microsoft.AspNetCore.Mvc;
using SupportApi.Models.DTO;

namespace SupportApi.Services.ServicesProcess.Categories
{
    public interface IServiceCategory
    {
        Task<ActionResult<object>> CreateCategory(DtoCategory request);
        Task<ActionResult<object>> UpdateCategory(DtoCategory request);
        Task<dynamic> GetCategoryList();
        Task<IEnumerable<dynamic>> GetPriorityLevel();
    }
}
