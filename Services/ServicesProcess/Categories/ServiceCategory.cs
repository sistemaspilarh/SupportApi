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
                    PriorityId = request.PriorityId,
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
                    category.PriorityId = request.PriorityId;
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
        public async Task<dynamic> GetCategoryList()
        {
            try
            {
                // Obtener todas las categorías
                var categories = await _context.Categories.ToListAsync();

                // Filtrar categorías padres (las que no tienen ParentId)
                var parentCategories = categories
                    .Where(c => c.ParentId == null)
                    .OrderBy(c => c.CategoryName)
                    .ToList();

                // Filtrar categorías hijas (las que tienen ParentId)
                var childCategories = categories
                    .Where(c => c.ParentId != null)
                    .OrderBy(c => c.CategoryName)
                    .ToList();

                // Asignar prioridades a las categorías hijas
                var childListWithPriority = childCategories
                    .GroupJoin(
                        _context.PriorityLevels,
                        c => c.PriorityId,
                        p => p.Id,
                        (c, pGroup) => new { Child = c, Priority = pGroup.FirstOrDefault() }
                    )
                    .ToList();

                // Retornar las dos listas como un objeto dinámico
                return new
                {
                    Parents = parentCategories,
                    Children = childListWithPriority.Select(c => new { c.Child, c.Priority })
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }
        public async Task<IEnumerable<dynamic>> GetPriorityLevel()
        {
            try
            {
                var list = await _context.PriorityLevels.Where(c => c.State == true).ToListAsync();
                return list;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }
    }
}
