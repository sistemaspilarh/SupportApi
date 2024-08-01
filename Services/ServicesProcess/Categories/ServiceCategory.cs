using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupportApi.Models;
using SupportApi.Models.DTO;

namespace SupportApi.Services.ServicesProcess.Categories
{
    public class ServiceCategory(SupportPilarhContext context) : IServiceCategory
    {
        private readonly SupportPilarhContext _context = context;

        public async Task<ActionResult<object>> CreateCategory(DtoCategory request)
        {
            object jsonReturn;
            var categoryName = await _context.Categories.FirstOrDefaultAsync(c => c.CategoryName == request.CategoryName & c.ParentId == request.ParentId);
            if (categoryName != null)
            {
                jsonReturn = new
                {
                    message = "La categoría ya esta registrada en el sistema.",
                    code = 400
                };
                return jsonReturn;
            }
            try
            {
                var category = new Category
                {
                    ParentId = request.ParentId,
                    CategoryName = request.CategoryName.Trim().ToUpper(),
                    Coments = request.Coments.Trim().ToUpper(),
                    IsDelegate = request.IsDelegate,
                    State = request.State,
                    CreatedAt = DateTime.Now,
                    CreatedUser = request.CreatedUser
                };
                _context.Categories.Add(category);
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
        public async Task<ActionResult<object>> UpdateCategory(DtoCategory request)
        {
            object jsonReturn;
            var categoryName = await _context.Categories.FirstOrDefaultAsync(c => c.CategoryName == request.CategoryName & c.ParentId == request.ParentId & c.Id != request.Id);
            if (categoryName != null)
            {
                jsonReturn = new
                {
                    message = "La categoría ya esta registrado en el sistema.",
                    code = 400
                };
                return jsonReturn;
            }
            try
            {
                var category = await _context.Categories.FindAsync(request.Id);
                if (category != null)
                {
                    category.CategoryName = request.CategoryName.Trim().ToUpper();
                    category.ParentId = request.ParentId;
                    category.Coments = request.Coments.Trim().ToUpper();
                    category.IsDelegate = request.IsDelegate;
                    category.State = request.State;
                    category.UpdatedUser = request.UpdatedUser;
                    category.UpdatedAt = DateTime.Now;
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
        public async Task<IEnumerable<dynamic>> GetCategoryList(int? categoryId = null)
        {
            try
            {
                if (categoryId.HasValue)
                {
                    var singleCategory = await _context.Categories
                        .Where(c => c.Id == categoryId)
                        .Include(c => c.InverseParent)
                        .ThenInclude(sub => sub.InverseParent)
                        .FirstOrDefaultAsync();

                    return singleCategory != null ? [singleCategory] : new List<Category>();
                }
                else
                {
                    var list = await _context.Categories
                        .Where (c => c.ParentId == null)
                        .Include(c => c.InverseParent)
                        .ThenInclude (sub => sub.InverseParent)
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
