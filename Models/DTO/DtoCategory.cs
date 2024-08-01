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
        public DateTime CreatedAt { get; set; } = DateTime.MinValue;
        public int? CreatedUser { get; set; } = null;
        public DateTime UpdatedAt { get; set; } = DateTime.MinValue;
        public int? UpdatedUser { get; set; } = null;
    }
}
