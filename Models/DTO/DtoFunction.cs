namespace SupportApi.Models.DTO
{
    public class DtoFunction
    {
        public int? Id { get; set; } = null;
        public int? ParentId { get; set; } = null;
        public string FunctionName { get; set; } = string.Empty;
        public string Coments { get; set; } = string.Empty;
        public bool State { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.MinValue;
        public string CreatedUser { get; set; } = string.Empty;
        public DateTime UpdatedAt { get; set; } = DateTime.MinValue;
        public string UpdatedUser { get; set; } = string.Empty;
    }
}
