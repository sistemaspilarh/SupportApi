using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using SupportApi.Models;
using SupportApi.Models.DTO;
using SupportApi.Services.EmailService;
using SupportApi.Services.ProcessQueue;
using SupportApi.Services.ServicesProcess.Tickets;
using SupportApi.Services.SmsService;

namespace SupportApi.Services.ServicesProcess.Functions
{
    public class ServiceFunctions : IServiceFunctions
    {
        private readonly SupportPilarhContext _context;
        private readonly ILogger<ServiceFunctions> _logger;

        public ServiceFunctions(SupportPilarhContext context, ILogger<ServiceFunctions> logger)
        {
            _context = context;
            _logger = logger;
        }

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
                _logger.LogInformation("Informativo - Método: {MethodName} - Se creó con éxito la función: {functionName} | Procesado por: {createdUser}", nameof(CreateFunction), request?.FunctionName, request?.CreatedUser);
                return jsonReturn;
            }
            catch (Exception ex)
            {
                jsonReturn = new
                {
                    message = "Error: " + ex.Message,
                    code = 400
                };
                _logger.LogError("Método: {MethodName} - Error creando la función: {functionName} | Procesado por: {createdUser} - Error: {exMessage}", nameof(CreateFunction), request.FunctionName, request?.CreatedUser, ex.Message.ToString());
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
                _logger.LogInformation("Informativo - Método: {MethodName} - Se modificó con éxito la función: {functionName} | Procesado por: {createdUser}", nameof(UpdateFunction), request?.FunctionName, request?.CreatedUser);
                return jsonReturn;
            }
            catch (Exception ex)
            {
                jsonReturn = new
                {
                    message = "Error: " + ex.Message,
                    code = 400
                };
                _logger.LogError("Método: {MethodName} - Error modificando la función: {functionName} | Procesado por: {createdUser} - Error: {exMessage}", nameof(UpdateFunction), request.FunctionName, request?.CreatedUser, ex.Message.ToString());
                return jsonReturn;
            }
        }
        public async Task<dynamic> GetFunctionList()
        {
            try
            {
                var functions = await _context.Functions.ToListAsync();

                // Filtrar categorías padres (las que no tienen ParentId)
                var parentFunctions = functions
                    .Where(c => c.ParentId == null)
                    .OrderBy(c => c.FunctionName)
                    .ToList();

                // Filtrar hijas (las que tienen ParentId)
                var childFunctions = functions
                    .Where(c => c.ParentId != null)
                    .OrderBy(c => c.FunctionName)
                    .ToList();

                // Retornar las dos listas como un objeto dinámico
                return new
                {
                    Parents = parentFunctions,
                    Children = childFunctions
                };
            }
            catch (Exception ex)
            {
                _logger.LogError("Método: {MethodName} - Error obteniendo la lista de funciones. - Error: {exMessage}", nameof(CreateFunction), ex.Message.ToString());
                Console.WriteLine(ex.Message);
                throw;
            }
        }
        public async Task<ActionResult<dynamic>> CreateFunctionCategory(DtoFunctionCategory request)
        {
            var response = new CreateTicketResponseDto();
            try
            {
                if (request.SubCategories != null)
                {
                    foreach (var file in request.SubCategories)
                    {
                        var functionCategory = await _context.FunctionCategories
                            .Include(c => c.Category)
                            .Include(c => c.Function)
                            .FirstOrDefaultAsync(c => c.FunctionId == request.FunctionId & c.CategoryId == file.Id);
                        if (functionCategory != null)
                        {
                            response.Message = "Este registro ya existe con la misma función y la misma categoría. función: " + functionCategory.Function.FunctionName + ", categoría: " + functionCategory.Category.CategoryName + ".";
                            response.Code = 400;
                            return response;
                        }
                        var item = new FunctionCategory
                        {
                            FunctionId = request.FunctionId,
                            CategoryId = file.Id,
                            State = request.State,
                            CreatedAt = DateTime.Now,
                            CreatedUser = request.CreatedUser,
                        };
                        _context.FunctionCategories.Add(item);
                    }
                   await _context.SaveChangesAsync();
                }
                response.Message = "Se registró con éxito";
                response.Code = 200;
                return response;
            }
            catch (Exception ex)
            {
                response.Message = "Error creando la función.";
                response.Code = 400;
                _logger.LogError("Método: {MethodName} - Error creando la función con id: {functionId} y las categorías: {categoryId} | Procesado por: {createdUser} - Error: {exMessage}", nameof(CreateFunctionCategory), request.FunctionId, request.SubCategories, request?.CreatedUser, ex.Message.ToString());
                return response;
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
                _logger.LogInformation("Informativo - Método: {MethodName} - Se modificó con éxito la función con id: {functionId} y la categoría con id: {categoryId} | Procesado por: {createdUser}", nameof(UpdateFunctionCategory), request?.FunctionId, request?.CategoryId, request?.CreatedUser);
                return jsonReturn;
            }
            catch (Exception ex)
            {
                jsonReturn = new
                {
                    message = "Error: " + ex.Message,
                    code = 400
                };
                _logger.LogError("Método: {MethodName} - Error modificando la función con id: {functionId} y la categoría con id: {categoryId} | Procesado por: {createdUser} | - Error: {exMessage}", nameof(UpdateFunctionCategory), request.FunctionId, request.CategoryId, request?.CreatedUser, ex.Message.ToString());
                return jsonReturn;
            }
        }
        public async Task<IEnumerable<dynamic>> GetFunctionCategory(int id)
        {
            try
            {
                var list = await _context.FunctionCategories
                    .AsNoTracking()
                    .Where(c => c.FunctionId == id)
                    .Include(c => c.Function)
                        .ThenInclude(f => f.Parent)
                    .Include(c => c.Category)
                        .ThenInclude(f => f.Parent)
                    .ToListAsync();
                return list;

            }
            catch (Exception ex)
            {
                _logger.LogError("Método: {MethodName} - Error obteniendo la lista de funciones y categorías. - Error: {exMessage} ", nameof(GetFunctionCategory), ex.Message.ToString());

                throw;
            }
        }
        public async Task<ActionResult<dynamic>> CreateUserFunction(DtoUserFunction request)
        {
            object jsonReturn;
            var userFunction = await _context.UserFunctions.FirstOrDefaultAsync(c => c.UserId == request.UserID & c.FunctionId == request.FunctionID);
            if (userFunction != null)
            {
                jsonReturn = new
                {
                    message = "El registro ya existe con el mismo usuario y el mismo cargo.",
                    code = 400
                };
                return jsonReturn;
            }
            try
            {
                var item = new UserFunction
                {
                    UserId = request.UserID,
                    FunctionId = request.FunctionID,
                    State = request.State,
                    CreatedAt = DateTime.Now,
                    CreatedUser = request.CreatedUser,
                };
                _context.UserFunctions.Add(item);
                _context.SaveChanges();
                jsonReturn = new { message = "Se registró con éxito", code = 200 };
                _logger.LogInformation("Informativo - Método: {MethodName} - Se registró con éxito la función con id: {functionId}  para el usuario con id: {email} | Procesado por: {createdUser}", nameof(CreateUserFunction), request?.FunctionID, request?.UserID, request?.CreatedUser);

                return jsonReturn;
            }
            catch (Exception ex)
            {
                jsonReturn = new
                {
                    message = "Error: " + ex.Message,
                    code = 400
                };
                _logger.LogError("Método: {MethodName} - Error registrando la función con id: {functionId} para el usuario con id: {email} | Procesado por: {createdUser} | - Error: {exMessage}", nameof(CreateUserFunction), request.FunctionID, request.UserID, request?.CreatedUser, ex.Message.ToString());

                return jsonReturn;
            }
        }
        public async Task<ActionResult<dynamic>> UpdateUserFunction(DtoUserFunction request)
        {
            object jsonReturn;
            var userFunction = await _context.UserFunctions.FirstOrDefaultAsync(c => c.UserId == request.UserID & c.FunctionId == request.FunctionID & c.Id != request.Id);
            if (userFunction != null)
            {
                jsonReturn = new
                {
                    message = "El registro ya existe con el mismo usuario y el mismo cargo.",
                    code = 400
                };
                return jsonReturn;
            }
            try
            {
                var item = await _context.UserFunctions.FindAsync(request.Id);
                if (item != null)
                {
                    item.UserId = request.UserID;
                    item.FunctionId = request.FunctionID;
                    item.State = request.State;
                    item.UpdatedAt = DateTime.Now;
                    item.UpdatedUser = request.UpdatedUser;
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
                _logger.LogError("Método: {MethodName} - Error modificando la función con id: {functionId} para el usuario con id: {email} | Procesado por: {createdUser} | - Error: {exMessage}", nameof(CreateUserFunction), request.FunctionID, request.UserID, request?.CreatedUser, ex.Message.ToString());

                return jsonReturn;
            }
        }
        public async Task<IEnumerable<dynamic>> GetUserFunctions(int id)
        {
            try
            {
                var list = await _context.UserFunctions
                    .Where(c => c.UserId == id)
                    .Include(c => c.User)
                    .Include(c => c.Function)
                        .ThenInclude(f => f.Parent)
                    .ToListAsync();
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
