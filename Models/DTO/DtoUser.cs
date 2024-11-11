namespace SupportApi.Models.DTO
{
    public class DtoUser
    {
        public int Id { get; set; } = 0;
        public int BranchID { get; set; } = 0;
        public string Email { get; set; } = string.Empty;
        public string Pass { get; set; } = string.Empty;
        public string Hash { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string CellPhone { get; set; } = string.Empty;
        public bool State { get; set; } = true;
        public string UserName {  get; set; } = string.Empty;
        public string IP { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.MinValue;
        public string CreatedUser { get; set; } = string.Empty;
        public DateTime UpdatedAt { get; set; } = DateTime.MinValue;
        public string UpdatedUser { get; set; } = string.Empty;
    }
    public class DtoResetPass
    {
        public int Id { get; set; } = 0;
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public bool FromUser { get; set; } = false;
        public string Token { get; set; } = string.Empty;
        public string Pass { set; get; } = string.Empty;
        public string UpdatedUser { get; set; } = string.Empty;
        public DateTime UpdatedAt { get; set; } = DateTime.MinValue;
    }
}
