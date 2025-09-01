using Azure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SupportApi.Models;
using SupportApi.Models.DTO;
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
        public async Task<ActionResult<object>> CreateCategoryRole(DtoCategoryRole request)
        {
            var response = new CreateTicketResponseDto();
            try
            {
                if (request.SubCategories != null)
                {
                    foreach (var file in request.SubCategories)
                    {
                        var categoryRoleData = await _context.CategoryRoleAccesses
                            .Include(cr => cr.Role)
                            .Include(cr => cr.Category)
                            .Include(cr => cr.SubCategory)
                            .FirstOrDefaultAsync(cr => cr.RoleId == request.RoleId & cr.CategoryId == request.CategoryId & cr.SubCategoryId == file.Id);
                        if (categoryRoleData != null)
                        {
                            response.Message = "Este permiso ya se encuentra registrado. role: " + categoryRoleData.Role.RolName + ", categoría: " + categoryRoleData.Category.CategoryName + ", sub-categoría: " + categoryRoleData.SubCategory.CategoryName + ".";
                            response.Code = 400;
                            return response;
                        }
                        var categoryRole = new CategoryRoleAccess
                        {
                            RoleId = request.RoleId,
                            CategoryId = request.CategoryId,
                            SubCategoryId = file.Id
                        };
                        _context.CategoryRoleAccesses.Add(categoryRole);
                    }
                }
                await _context.SaveChangesAsync();

                response.Message = "Se registró con éxito";
                response.Code = 200;
                return response;
            }
            catch (Exception ex)
            {
                response.Message = "Error creando el permiso.";
                response.Code = 400;
                _logger.LogError("Método: {MethodName} - Error creando el permiso para la categoria. Error: {exMessage}", nameof(CreateCategoryRole), ex.Message.ToString());
                return response;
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
                    message = "La categoría ya esta registrada en el sistema.",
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
            var response = new CreateTicketResponseDto();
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
                                    ParentName = await reader.IsDBNullAsync(12) ? null : await reader.GetFieldValueAsync<string>(12),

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
                response.Message = "Error generando la lista de tickets.";
                response.Code = 400;
                _logger.LogError("Método: {MethodName} - Error creando el permiso para la categoria. Error: {exMessage}", nameof(GetCategoryList), ex.Message.ToString());
                throw;
            }
        }
        public async Task<IEnumerable<dynamic>> GetCategoryListByUserId(int userID)
        {
            var response = new CreateTicketResponseDto();
            try
            {
                using (SqlConnection conexion = new(_context.Database.GetConnectionString()))
                {
                    await conexion.OpenAsync();
                    cmd.Connection = conexion;
                    var query = @"select c.id, c.parentId, c.categoryName, c.coments, c.isDelegate, c.[state], c.priorityId , p.priorityName, parent.categoryName parentName 
from support.users u 
join support.userRoles ur on u.id = ur.userID
join support.categoryRoleAccess cr on cr.roleId = ur.roleID
join support.roles r on cr.roleId = r.id
join support.categories c on cr.subCategoryId = c.id
left join support.priorityLevel p on c.priorityId = p.id
left join support.categories parent on c.parentId = parent.id
-- join support.functionCategories fc on c.id = fc.categoryID
-- join support.userFunctions uf on fc.functionID = uf.functionID
where u.id = @userID and ur.[state] = 1
group by c.id, c.parentId, c.categoryName, c.coments, c.isDelegate, c.[state], c.priorityId, p.priorityName, parent.categoryName
union all
select c.id, c.parentId, c.categoryName, c.coments, c.isDelegate, c.[state], c.priorityId, p.priorityName,  parent.categoryName parentName 
from support.users u 
join support.userRoles ur on u.id = ur.userID
join support.categoryRoleAccess cr on cr.roleId = ur.roleID
join support.roles r on cr.roleId = r.id
join support.categories c on cr.categoryId = c.id
left join support.priorityLevel p on c.priorityId = p.id
left join support.categories parent on c.parentId = parent.id
-- left join support.functionCategories fc on c.id = fc.categoryID
-- left join support.userFunctions uf on fc.functionID = uf.functionID
where u.id = @userID and ur.[state] = 1
group by c.id, c.parentId, c.categoryName, c.coments, c.isDelegate, c.[state], c.priorityId, p.priorityName, parent.categoryName";
                    cmd.CommandText = (query);
                    cmd.CommandType = System.Data.CommandType.Text;
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@userID", userID);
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
                                    PriorityName = await reader.IsDBNullAsync(7) ? null : await reader.GetFieldValueAsync<string>(7),
                                    ParentName = await reader.IsDBNullAsync(8) ? null : await reader.GetFieldValueAsync<string>(8),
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
                response.Message = "Error generando la lista de tickets.";
                response.Code = 400;
                _logger.LogError("Método: {MethodName} - Error obteniendo la lista de categorias por usuario. Error: {exMessage}", nameof(GetCategoryListByUserId), ex.Message.ToString());
                throw;
            }
        }
        public async Task<IEnumerable<dynamic>> GetPriorityLevel()
        {
            var response = new CreateTicketResponseDto();
            try
            {
                var list = await _context.PriorityLevels.Where(c => c.State == true).ToListAsync();
                return list;
            }
            catch (Exception ex)
            {
                response.Message = "Error generando la lista de prioridades.";
                response.Code = 400;
                _logger.LogError("Método: {MethodName} - Error creando el permiso para la categoria. Error: {exMessage}", nameof(GetPriorityLevel), ex.Message.ToString());
                throw;
            }
        }
        public async Task<IEnumerable<dynamic>> GetCategoryRoleList()
        {
            var response = new CreateTicketResponseDto();
            try
            {
                using (SqlConnection conexion = new(_context.Database.GetConnectionString()))
                {
                    await conexion.OpenAsync();
                    cmd.Connection = conexion;
                    var query = @"select cr.id, cr.roleId, r.rolName, c.categoryName categoryName, 
cc.categoryName subCategoryName 
from support.categoryRoleAccess cr
join support.roles r on cr.roleId = r.id
join support.categories c on cr.categoryId = c.id
join support.categories cc on cr.subCategoryId = cc.id";
                    cmd.CommandText = (query);
                    cmd.CommandType = System.Data.CommandType.Text;

                    var roleCatList = new List<CategoryRoleList>();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            while (await reader.ReadAsync())
                            {
                                var category = new CategoryRoleList()
                                {
                                    Id = await reader.GetFieldValueAsync<int>(0),
                                    RoleId = await reader.GetFieldValueAsync<int>(1),
                                    RoleName = await reader.GetFieldValueAsync<string>(2),
                                    CategoryName = await reader.GetFieldValueAsync<string>(3),
                                    SubCategoryName = await reader.GetFieldValueAsync<string>(4)
                                };
                                roleCatList.Add(category);
                            }
                        }
                        return roleCatList;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Método: {MethodName} - Error creando el permiso para la categoria. Error: {exMessage}", nameof(CreateCategoryRole), ex.Message.ToString());
                throw;
            }
        }
        public async Task<bool> DeleteRoleCategoryById(int id)
        {
            var response = new CreateTicketResponseDto();
            try
            {
                var roleCat = await _context.CategoryRoleAccesses.FindAsync(id);

                if (roleCat == null)
                {
                    return false;
                }

                _context.CategoryRoleAccesses.Remove(roleCat);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {

                _logger.LogError("Método: {MethodName} - Error eliminando el permiso para la categoria. Error: {exMessage}", nameof(DeleteRoleCategoryById), ex.Message.ToString());
                return false;
            }

        }

    }
}
