using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SupportApi.Models;
using SupportApi.Models.DTO;
using SupportApi.Services.EmailService;
using SupportApi.Services.ServicesProcess.Users;

namespace SupportApi.Services.ServicesProcess.Categories
{
    public class ServiceCategory : IServiceCategory
    {
        private readonly SupportPilarhContext _context;
        private readonly ILogger<ServiceUsers> _logger;
        readonly SqlCommand cmd = new();
        public ServiceCategory(SupportPilarhContext context, ILogger<ServiceUsers> logger)
        {
            _context = context;
            _logger = logger;
        }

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
        public async Task<IEnumerable<dynamic>> GetCategoryList()
        {
            try
            {
                using (SqlConnection conexion = new(_context.Database.GetConnectionString()))
                {
                    await conexion.OpenAsync();
                    cmd.Connection = conexion;
                    var query = @"select c.*, p.priorityName, parent.categoryName parentName 
                                   from support.categories 
                                   c left join support.priorityLevel p on c.priorityId = p.id 
                                   left join support.categories parent on c.parentId = parent.id";
                    cmd.CommandText = (query); 
                    cmd.CommandType = System.Data.CommandType.Text;

                    var categories = new List<DtoCategory>();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            while (await reader.ReadAsync())
                            {
                                var category = new DtoCategory() 
                                {
                                    Id = await reader.GetFieldValueAsync<int>(0),
                                    ParentId = await reader.IsDBNullAsync(1) ? (int?)null : await reader.GetFieldValueAsync<int>(1),
                                    CategoryName = await reader.GetFieldValueAsync<string>(2),
                                    Coments = await reader.GetFieldValueAsync<string>(3),
                                    IsDelegate = await reader.GetFieldValueAsync<bool>(4),
                                    State = await reader.GetFieldValueAsync<bool>(5),
                                    PriorityId = await reader.IsDBNullAsync(6) ? (int?)null : await reader.GetFieldValueAsync<int>(6),
                                    CreatedAt = await reader.GetFieldValueAsync<DateTime>(7),
                                    CreatedUser = await reader.GetFieldValueAsync<string>(8),
                                    UpdatedAt = await reader.IsDBNullAsync(9) ? (DateTime?)null : await reader.GetFieldValueAsync<DateTime>(9),
                                    UpdatedUser = await reader.IsDBNullAsync(10) ? null : await reader.GetFieldValueAsync<string>(10),
                                    PriorityName = await reader.IsDBNullAsync(11) ? null : await reader.GetFieldValueAsync<string>(11),
                                    ParentName = await reader.IsDBNullAsync(12) ? null :  await reader.GetFieldValueAsync<string>(12),

                                };
                                categories.Add(category);
                            }
                        }
                        // Crear listas separadas de padres e hijos
                        var parentCategories = categories.Where(c => c.ParentId == null).ToList();
                        var childCategories = categories.Where(c => c.ParentId != null).ToList();

                        // Relacionar las categorías hijas con sus categorías padres
                        foreach (var parent in parentCategories)
                        {
                            parent.Children = childCategories
                                .Where(c => c.ParentId == parent.Id)
                                .ToList();
                        }
                        return parentCategories;
                    }
                }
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
