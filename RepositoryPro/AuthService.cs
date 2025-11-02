using FinalProjectAPI.DTOs.AuthDTOs;
using FinalProjectAPI.Models;
using FinalProjectAPI.RepositoryPro.IRepositoryPro;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace FinalProjectAPI.RepositoryPro
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IConfiguration _configuration;
        private readonly ClinicDbContext _context;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IConfiguration configuration,
            ClinicDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _configuration = configuration;
            _context = context;
        }

        public async Task<AuthResponseDTO?> RegisterAsync(RegisterDTO dto)
        {
            if (await UserExistsAsync(dto.Email) || await UserExistsAsync(dto.Username))
                return null;

            var user = new ApplicationUser
            {
                UserName = dto.Username,
                Email = dto.Email,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                PhoneNumber = dto.PhoneNumber,
                Address = dto.Address,
                DateOfBirth = dto.DateOfBirth,
                Gender = dto.Gender,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
                return null;

            await _userManager.AddToRoleAsync(user, dto.Role);

            if (dto.Role == "Patient")
            {
                var patient = new Patient
                {
                    ApplicationUserId = user.Id,
                    FirstName = dto.FirstName,
                    LastName = dto.LastName,
                    Email = dto.Email,
                    Phone = dto.PhoneNumber ?? string.Empty,
                    DateOfBirth = dto.DateOfBirth ?? DateTime.Now.AddYears(-30),
                    Gender = dto.Gender ?? "Male",
                    Address = dto.Address ?? string.Empty
                };
                _context.Patients.Add(patient);
                await _context.SaveChangesAsync();
            }
            else if (dto.Role == "Doctor")
            {
                var doctor = new Doctor
                {
                    ApplicationUserId = user.Id,
                    FirstName = dto.FirstName,
                    LastName = dto.LastName,
                    Email = dto.Email,
                    Phone = dto.PhoneNumber ?? string.Empty,
                    Specialization = "General", 
                    LicenseNumber = $"LIC{DateTime.Now.Ticks}",
                    ConsultationFee = 100.00m,
                    WorkingHours = "9 AM - 5 PM"
                };
                _context.Doctors.Add(doctor);
                await _context.SaveChangesAsync();
            }

            var token = await GenerateJwtToken(user);

            return new AuthResponseDTO
            {
                Token = token,
                UserId = user.Id,
                Username = user.UserName!,
                Email = user.Email!,
                FullName = user.FullName,
                Role = dto.Role,
                ExpiresAt = DateTime.UtcNow.AddDays(7)
            };
        }

        public async Task<AuthResponseDTO?> LoginAsync(LoginDTO dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.EmailOrUsername)
                ?? await _userManager.FindByNameAsync(dto.EmailOrUsername);

            if (user == null)
                return null;

            var result = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, false);

            if (!result.Succeeded)
                return null;

            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault() ?? "Patient";

            var token = await GenerateJwtToken(user);

            return new AuthResponseDTO
            {
                Token = token,
                UserId = user.Id,
                Username = user.UserName!,
                Email = user.Email!,
                FullName = user.FullName,
                Role = role,
                ExpiresAt = DateTime.UtcNow.AddDays(7)
            };
        }

        public async Task<UserProfileDTO?> GetUserProfileAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return null;

            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault() ?? "Patient";

            return new UserProfileDTO
            {
                Id = user.Id,
                Username = user.UserName!,
                Email = user.Email!,
                FirstName = user.FirstName,
                LastName = user.LastName,
                FullName = user.FullName,
                PhoneNumber = user.PhoneNumber,
                Address = user.Address,
                DateOfBirth = user.DateOfBirth,
                Gender = user.Gender,
                Role = role,
                CreatedAt = user.CreatedAt
            };
        }

        public async Task<bool> ChangePasswordAsync(string userId, ChangePasswordDTO dto)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return false;

            var result = await _userManager.ChangePasswordAsync(
                user,
                dto.CurrentPassword,
                dto.NewPassword);

            return result.Succeeded;
        }

        public async Task<bool> UserExistsAsync(string emailOrUsername)
        {
            return await _userManager.FindByEmailAsync(emailOrUsername) != null
                || await _userManager.FindByNameAsync(emailOrUsername) != null;
        }

        private async Task<string> GenerateJwtToken(ApplicationUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.UserName!),
                new Claim(ClaimTypes.Email, user.Email!),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["JWT:Secret"] ?? "MySecretKeyForClinicAPI2024!@#$%"));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["JWT:ValidIssuer"],
                audience: _configuration["JWT:ValidAudience"],
                claims: claims,
                expires: DateTime.UtcNow.AddDays(7),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
