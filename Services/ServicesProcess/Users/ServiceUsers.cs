using Azure;
using Azure.Core;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using Org.BouncyCastle.Asn1.Ocsp;
using SupportApi.Models;
using SupportApi.Models.DTO;
using SupportApi.Services.EmailService;
using SupportApi.Services.ProcessQueue;
using SupportApi.Services.SmsService;
using System.IdentityModel.Tokens.Jwt;
using System.Numerics;
using System.Reflection.Metadata;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
namespace SupportApi.Services.ServicesProcess.Users
{
    public class ServiceUsers : IServiceUsers
    {
        private readonly string masterKey;
        private readonly SupportPilarhContext _context;
        private readonly IEmailService _emailService;
        private readonly ILogger<ServiceUsers> _logger;
        private readonly ISmsService _smsService;
        private readonly IBackgroundProcess _taskQueue;

        public ServiceUsers(SupportPilarhContext context, IEmailService emailService, ISmsService smsService, IBackgroundProcess taskQueue, IConfiguration config, ILogger<ServiceUsers> logger)
        {
            _context = context;
            _emailService = emailService;
            _smsService = smsService;
            _taskQueue = taskQueue;
            _logger = logger;
            var masterKeySetting = config.GetSection("settings:masterKey").Value;
            if (masterKeySetting == null)
            {
                masterKey = "";
            }
            else
            {
                masterKey = masterKeySetting;
            }
        }

        private readonly string firmaHtml = $@"
<table style='font-family: Segoe UI, Arial, sans-serif; font-size: 12px; color: #2C3E50; border-radius: 20px; background-color: #f0f0f0; padding: 5px;'>
    <tr>
        <td >
            <p style='font-weight: bold; margin: 0; font-size: 16px;'>INFORMÁTICA</p>
            <p style='margin: 0;'>PILARH OPDF</p> 
            <p style='margin: 5px 0;'>Correo Electrónico: <a href='mailto:sistemas@pilarh-opdf.org' style='color: #1a0dab;'>sistemas@pilarh-opdf.org</a></p> 
            <p style='margin: 5px 0;  font-weight: bold;'>Teléfonos:</p>
            <ul style='list-style-type: none; padding-left: 0; margin: 5px 0;'>
                <li style='margin: 0;'>+504-2662-5663</li>
                <li style='margin: 0;'>+504-2662-2749</li>
                <li style='margin: 0;'>+504-2662-0723</li>
            </ul>
            <p style='margin: 5px 0; font-weight: bold;'>Extensiones:</p>
            <ul style='list-style-type: none; padding-left: 0; margin: 5px 0;'>
                <li style='margin: 0;'>Ext: 107</li>
                <li style='margin: 0;'>Ext: 108</li>
            </ul>
        </td>
    </tr>
</table>";
        private readonly string mensajeConfidencialidad = @"
<p style='font-family: Segoe UI, Arial, sans-serif; font-size: 12px; color: #555555;'>
    Este mensaje y sus archivos adjuntos pueden contener información confidencial de PILARH OPDF. 
    Si usted no es el destinatario previsto, por favor notifíquenos de inmediato y elimine este mensaje. 
    Cualquier uso no autorizado de su contenido está prohibido.
</p>";

        public async Task<ActionResult<object>> CreateUser(DtoUser request)
        {
            var response = new CreateTicketResponseDto();
            var email = await _context.Users.FirstOrDefaultAsync(r => r.Email == request.Email);
            if (email != null)
            {
                response.Message = "El correo ya esta registrado en el sistema.";
                response.Code = 400;
                return response;
            }
            string hash = "";
            var pass = Helpers.Helpers.GenerateRandomString();
            var originalPass = pass;
            pass += masterKey;
            try
            {
                var urlLink = _context.Settings.Where(s => s.State == true).FirstOrDefault()?.UrlLink;
                using (MD5 md5 = MD5.Create())
                {
                    hash = Helpers.Helpers.GetMd5Hash(md5, pass);
                }
                var user = new User
                {
                    BranchId = request.BranchID,
                    Email = request.Email.Trim().ToLower(),
                    Hash = hash,
                    FirstName = request.FirstName.Trim().ToUpper(),
                    LastName = request.LastName.Trim().ToUpper(),
                    CellPhone = request.CellPhone.Trim(),
                    State = request.State,
                    Recent = true,
                    UserName = request.UserName.Trim().ToUpper(),
                    Ip = request.IP,
                    CreatedAt = DateTime.Now,
                    CreatedUser = request.CreatedUser.Trim().ToLower(),
                };
                _context.Users.Add(user);
                _context.SaveChanges();
                //Send Email
                string cuerpoTxt = $@"
<html>
<body>
    <!-- Tabla para el degradado -->
    <table cellpadding='0' cellspacing='0' style='font-family: Segoe UI, Arial, sans-serif; font-size: 13px; color: #2C3E50; padding: 5px;'> 
        <tr>
            <td>
               Hola {user.FirstName} {user.LastName}, Se ha registrado el correo {request.Email} , el cual servirá como usuario para el sistema de Soporte Técnico de Pilarh OPDF. 
            </td>
        </tr>
        <tr>
           <td>
            Tu contraseña temporal es la siguiente: {originalPass}
            </td>
        </tr>
        <tr>
           <td >
            <a href='{urlLink}/supportList' style='color: #2980B9; text-decoration: none;'>Sistema de Soporte Pilarh</a>
            </td>
        </tr>
    </table>
<br>
<br>
<hr>
<br>
<br>
{firmaHtml}
<br>
<br>
{mensajeConfidencialidad}
</body>
</html>
";
                var dtoEmail = new DtoEmail
                {
                    To = request.Email.Trim(),
                    Subject = "Nuevo Usuario del Sistema de Soporte Pilarh",
                    Body = cuerpoTxt
                };
                await _emailService.SendEmail(dtoEmail);
                response.Message = "Se registró con éxito";
                response.Code = 200;
                _logger.LogInformation("Informativo - Método: {MethodName} - Se creó un nuevo usuario con email: {email}", nameof(CreateUser), request?.Email);
                return response;
            }
            catch (Exception ex)
            {
                response.Message = "Error: " + ex.Message;
                response.Code = 400;
                _logger.LogError("Método: {MethodName} - Error creando el usuario con email: {email} - Error: {exMessage}", nameof(CreateUser), request.Email, ex.Message.ToString());
                return response;
            }
        }
        public async Task<ActionResult<object>> AddRoles(DtoRoles request)
        {
            var response = new CreateTicketResponseDto();
            var rolName = await _context.Roles.FirstOrDefaultAsync(r => r.RolName == request.RolName);
            if (rolName != null)
            {
                response.Message = "El rol ya esta registrada en el sistema.";
                response.Code = 400;
                return response;
            }
            try
            {
                var roles = new Role
                {
                    Id = request.Id,
                    RolName = request.RolName.Trim().ToUpper(),
                    State = request.State,
                };
                _context.Roles.Add(roles);
                await _context.SaveChangesAsync();

                response.Message = "Se registró con éxito";
                response.Code = 200;
                _logger.LogInformation("Informativo - Método: {MethodName} - Se agregó un nuevo rol: {rolName}", nameof(AddRoles), request?.RolName);
                return response;
            }
            catch (Exception ex)
            {
                response.Message = "Error: " + ex.Message;
                response.Code = 400;
                _logger.LogError("Método: {MethodName} - Error creando el rol : {rolName} - Error: {exMessage}", nameof(AddRoles), request.RolName, ex.Message.ToString());
                return response;
            }
        }
        public async Task<ActionResult<object>> UpdateRoles(DtoRoles request)
        {
            var response = new CreateTicketResponseDto();
            try
            {
                var rolName = await _context.Roles.FirstOrDefaultAsync(r => r.RolName == request.RolName & r.Id != request.Id);
                if (rolName != null)
                {
                    response.Message = "El rol ya esta registrada en el sistema.";
                    response.Code = 400;
                    return response;
                }
                var rol = await _context.Roles.FindAsync(request.Id);
                if (rol != null)
                {
                    rol.RolName = request.RolName.Trim().ToUpper();
                    rol.State = request.State;
                    await _context.SaveChangesAsync();
                }
                response.Message = "Se modificó con éxito";
                response.Code = 200;
                _logger.LogInformation("Informativo - Método: {MethodName} - Se agregó un nuevo rol: {rolName}", nameof(UpdateRoles), request?.RolName);
                return response;
            }
            catch (Exception ex)
            {
                response.Message = "Error: " + ex.Message;
                response.Code = 400;
                _logger.LogError("Método: {MethodName} - Error modificando el rol : {rolName} - Error: {exMessage}", nameof(UpdateRoles), request.RolName, ex.Message.ToString());
                return response;
            }
        }
        public async Task<ActionResult<object>> AddUserRoles(DtoUserRoles request)
        {
            var response = new CreateTicketResponseDto();
            try
            {
                var existingRole = await _context.UserRoles
                    .FirstOrDefaultAsync(r => r.UserId == request.UserID && r.RoleId == request.RoleID);
                if (existingRole != null)
                {
                    response.Message = "El rol ya esta asignado al usuario.";
                    response.Code = 400;
                    return response;
                }
                var userRoles = new UserRole
                {
                    UserId = request.UserID,
                    RoleId = request.RoleID,
                    State = request.State,
                    CreatedAt = DateTime.Now,
                    CreatedUser = request.CreatedUser
                };
                _context.UserRoles.Add(userRoles);
                await _context.SaveChangesAsync();
                response.Message = "Se registró con éxito";
                response.Code = 200;
                _logger.LogInformation("Informativo - Método: {MethodName} - Se agregó un nuevo rol al usuario con id: {userID}", nameof(AddUserRoles), request?.UserID);
                return response;
            }
            catch (Exception ex)
            {
                response.Message = "Error: " + ex.Message;
                response.Code = 400;
                _logger.LogError("Método: {MethodName} - Error agregando el rol al usuario con id : {userID} - Error: {exMessage}", nameof(AddUserRoles), request.UserID, ex.Message.ToString());
                return response;
            }
        }
        public async Task<ActionResult<object>> UpdateUserRoles(DtoUserRoles request)
        {
            var response = new CreateTicketResponseDto();
            try
            {
                var userRol = await _context.UserRoles.FindAsync(request.Id);
                if (userRol != null)
                {
                    userRol.State = request.State;
                    userRol.UpdatedAt = DateTime.Now;
                    userRol.UpdatedUser = request.UpdatedUser;
                    await _context.SaveChangesAsync();
                }
                response.Message = "Se modificó con éxito";
                response.Code = 200;
                _logger.LogInformation("Informativo - Método: {MethodName} - Se agregó modificó el rol al usuario con id: {userID}", nameof(UpdateUserRoles), request?.UserID);
                return response;
            }
            catch (Exception ex)
            {
                response.Message = "Error: " + ex.Message;
                response.Code = 400;
                _logger.LogError("Método: {MethodName} - Error modificando el rol al usuario con id : {userID} - Error: {exMessage}", nameof(UpdateUserRoles), request.UserID, ex.Message.ToString());
                return response;
            }
        }
        public async Task<ActionResult<object>> ValidateUser(DtoValidateUserRequest request)
        {
            var response = new CreateTicketResponseDto();
            string hash = string.Empty;
            request.Password += masterKey;
            using (MD5 md5 = MD5.Create())
            {
                hash = Helpers.Helpers.GetMd5Hash(md5, request.Password);
            }
            string token = Helpers.Helpers.TokenHandler.GenerateToken(request.Email, masterKey, request.PushToken);
            var urlLink = _context.Settings.Where(s => s.State == true).FirstOrDefault()?.UrlLink;
            var user = await (from u in _context.Users
                              where u.Email == request.Email && u.Hash == hash
                              select new
                              {
                                  id = u.Id,
                                  email = u.Email,
                                  recent = u.Recent,
                                  state = u.State,
                                  token,
                                  urlLink,
                                  roles = _context.UserRoles
                                                  .Where(ur => ur.UserId == u.Id & ur.State == true)
                                                  .Select(ur => ur.Role.RolName)
                                                  .ToList()
                              }).FirstOrDefaultAsync();
            if (user != null)
            {
                if (request.PushToken != "web")
                {
                    var UserDevice = await _context.UserDevices.Where(p => p.Email == request.Email).FirstOrDefaultAsync();
                    if (UserDevice != null)
                    {
                        UserDevice.DeviceToken = request.PushToken;
                        await _context.SaveChangesAsync();
                    }
                    else
                    {
                        var file = new UserDevice
                        {
                            Email = request.Email,
                            DeviceToken = request.PushToken,
                        };
                        _context.UserDevices.Add(file);
                        await _context.SaveChangesAsync();
                    }
                }
                return user;
            }
            else
            {
                response.Message = "Credenciales no válidas.";
                response.Code = 400;
                _logger.LogError("Informativo - Método: {MethodName} - Error validando el login del usuario con email: {email}", nameof(ValidateUser), request.Email);
                return response;
            }
        }
        //public async Task<object> ValidateUserAsync(string email, string pass, HttpContext httpContext)
        //{
        //    string hash = string.Empty;
        //    pass += masterKey;

        //    using (MD5 md5 = MD5.Create())
        //    {
        //        hash = Helpers.Helpers.GetMd5Hash(md5, pass);
        //    }

        //    var user = await (from u in _context.Users
        //                      where u.Email == email && u.Hash == hash
        //                      select new
        //                      {
        //                          id = u.Id,
        //                          email = u.Email,
        //                          recent = u.Recent,
        //                          state = u.State,
        //                      }).FirstOrDefaultAsync();
        //    if (user != null)
        //    {
        //        var token = Helpers.Helpers.TokenHandler.GenerateJwtToken(user.email, masterKey, 120);
        //        var cookieOptions = new CookieOptions
        //        {
        //            HttpOnly = true,
        //            Secure = true,
        //            SameSite = SameSiteMode.Strict,
        //            Expires = DateTime.UtcNow.AddHours(2),
        //        };

        //        httpContext.Response.Cookies.Append("AuthToken", token, cookieOptions);

        //        return new
        //        {
        //            message = "Login exitoso",
        //            code = 200
        //        };
        //    }
        //    else
        //    {
        //        return new
        //        {
        //            message = "Usuario no encontrado",
        //            code = 400
        //        };
        //    }
        //}
        public async Task<IEnumerable<dynamic>> GetUserList(int? userId = null)
        {
            try
            {
                var list = from us in _context.Users
                           join b in _context.Branches on us.BranchId equals b.Id
                           join ur in _context.UserRoles on us.Id equals ur.UserId into userRolesGroup
                           from ur in userRolesGroup.DefaultIfEmpty()
                           join r in _context.Roles on ur.RoleId equals r.Id into rolesGroup
                           from r in rolesGroup.DefaultIfEmpty()
                           join cu in _context.Users on ur.CreatedUser equals cu.Id into createdUserGroup
                           from cu in createdUserGroup.DefaultIfEmpty()
                           join uu in _context.Users on ur.UpdatedUser equals uu.Id into updatedUserGroup
                           from uu in updatedUserGroup.DefaultIfEmpty()
                           select new
                           {
                               us.Id,
                               us.BranchId,
                               b.BranchName,
                               us.Email,
                               us.FirstName,
                               us.LastName,
                               us.CellPhone,
                               us.State,
                               us.CreatedAt,
                               us.CreatedUser,
                               us.UpdatedUser,
                               us.UpdatedAt,
                               // Campos de UserRoles
                               UserRoleId = ur.Id,
                               ur.UserId,
                               ur.RoleId,
                               us.UserName,
                               us.Ip,
                               UserRoleState = ur.State,
                               UserRoleCreatedAt = ur.CreatedAt,
                               UserRoleCreatedUser = cu.Email,
                               UserRoleUpdatedUser = uu.Email,
                               UserRoleUpdatedAt = ur.UpdatedAt,
                               StatusRole = ur.State,
                               RoleName = r.RolName
                           };
                if (userId.HasValue)
                {
                    list = list.Where(x => x.Id == userId.Value);
                }
                var groupedList = await list
                    .GroupBy(x => new
                    {
                        x.Id,
                        x.BranchId,
                        x.BranchName,
                        x.Email,
                        x.FirstName,
                        x.LastName,
                        x.CellPhone,
                        x.State,
                        x.CreatedAt,
                        x.CreatedUser,
                        x.UserName,
                        x.Ip,
                    }).Select(g => new
                    {
                        g.Key.Id,
                        g.Key.BranchId,
                        g.Key.BranchName,
                        g.Key.Email,
                        g.Key.FirstName,
                        g.Key.LastName,
                        g.Key.CellPhone,
                        g.Key.State,
                        g.Key.CreatedAt,
                        g.Key.CreatedUser,
                        g.Key.UserName,
                        g.Key.Ip,
                        UserRoles = g.Where(x => x.UserRoleId != null).Select(x => new
                        {
                            x.RoleName,
                            x.UserRoleId,
                            x.UserId,
                            x.RoleId,
                            x.StatusRole,
                            x.UserRoleCreatedAt,
                            x.UserRoleCreatedUser,
                            x.UserRoleUpdatedAt,
                            x.UserRoleUpdatedUser,
                        }).ToList()
                    }).ToListAsync();

                return groupedList;

            }
            catch (Exception ex)
            {
                _logger.LogError("Método: {MethodName} - Error obteniendo la lista de usuarios. - Error: {exMessage}", nameof(GetUserList), ex.Message.ToString());
                throw;
            }
        }
        public async Task<ActionResult<object>> UpdateUser(DtoUser request)
        {
            var response = new CreateTicketResponseDto();
            var email = await _context.Users.FirstOrDefaultAsync(r => r.Email == request.Email & r.Id != request.Id);
            if (email != null)
            {
                response.Message = "El correo ya esta registrado en el sistema.";
                response.Code = 400;
                return response;
            }
            try
            {
                var user = await _context.Users.FindAsync(request.Id);
                if (user != null)
                {
                    user.BranchId = request.BranchID;
                    user.Email = request.Email.Trim().ToLower();
                    user.FirstName = request.FirstName.Trim().ToUpper();
                    user.LastName = request.LastName.Trim().ToUpper();
                    user.CellPhone = request.CellPhone.Trim();
                    user.State = request.State;
                    user.UserName = request.UserName.Trim().ToUpper();
                    user.Ip = request.IP;
                    user.UpdatedAt = DateTime.Now;
                    user.UpdatedUser = request.UpdatedUser.Trim().ToLower();
                    await _context.SaveChangesAsync();
                }
                response.Message = "Se modificó con éxito";
                response.Code = 200;
                _logger.LogInformation("Informativo - Método: {MethodName} - Se modificó al usuario con email: {email}", nameof(UpdateUser), request?.Email);
                return response;
            }
            catch (Exception ex)
            {
                response.Message = "Error: " + ex.Message;
                response.Code = 400;
                _logger.LogError("Método: {MethodName} - Error modificando al usuario con email: {email} - Error: {exMessage}", nameof(UpdateUser), request.Email, ex.Message.ToString());
                return response;
            }
        }
        public async Task<ActionResult<object>> ResetUserPass(DtoResetPass request)
        {
            var response = new CreateTicketResponseDto();
            User? user;
            var urlLink = _context.Settings.Where(s => s.State == true).FirstOrDefault()?.UrlLink;
            if (request.FromUser == true)
            {
                //si viene del usuario es porque ya entro a la pagina para resetear la clave donde ya tiene el token y a partir de este token se trae el email
                string? email = Helpers.Helpers.TokenHandler.GetUserIdFromToken(request.Token, masterKey);
                user = await _context.Users.Where(u => u.Email == email).FirstOrDefaultAsync();
            }
            else
            {
                user = await _context.Users.Where(u => u.Email == request.Email).FirstOrDefaultAsync();
            }

            if (user != null)
            {
                try
                {
                    //Se válida de donde viene la petición...
                    //Si un administrador resetea la clave FromUser = false y la contraseña se genera automaticamente.
                    //Si el cambio lo realiza el propio usuario FromUser = true y la contraseña se genera tal cual el usuario la ingreso.
                    if (request.FromUser == true)
                    {
                        string hash = "";
                        string originalpass = "";
                        originalpass = request.Pass;

                        var newpass = originalpass + masterKey;

                        using (MD5 md5 = MD5.Create())
                        {
                            hash = Helpers.Helpers.GetMd5Hash(md5, newpass);
                        }

                        user.Hash = hash;
                        user.Recent = false;
                        user.UpdatedUser = request.UpdatedUser.Trim().ToLower();
                        user.UpdatedAt = DateTime.Now;
                        await _context.SaveChangesAsync();
                    }
                    //Send email if origin come from administrator reset 
                    if (request.FromUser == false)
                    {
                        //le genero un token al usuario para enviarla en el enlace que le llega al correo
                        var token = Helpers.Helpers.TokenHandler.GenerateToken(request.Email, masterKey, "web");
                        string cuerpoTxt = $@"
<html>
<body>
    <!-- Tabla para el degradado -->
    <table cellpadding='0' cellspacing='0' style='font-family: Segoe UI, Arial, sans-serif; font-size: 13px; color: #2C3E50; padding: 5px;' >
        <tr>
            <td>
               Hola {user.FirstName} {user.LastName}, para restablecer tu contraseña haz clic en el siguiente enlace: 
            </td>
        </tr>
        <tr>
           <td>
            {urlLink}/ChangePass/?token={token}
            </td>
        </tr>
    </table>
<br>
<br>
<hr>
<br>
<br>
{firmaHtml}
<br>
<br>
{mensajeConfidencialidad}
</body>
</html>
";
                        var dtoEmail = new DtoEmail
                        {
                            To = request.Email.Trim(),
                            Subject = "Restablecer Clave",
                            Body = cuerpoTxt
                        };
                        await _emailService.SendEmail(dtoEmail);
                    }
                    if (request.FromUser == true)
                    {
                        response.Message = "Se restableció la clave con éxito.";
                        response.Code = 200;
                        _logger.LogInformation("Informativo - Método: {MethodName} - Se restableció la clave con éxito para el usuario con email: {email}", nameof(ResetUserPass), request.Email);
                    }
                    else
                    {
                        response.Message = "Se envió un link a tu correo para restablecer la clave.";
                        response.Code = 200;
                        _logger.LogInformation("Informativo - Método: {MethodName} - Se solicitó un cambio de clave para el usuario con email: {email}", nameof(ResetUserPass), request.Email);
                    }
                    return response;
                }
                catch (Exception ex)
                {
                    response.Message = "Error: " + ex.Message;
                    response.Code = 400;
                    _logger.LogError("Método: {MethodName} - Error recuperando la contraseña para el usuario con email: {email} - Error: {exMessage}", nameof(ResetUserPass), request.Email, ex.Message.ToString());
                    return response;
                }
            }
            else
            {
                response.Message = "Usuario no encontrado.";
                response.Code = 400;
                _logger.LogInformation("Informativo - Método: {MethodName} - Inicio de sesión fallido con el email: {email}", nameof(ResetUserPass), request.Email);
                return response;
            }
        }
        public async Task<ActionResult<object>> ValidateToken(string token)
        {

            return await Task.Run(() =>
            {
                object jsonReturn;
                try
                {
                    if (string.IsNullOrWhiteSpace(token) || !token.Contains("."))
                    {
                        jsonReturn = new
                        {
                            message = "Error: El token no tiene el formato correcto",
                            code = 400
                        };
                        return jsonReturn;
                    }
                    var tokenHandler = new JwtSecurityTokenHandler();
                    var key = Encoding.ASCII.GetBytes(masterKey);

                    tokenHandler.ValidateToken(token, new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(key),
                        ValidateIssuer = false,
                        ValidateAudience = false,
                        ValidateLifetime = true // Deshabilito la validación de la expiración del token
                    }, out SecurityToken validatedToken);

                    var jwtToken = (JwtSecurityToken)validatedToken;
                    var emailClaim = jwtToken.Claims.FirstOrDefault(claim => claim.Type == "email")?.Value;


                    jsonReturn = new
                    {
                        isValid = true,
                        email = emailClaim,
                        code = 200
                    };
                    return jsonReturn;
                }
                catch (SecurityTokenExpiredException)
                {
                    jsonReturn = new
                    {
                        message = "El token ha expirado",
                        code = 400
                    };
                    return jsonReturn;
                }
            });
        }
        public async Task<ActionResult<object>> GetFromToken(string token)
        {
            try
            {
                object jsonResult = string.Empty;

                var result = await ValidateToken(token);
                dynamic data = result.Value;
                if (data?.code == 200)
                {
                    string email = data.email;
                    var user = await (from u in _context.Users
                                      where u.Email == email
                                      select new
                                      {
                                          id = u.Id,
                                          branchId = u.BranchId,
                                          BranchName = u.Branch != null ? u.Branch.BranchName : null,
                                          email = u.Email,
                                          firstName = u.FirstName,
                                          lastName = u.LastName,
                                          recent = u.Recent,
                                          state = u.State,
                                          token,
                                          roles = _context.UserRoles
                                                  .Where(ur => ur.UserId == u.Id)
                                                  .Select(ur => ur.Role.RolName)
                                                  .ToList()
                                      }).FirstOrDefaultAsync();

                    if (user != null)
                    {
                        return user;
                    }
                    else
                    {
                        jsonResult = new
                        {
                            message = "Usuario no encontrado",
                            code = 400
                        };
                        return jsonResult;
                    }

                }
                else
                {
                    jsonResult = new
                    {
                        message = "Error validando el token",
                        code = 400
                    };
                    return jsonResult;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }
        public async Task<IEnumerable<dynamic>> GetRoles()
        {
            var list = await _context.Roles
                .OrderBy(c => c.RolName).ToListAsync();
            return list;
        }
        public async Task<ActionResult<object>> GenerateOTP(string email)
        {
            var response = new CreateTicketResponseDto();
            try
            {
                var user = _context.Users.Where(u => u.Email == email).FirstOrDefault();
                if (user != null)
                {
                    var phone = user.CellPhone;
                    int secureOTP = GenerateSecureRandomNumber();
                    string hash = "";
                    var newOTP = secureOTP + masterKey;

                    using (MD5 md5 = MD5.Create())
                    {
                        hash = Helpers.Helpers.GetMd5Hash(md5, newOTP);
                    }
                    var OTPFile = await _context.SecureOtps.Where(p => p.Email == email).FirstOrDefaultAsync();
                    if (OTPFile != null)
                    {
                        OTPFile.Code = hash;
                        OTPFile.DueDate = DateTime.Now.AddMinutes(30);
                        await _context.SaveChangesAsync();
                    }
                    else
                    {
                        var file = new SecureOtp
                        {
                            Email = email,
                            Code = hash,
                            DueDate = DateTime.Now.AddMinutes(30)
                        };
                        _context.SecureOtps.Add(file);
                        await _context.SaveChangesAsync();
                    }
                    if (!string.IsNullOrEmpty(phone))
                    {
                        //creo el mensaje para el movil
                        var sb = new StringBuilder();
                        sb.AppendLine($"Sitema de soporte Pilarh OPDF");
                        sb.AppendLine($"Código de verificación: {secureOTP}");
                        sb.AppendLine($"Este código tiene una duración de 30 minutos.");
                        string smsMessage = sb.ToString();

                        string codigoPais = "504";
                        string cellPhone = codigoPais + phone;
                        _taskQueue.EnqueueTask(async token =>
                        {
                            await SendSms(cellPhone, smsMessage);
                        });
                    }
                    //Send Email
                    string cuerpoTxt = $@"
<html>
<body>
    <!-- Tabla para el degradado -->
        <table cellpadding='0' cellspacing='0' style='font-family: Segoe UI, Arial, sans-serif; font-size: 13px; color: #2C3E50; padding: 5px;'> 
        <tr>
            <td>
               Sistema de soporte Pilarh OPDF
            </td>
        </tr>
        <tr>
           <td>
            Código de verificación: {secureOTP}
            </td>
        </tr>
    </table>
 <tr><td><hr style='border: none; border-top: 1px solid #2C3E50; margin: 10px 0;'></td></tr>
{firmaHtml}
<br><br>
{mensajeConfidencialidad}
</body>
</html>
";
                    var dtoEmail = new DtoEmail
                    {
                        To = email.Trim(),
                        Subject = "Código de verificación",
                        Body = cuerpoTxt
                    };
                    _taskQueue.EnqueueTask(async token =>
                    {
                        await _emailService.SendEmail(dtoEmail);
                    });


                    response.Message = "Se genera el OTP";
                    response.Code = 200;
                    return response;
                }
                else
                {
                    response.Message = "Usuario no encontrado";
                    response.Code = 400;
                    return response;
                }
            }
            catch (Exception ex)
            {
                response.Message = "Error: " + ex.Message;
                response.Code = 400;
                return response;
            }
        }
        public async Task<ActionResult<object>> ValidateOTP(string email, string secureOTP)
        {
            var response = new CreateTicketResponseDto();
            try
            {
                if (!string.IsNullOrEmpty(email))
                {
                    var OTPFile = await _context.SecureOtps.Where(o => o.Email == email).FirstOrDefaultAsync();
                    if (OTPFile != null)
                    {
                        string hashedOTP = string.Empty;
                        secureOTP += masterKey;
                        using (MD5 md5 = MD5.Create())
                        {
                            hashedOTP = Helpers.Helpers.GetMd5Hash(md5, secureOTP);
                        }

                        if (OTPFile.Code == hashedOTP)
                        {
                            var dueDate = OTPFile.DueDate;
                            if (DateTime.Now <= dueDate)
                            {
                                string token = Helpers.Helpers.TokenHandler.GenerateToken(email, masterKey, "movil");

                                response.Code = 200;
                                response.Message = "OK";
                                response.IsValid = true;
                                response.Token = token;
                                return response;
                            }
                            else
                            {
                                response.Code = 400;
                                response.Message = "El código expiró.";
                                response.IsValid = false;
                                return response;
                            }
                        }
                        else
                        {
                            response.Code = 400;
                            response.Message = "El código no es válido";
                            response.IsValid = false;
                            return response;
                        }
                    }
                    else
                    {
                        response.Code = 400;
                        response.Message = "El código no es válido";
                        response.IsValid = false;
                        return response;
                    }
                }
                else
                {
                    response.Code = 400;
                    response.Message = "Ingresa un email";
                    response.IsValid = false;
                    return response;
                }
            }
            catch (Exception ex)
            {
                response.Code = 400;
                response.Message = ex.Message;
                response.IsValid = false;
                return response;
            }
        }
        private async Task SendSms(string cellPhone, string smsMessage)
        {
            try
            {
                var dtoSms = new DtoSms
                {
                    Misdn = cellPhone,
                    Message = smsMessage,
                };
                await _smsService.SendMessage(dtoSms);
            }
            catch (Exception ex)
            {
                _logger.LogError("Método: {MethodName} - Error enviando mensaje de texto al número: {numero} - Error: {exMessage}", nameof(SendSms), cellPhone, ex.Message.ToString());
                throw;
            }

        }
        int GenerateSecureRandomNumber()
        {
            using (var rng = RandomNumberGenerator.Create())
            {
                byte[] buffer = new byte[2]; // 2 bytes son suficientes para representar números hasta 65535
                rng.GetBytes(buffer);
                int value = BitConverter.ToUInt16(buffer, 0);

                // Asegurarse de que el número esté entre 1000 y 9999
                return 1000 + (value % 9000);
            }
        }
    }
}
