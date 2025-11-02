using FinalProjectAPI.DTOs.AuthDTOs;

namespace FinalProjectAPI.RepositoryPro.IRepositoryPro
{
    public interface IAuthService
    {
        Task<AuthResponseDTO?> RegisterAsync(RegisterDTO dto);
        Task<AuthResponseDTO?> LoginAsync(LoginDTO dto);
        Task<UserProfileDTO?> GetUserProfileAsync(string userId);
        Task<bool> ChangePasswordAsync(string userId, ChangePasswordDTO dto);
        Task<bool> UserExistsAsync(string emailOrUsername);
    }
}
