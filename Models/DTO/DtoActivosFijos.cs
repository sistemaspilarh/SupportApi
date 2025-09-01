namespace SupportApi.Models.DTO
{
    public class ResponseDto
    {
        public string Message { get; set; } = string.Empty;
        public int Code { get; set; } = 0;
        public bool IsValid { get; set; } = false;
        public string Email { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
    }
    public class DtoOficina
    {
        public int SecuencialOficina { get; set; } = 0;
        public string Oficina { get; set; } = string.Empty;
    }
    public class DtoActivoControl
    {
        public int Id { get; set; } = 0;
        public DateTime Fecha { get; set; } = DateTime.MinValue;
        public string Descripcion { set; get; } = string.Empty;
        public int Estado { get; set; } = 0;
        public int SecuencialOficina { get; set; } = 0;
        public DateTime FechaCliente { get; set; } = DateTime.MinValue;
        public string CodigoUsuario { get; set; } = string.Empty;
        public bool Activo { get; set; } = false;
    }
    public class DtoActivoControlDetalle
    {
        public int Id { get; set; } = 0;
        public int IdControl { get; set; } = 0;
        public int SecuencialActivo { get; set; } = 0;
        public string Descripcion { get; set; } = string.Empty;
        public string CodigoUsuario { set; get; } = string.Empty;
        public bool Activo { get; set; } = false;
        public DateTime FechaCliente { set; get; } = DateTime.MinValue;
    }
}
