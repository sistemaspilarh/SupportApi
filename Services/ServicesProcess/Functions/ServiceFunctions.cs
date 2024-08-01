using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using SupportApi.Models;
using SupportApi.Models.DTO;

namespace SupportApi.Services.ServicesProcess.Functions
{
    public class ServiceFunctions(SupportPilarhContext context) : IServiceFunctions
    {
        private readonly SupportPilarhContext _context = context;
        public async Task<ActionResult<object>> CreateFunction(DtoFunction request)
        {
            object jsonReturn;
            var functionName = await _context.Functions.FirstOrDefaultAsync(c => c.FunctionName == request.FunctionName & c.ParentId == request.ParentId);
            if (functionName != null)
            {
                jsonReturn = new
                {
                    message = "El registro ya esta ingresado en el sistema.",
                    code = 400
                };
                return jsonReturn;
            }
            try
            {
                var function = new Function
                {
                    ParentId = request.ParentId,
                    FunctionName = request.FunctionName.Trim().ToUpper(),
                    Coments = request.Coments.Trim().ToUpper(),
                    State = request.State,
                    CreatedAt = DateTime.Now,
                    CreatedUser = request.CreatedUser,
                };
                _context.Functions.Add(function);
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
        public async Task<ActionResult<object>> UpdateFunction(DtoFunction request)
        {
            object jsonReturn;
            var functionName = await _context.Functions.FirstOrDefaultAsync(c => c.FunctionName == request.FunctionName & c.ParentId == request.ParentId & c.Id != request.Id);
            if (functionName != null)
            {
                jsonReturn = new
                {
                    message = "El registro ya esta ingresado en el sistema.",
                    code = 400
                };
                return jsonReturn;
            }
            try
            {
                var function = await _context.Functions.FindAsync(request.Id);
                if (function != null)
                {
                    function.ParentId = request.ParentId;
                    function.FunctionName = request.FunctionName.Trim().ToUpper();
                    function.Coments = request.Coments.Trim().ToUpper();
                    function.State = request.State;
                    function.UpdatedAt = DateTime.Now;
                    function.UpdatedUser = request.UpdatedUser;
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
        public async Task<IEnumerable<dynamic>> GetFunctionList(int? functionId = null)
        {
            try
            {
                if (functionId.HasValue)
                {
                    var singleFunction = await _context.Functions
                        .Where(c => c.Id == functionId)
                        .Include(c => c.InverseParent)
                        .ThenInclude(sub => sub.InverseParent)
                        .FirstOrDefaultAsync();
                    return singleFunction != null ? [singleFunction] : new List<Function>();
                }
                else
                {
                    var list = await _context.Functions
                        .Where(c => c.ParentId == null)
                        .Include(c => c.InverseParent)
                        .ThenInclude(sub => sub.InverseParent)
                        .ToListAsync();
                    return list;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }
        public async Task<ActionResult<dynamic>> CreateFunctionCategory(DtoFunctionCategory request)
        {
            object jsonReturn;
            var functionCategory = await _context.FunctionCategories.FirstOrDefaultAsync(c => c.FunctionId == request.FunctionId & c.CategoryId == request.CategoryId);
            if (functionCategory != null)
            {
                jsonReturn = new
                {
                    message = "El registro ya existe con la misma función y la misma categoría.",
                    code = 400
                };
                return jsonReturn;
            }
            try
            {
                var item = new FunctionCategory
                {
                    FunctionId = request.FunctionId,
                    CategoryId = request.CategoryId,
                    State = request.State,
                    CreatedAt = DateTime.Now,
                    CreatedUser = request.CreatedUser,
                };
                _context.FunctionCategories.Add(item);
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
        public async Task<ActionResult<dynamic>> UpdateFunctionCategory(DtoFunctionCategory request)
        {
            object jsonReturn;
            var functionCategory = await _context.FunctionCategories.FirstOrDefaultAsync(c => c.FunctionId == request.FunctionId & c.CategoryId == request.CategoryId & c.Id != request.Id);
            if (functionCategory != null)
            {
                jsonReturn = new
                {
                    message = "El registro ya existe con la misma función y la misma categoría.",
                    code = 400
                };
                return jsonReturn;
            }
            try
            {
                var categoryFunction = await _context.FunctionCategories.FindAsync(request.Id);
                if (categoryFunction != null)
                {
                    categoryFunction.FunctionId = request.FunctionId;
                    categoryFunction.CategoryId = request.CategoryId;
                    categoryFunction.State = request.State;
                    categoryFunction.UpdatedAt = DateTime.Now;
                    categoryFunction.UpdatedUser = request.UpdateUser;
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
        public async Task<IEnumerable<dynamic>> GetFunctionCategory(int? id = null)
        {
            try
            {
                if (id.HasValue)
                {
                    var list = await _context.FunctionCategories
                        .Where(c => c.Id == id)
                        .Include(c => c.Function)
                        .Include(c => c.Category)
                        .ToListAsync();
                    return list;
                }
                else
                {
                    var list = await _context.FunctionCategories
                        .Include(c => c.Function)
                        .Include(c => c.Category)
                        .ToListAsync();
                    return list;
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
