namespace SupportApi.Models.DTO
{
    public class DtoUserRoles
    {
        public int Id { get; set; } = 0;
        public int UserID { get; set; } = 0;
        public int RoleID { get; set; } = 0;
        public bool State { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.MinValue;
        public int CreatedUser { get; set; } = 0;
        public DateTime UpdatedAt { get; set; } = DateTime.MinValue;
        public int UpdatedUser { get; set; } = 0;
    }
}
