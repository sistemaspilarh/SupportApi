using Microsoft.AspNetCore.Mvc.Rendering;

namespace SupportApi.Models.DTO
{
    public class DtoCategory
    {
        public int? Id { get; set; } = null;
        public int? ParentId { get; set; } = 0;
        public string CategoryName { get; set; } = string.Empty;
        public string Coments { get; set; } = string.Empty;
        public bool IsDelegate { get; set; } = true;
        public bool State { get; set; } = true;
        public int? PriorityId { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.MinValue;
        public string CreatedUser { get; set; } = string.Empty;
        public DateTime UpdatedAt { get; set; } = DateTime.MinValue;
        public string UpdatedUser { get; set; } = string.Empty;
    }
}
