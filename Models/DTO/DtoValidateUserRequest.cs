namespace SupportApi.Models.DTO
{
    public class DtoValidateUserRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string PushToken { get; set; } = string.Empty;
    }
}
