using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupportApi.Models;
using SupportApi.Models.DTO;

namespace SupportApi.Services.ServicesProcess.Branches
{
    public class ServiceBranch(SupportPilarhContext context) : IServiceBranch
    {
        private readonly SupportPilarhContext _context = context;

        public async Task<ActionResult<object>> CreateBranch(DtoBranch request)
        {
            object jsonReturn;
            var branchName = await _context.Branches.FirstOrDefaultAsync(b => b.BranchName == request.BranchName);
            if (branchName != null)
            {
                jsonReturn = new
                {
                    message = "La oficina ya esta registrada en el sistema.",
                    code = 400
                };
                return jsonReturn;
            }
            try
            {
                var branch = new Branch
                {
                    BranchName = request.BranchName.Trim().ToUpper(),
                    ContactName = request.ContactName.Trim().ToUpper(),
                    ContactPhone = request.ContactPhone,
                    ContactCellPhone = request.ContactCellPhone,
                    State = request.State,
                    CreatedAt = DateTime.Now,
                    CreatedUser = request.CreatedUser,
                };
                _context.Branches.Add(branch);
                _context.SaveChanges();
                jsonReturn = new { message = "Se registró con éxito", code = 200 };
                return jsonReturn;
            }
            catch (Exception ex)
            {
                jsonReturn = new
                {
                    message = "Error: " + ex.Message,
                    code = 400
                };
                return jsonReturn;
            }

        }
        public async Task<ActionResult<object>> UpdateBranch(DtoBranch request)
        {
            object jsonReturn;
            var branchName = await _context.Branches.FirstOrDefaultAsync(b => b.BranchName == request.BranchName & b.Id != request.Id);
            if (branchName != null)
            {
                jsonReturn = new
                {
                    message = "La oficina ya esta registrada en el sistema.",
                    code = 400
                };
                return jsonReturn;
            }
            try
            {
                var branch = await _context.Branches.FindAsync(request.Id);
                if (branch != null)
                {
                    branch.BranchName = request.BranchName.Trim().ToUpper();
                    branch.ContactName = request.ContactName.Trim().ToUpper();
                    branch.ContactPhone = request.ContactPhone;
                    branch.ContactCellPhone = request.ContactCellPhone;
                    branch.State = request.State;
                    branch.UpdatedAt = DateTime.Now;
                    branch.UpdatedUser = request.UpdatedUser;
                    await _context.SaveChangesAsync();
                }
                jsonReturn = new { message = "Se modificó con éxito", code = 200 };
                return jsonReturn;
            }
            catch (Exception ex)
            {
                jsonReturn = new
                {
                    message = "Error: " + ex.Message,
                    code = 400
                };
                return jsonReturn;
            }
        }
        public async Task<IEnumerable<dynamic>> GetBranchList(int? branchId = null)
        {
            try
            {
                if (branchId.HasValue)
                {
                    var singleBranch = from b in _context.Branches
                                       where b.Id == branchId
                                       join uc in _context.Users on b.CreatedUser equals uc.Id into createdUsers
                                       from uc in createdUsers.DefaultIfEmpty()                                       
                                       join uu in _context.Users on b.UpdatedUser equals uu.Id into updatedUsers
                                       from uu in updatedUsers.DefaultIfEmpty()
                                       select new
                                       {
                                           b.Id,
                                           b.BranchName,
                                           b.ContactName,
                                           b.ContactPhone,
                                           b.ContactCellPhone,
                                           b.State,
                                           b.CreatedAt,
                                           b.CreatedUser,
                                           CreatedUserEmail = uc != null ? uc.Email : null,
                                           b.UpdatedAt,
                                           b.UpdatedUser,
                                           UpdatedUserEmail = uu != null ? uu.Email : null,
                                       };
                    var singleBranchList = await singleBranch.FirstOrDefaultAsync();
                    return singleBranchList != null ? [singleBranchList] : new List<Branch>();
                }
                else
                {
                    var list = from b in _context.Branches
                               join uc in _context.Users on b.CreatedUser equals uc.Id into createdUsers
                               from uc in createdUsers.DefaultIfEmpty()
                               join uu in _context.Users on b.UpdatedUser equals uu.Id into updatedUsers
                               from uu in updatedUsers.DefaultIfEmpty()
                               select new
                               {
                                   b.Id,
                                   b.BranchName,
                                   b.ContactName,
                                   b.ContactPhone,
                                   b.ContactCellPhone,
                                   b.State,
                                   b.CreatedAt,
                                   b.CreatedUser,
                                   CreatedUserEmail = uc != null ? uc.Email : null,
                                   b.UpdatedAt,
                                   b.UpdatedUser,
                                   UpdatedUserEmail = uu != null ? uu.Email : null,
                               };
                    var fLista = await list.ToListAsync();
                    return fLista;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

    }
}
