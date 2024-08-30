namespace SupportApi.Models.DTO
{
    public class DtoUserFunction
    {
        public int Id { get; set; } = 0;
        public int UserID { get; set; } = 0;
        public int FunctionID { get; set; } = 0;
        public bool State { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.MinValue;
        public string CreatedUser { get; set; } = string.Empty;
        public DateTime UpdatedAt { get; set; } = DateTime.MinValue;
        public string UpdatedUser { get; set; } = string.Empty;
    }
}
