namespace SupportApi.Models.DTO
{
    public class DtoCategoryRole
    {
        public int Id { get; set; } = 0;
        public int RoleId { get; set; } = 0;
        public int CategoryId { get; set; } = 0;
        public List<SubCategories> SubCategories { get; set; } = new List<SubCategories>();
    }

    public class SubCategories
    {
        public int Id { get; set; } = 0;
        public string CategoryName { get; set; } = string.Empty;
    }
    public class CategoryRoleList
    {
        public int Id { get; set; } = 0;
        public int RoleId { get; set; } = 0;
        public string RoleName { get; set; } = string.Empty;
        public int CategoryId { get; set; } = 0;
        public string CategoryName { get; set; } = string.Empty;
        public int SubCategoryId { get; set; } = 0;
        public string SubCategoryName { get; set; } = string.Empty;
    }
}
