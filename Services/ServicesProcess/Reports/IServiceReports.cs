namespace SupportApi.Services.ServicesProcess.Reports
{
    public interface IServiceReports
    {
        Task<IEnumerable<dynamic>> GetTicketsByState();
        Task<IEnumerable<dynamic>> GetTicketTimeResolution();
        Task<IEnumerable<dynamic>> GetTRDetails(string param = "");
        Task<IEnumerable<dynamic>> GetTicketCatByUser(int userId = 0);
    }
}
