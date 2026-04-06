namespace StudentManagement.API.Services.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(string userName);
    }
}
