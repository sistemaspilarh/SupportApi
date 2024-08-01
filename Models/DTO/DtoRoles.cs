using System.Diagnostics;

namespace SupportApi.Models.DTO
{
    public class DtoRoles
    {
        public int Id { get; set; } = 0;
        public string RolName { get; set; } = string.Empty;
        public bool State { get; set; } = true;
    }
}
