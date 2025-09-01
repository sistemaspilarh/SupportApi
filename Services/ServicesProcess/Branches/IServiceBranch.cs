using Microsoft.AspNetCore.Mvc;
using SupportApi.Models.DTO;

namespace SupportApi.Services.ServicesProcess.Branches
{
    public interface IServiceBranch
    {
        Task<ActionResult<object>> CreateBranch(DtoBranch request); 
        Task<ActionResult<object>> UpdateBranch(DtoBranch request);
        Task<IEnumerable<dynamic>> GetBranchList(int? branchId = null);

    }
}
