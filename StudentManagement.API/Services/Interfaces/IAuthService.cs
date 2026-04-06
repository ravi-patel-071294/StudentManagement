namespace StudentManagement.API.Services.Interfaces
{
    public interface IAuthService
    {
        Task RegisterAsync(string username, string password);
        Task<string> LoginAsync(string username, string password);
    }
}
