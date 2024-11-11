namespace SupportApi.Models.DTO
{
    public class DtoBranch
    {
        public int? Id { get; set; } = null;
        public string BranchName { get; set; } = string.Empty;
        public string ContactName {  get; set; } = string.Empty;
        public string ContactPhone { get; set; } = string.Empty;
        public string ContactCellPhone {  get; set; } = string.Empty;
        public bool State { get; set; } = true;
        public string Acronyms {  get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.MinValue;
        public int? CreatedUser { get; set; } = null;
        public DateTime UpdatedAt { get; set; } = DateTime.MinValue;
        public int? UpdatedUser { get; set; } =  null;
    }
}
