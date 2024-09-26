using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using SupportApi.Models;
using SupportApi.Models.DTO;
using SupportApi.Services.EmailService;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using System.Text;
namespace SupportApi.Services.ServicesProcess.Users
{
    public class ServiceUsers : IServiceUsers
    {
        private readonly string masterKey;
        private readonly SupportPilarhContext _context;
        private readonly IEmailService _emailService;

        public ServiceUsers(SupportPilarhContext context, IEmailService emailService, IConfiguration config)
        {
            _context = context;
            _emailService = emailService;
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
        public async Task<ActionResult<object>> CreateUser(DtoUser request)
        {
            object jsonReturn = "";
            var email = await _context.Users.FirstOrDefaultAsync(r => r.Email == request.Email);
            if (email != null)
            {
                jsonReturn = new
                {
                    message = "El correo ya esta registrado en el sistema.",
                    code = 400
                };
                return jsonReturn;
            }
            string hash = "";
            var pass = Helpers.Helpers.GenerateRandomString();
            var originalPass = pass;
            pass += masterKey;
            try
            {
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
                    CreatedAt = DateTime.Now,
                    CreatedUser = request.CreatedUser.Trim().ToLower(),
                };
                _context.Users.Add(user);
                _context.SaveChanges();
                //Send Email
                string firmaHtml = $@"
<table style='font-family: Segoe UI, Arial, sans-serif; font-size: 14px; color: #000000; border-radius: 20px; background-color: #f0f0f0; padding: 5px;'>
    <tr>
        <td style='padding: 5px;'>
            <p style='font-weight: bold; margin: 0;'>INFORMÁTICA</p>
            <p style='margin: 0;'>PILARH OPDF</p> 
            <p style='margin: 0;'>Correo Electrónico: <a href='mailto:sistemas@pilarh-opdf.org' style='color: #1a0dab;'>sistemas@pilarh-opdf.org</a></p> 
            <p style='margin: 0;'>Teléfono: +504-9971-4071</p>
        </td>
    </tr>
</table>";
                string mensajeConfidencialidad = @"
<p style='font-family: Segoe UI, Arial, sans-serif; font-size: 12px; color: #555555;'>
    Este mensaje y sus archivos adjuntos pueden contener información confidencial de PILARH OPDF. 
    Si usted no es el destinatario previsto, por favor notifíquenos de inmediato y elimine este mensaje. 
    Cualquier uso no autorizado de su contenido está prohibido.
</p>
<p style='font-family: Segoe UI, Arial, sans-serif; font-size: 12px; color: #555555;'>
    Nota: El enlace para restablecer su contraseña es válido por 2 horas.
</p>";
                string cuerpoTxt = $@"
<html>
<body>
    <!-- Tabla para el degradado -->
    <table cellpadding='0' cellspacing='0'>
        <tr>
            <td>
               Hola {user.FirstName} {user.LastName}, Se ha registrado el correo {request.Email} , el cual servirá como usuario para el sistema de Soporte Técnico de Pilarh OPDF. 
            </td>
        </tr>
        <tr>
           <td>
            Su contraseña temporal es la siguiente: {originalPass}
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
        public async Task<ActionResult<object>> AddRoles(DtoRoles request)
        {
            object jsonReturn;
            var rolName = await _context.Roles.FirstOrDefaultAsync(r => r.RolName == request.RolName);
            if (rolName != null)
            {
                jsonReturn = new
                {
                    message = "El rol ya esta registrada en el sistema.",
                    code = 400
                };
                return jsonReturn;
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
        public async Task<ActionResult<object>> UpdateRoles(DtoRoles request)
        {
            object jsonReturn;
            try
            {
                var rolName = await _context.Roles.FirstOrDefaultAsync(r => r.RolName == request.RolName & r.Id != request.Id);
                if (rolName != null)
                {
                    jsonReturn = new
                    {
                        message = "El rol ya esta registrado en el sistema.",
                        code = 400
                    };
                    return jsonReturn;
                }
                var rol = await _context.Roles.FindAsync(request.Id);
                if (rol != null)
                {
                    rol.RolName = request.RolName.Trim().ToUpper();
                    rol.State = request.State;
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
        public async Task<ActionResult<object>> AddUserRoles(DtoUserRoles request)
        {
            object jsonReturn;
            try
            {
                var existingRole = await _context.UserRoles
                    .FirstOrDefaultAsync(r => r.UserId == request.UserID && r.RoleId == request.RoleID);
                if (existingRole != null)
                {
                    jsonReturn = new
                    {
                        message = "El rol ya esta asignado al usuario.",
                        code = 400
                    };
                    return jsonReturn;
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
                jsonReturn = new { message = "Se registró con éxito", code = 200 };
                return jsonReturn;
            }
            catch (Exception ex)
            {
                jsonReturn = new
                {
                    message = "Error: " + ex.InnerException,
                    code = 400
                };
                return jsonReturn;
            }
        }
        public async Task<ActionResult<object>> UpdateUserRoles(DtoUserRoles request)
        {
            object jsonReturn;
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
        public async Task<ActionResult<object>> ValidateUser(string email, string pass)
        {
            object jsonResult = string.Empty;
            string hash = string.Empty;
            pass += masterKey;
            using (MD5 md5 = MD5.Create())
            {
                hash = Helpers.Helpers.GetMd5Hash(md5, pass);
            }
            string token = Helpers.Helpers.TokenHandler.GenerateToken(email, masterKey);
            var user = await (from u in _context.Users
                              where u.Email == email && u.Hash == hash
                              select new
                              {
                                  id = u.Id,
                                  email =  u.Email,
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
        public async Task<object> ValidateUserAsync(string email, string pass, HttpContext httpContext)
        {
            string hash = string.Empty;
            pass += masterKey;

            using (MD5 md5 = MD5.Create())
            {
                hash = Helpers.Helpers.GetMd5Hash(md5, pass);
            }

            var user = await (from u in _context.Users
                              where u.Email == email && u.Hash == hash
                              select new
                              {
                                  id = u.Id,
                                  email = u.Email,
                                  recent = u.Recent,
                                  state = u.State,
                              }).FirstOrDefaultAsync();
            if (user != null)
            {
                var token = Helpers.Helpers.TokenHandler.GenerateJwtToken(user.email, masterKey, 120);
                var cookieOptions = new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTime.UtcNow.AddHours(2),
                };

                httpContext.Response.Cookies.Append("AuthToken", token, cookieOptions);

                return new
                {
                    message = "Login exitoso",
                    code = 200
                };
            }
            else
            {
                return new
                {
                    message = "Usuario no encontrado",
                    code = 400
                };
            }
        }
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
                Console.WriteLine(ex.Message);
                throw;
            }
        }
        public async Task<ActionResult<object>> UpdateUser(DtoUser request)
        {
            object jsonReturn;
            var email = await _context.Users.FirstOrDefaultAsync(r => r.Email == request.Email & r.Id != request.Id);
            if (email != null)
            {
                jsonReturn = new
                {
                    message = "El correo ya esta registrado en el sistema.",
                    code = 400
                };
                return jsonReturn;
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
                    user.UpdatedAt = DateTime.Now;
                    user.UpdatedUser = request.UpdatedUser.Trim().ToLower();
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
        public async Task<ActionResult<object>> ResetUserPass(DtoResetPass request)
        {
            object jsonReturn;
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
                        var token = Helpers.Helpers.TokenHandler.GenerateToken(request.Email, masterKey);
                        string firmaHtml = $@"
<table style='font-family: Segoe UI, Arial, sans-serif; font-size: 14px; color: #000000; border-radius: 20px; background-color: #f0f0f0; padding: 5px;'>
    <tr>
        <td style='padding: 5px;'>
            <p style='font-weight: bold; margin: 0;'>INFORMÁTICA</p>
            <p style='margin: 0;'>PILARH OPDF</p> 
            <p style='margin: 0;'>Correo Electrónico: <a href='mailto:sistemas@pilarh-opdf.org' style='color: #1a0dab;'>sistemas@pilarh-opdf.org</a></p> 
            <p style='margin: 0;'>Teléfono: +504-9971-4071</p>
        </td>
    </tr>
</table>";
                        string mensajeConfidencialidad = @"
<p style='font-family: Segoe UI, Arial, sans-serif; font-size: 12px; color: #555555;'>
    Este mensaje y sus archivos adjuntos pueden contener información confidencial de PILARH OPDF. 
    Si usted no es el destinatario previsto, por favor notifíquenos de inmediato y elimine este mensaje. 
    Cualquier uso no autorizado de su contenido está prohibido.
</p>
<p style='font-family: Segoe UI, Arial, sans-serif; font-size: 12px; color: #555555;'>
    Nota: El enlace para restablecer su contraseña es válido por 2 horas.
</p>";
                        string cuerpoTxt = $@"
<html>
<body>
    <!-- Tabla para el degradado -->
    <table cellpadding='0' cellspacing='0'>
        <tr>
            <td>
               Hola {user.FirstName} {user.LastName}, para restablecer tu contraseña haz clic en el siguiente enlace: 
            </td>
        </tr>
        <tr>
           <td>
            {urlLink}/?token={token}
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
                        jsonReturn = new { message = "Se restableció la clave con éxito", code = 200 };
                    }
                    else
                    {
                        jsonReturn = new { message = "Se envió un link a tu correo para restablecer la clave", code = 200 };
                    }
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
            else
            {
                jsonReturn = new
                {
                    message = "Usuario no encontrado.",
                    code = 400
                };
                return jsonReturn;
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
                dynamic data = result.Value ;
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
    }
}
