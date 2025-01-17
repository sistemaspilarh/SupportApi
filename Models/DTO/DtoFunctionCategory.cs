namespace SupportApi.Models.DTO
{
    public class DtoFunctionCategory
    {
        public int Id { get; set; } = 0;
        public int FunctionId { get; set; } = 0;
        public int CategoryId { get; set; } = 0;
        public bool State {  get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.MinValue;
        public string CreatedUser {  get; set; } = string.Empty;
        public DateTime UpdatedAt { get; set; } = DateTime.MinValue;
        public string UpdateUser { get; set; } = string.Empty;
        public List<SubCategories> SubCategories { get; set; } = new List<SubCategories>();
    }
}
