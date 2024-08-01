namespace SupportApi.Models.DTO
{
    public class DtoFunctionCategory
    {
        public int Id { get; set; } = 0;
        public int FunctionId { get; set; } = 0;
        public int CategoryId { get; set; } = 0;
        public bool State {  get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.MinValue;
        public int CreatedUser {  get; set; } = 0;
        public DateTime UpdatedAt { get; set; } = DateTime.MinValue;
        public int UpdateUser { get; set; } = 0;

    }
}
