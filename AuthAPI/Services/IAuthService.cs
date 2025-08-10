using AuthAPI.Models;

namespace AuthAPI.Services
{
    public interface IAuthService
    {
      public Task<AuthModel> RegisterAsync(RegisterModel model);
      public Task<AuthModel> GetTokenAsync(TokenRequestModel model);
      public Task<string> AddRoleAsync(AddRoleModel model);
     public Task<AuthModel> RefreshTokenAsync(string token);
     public Task<bool> RevokeTokenAsync(string token);

    }
}
