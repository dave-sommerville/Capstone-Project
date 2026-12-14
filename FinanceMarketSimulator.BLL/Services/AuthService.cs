using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FinanceMarketSimulator.BLL.DTOs;
using FinanceMarketSimulator.BLL.Interfaces;
using FinanceMarketSimulator.BLL.Settings;
using FinanceMarketSimulator.DAL.Data;
using FinanceMarketSimulator.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace FinanceMarketSimulator.BLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly WalletService _walletService;
        private readonly ApplicationDbContext _context;
        private readonly JwtSettings _jwtSettings;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            WalletService walletService,
            ApplicationDbContext context,
            IOptions<JwtSettings> jwtSettings)
        {
            _userManager = userManager;
            _walletService = walletService;
            _context = context;
            _jwtSettings = jwtSettings.Value;
        }

        public async Task<IdentityResult> RegisterAsync(
            RegisterDto request)
        {
            await using IDbContextTransaction transaction =
                await _context.Database.BeginTransactionAsync();

            ApplicationUser user = new ApplicationUser
            {
                UserName = request.Email.Trim(),
                Email = request.Email.Trim()
            };

            IdentityResult result =
                await _userManager.CreateAsync(
                    user, request.Password);

            if (!result.Succeeded)
            {
                await transaction.RollbackAsync();
                return result;
            }

            await _walletService.CreateWalletAsync(user.Id);

            await transaction.CommitAsync();

            return result;
        }

        public async Task<AuthResponseDto?> LoginAsync(
            LoginDto request)
        {
            ApplicationUser? user =
                await _userManager.FindByEmailAsync(
                    request.Email.Trim());

            if (user == null)
            {
                return null;
            }

            if (await _userManager.IsLockedOutAsync(user))
            {
                return null;
            }

            bool passwordValid =
                await _userManager.CheckPasswordAsync(
                    user, request.Password);

            if (!passwordValid)
            {
                await _userManager.AccessFailedAsync(user);
                return null;
            }

            IdentityResult resetResult =
                await _userManager.ResetAccessFailedCountAsync(user);

            if (!resetResult.Succeeded)
            {
                return null;
            }

            return GenerateToken(user);
        }

        private AuthResponseDto GenerateToken(
            ApplicationUser user)
        {
            DateTime expiresAt = DateTime.UtcNow.AddMinutes(
                _jwtSettings.ExpiryMinutes);

            Claim[] claims = new Claim[]
            {
                new Claim(
                    ClaimTypes.NameIdentifier, user.Id),

                new Claim(
                    ClaimTypes.Email,
                    user.Email ?? string.Empty),

                new Claim(
                    JwtRegisteredClaimNames.Jti,
                    Guid.NewGuid().ToString())
            };

            SymmetricSecurityKey securityKey =
                new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(_jwtSettings.Key));

            SigningCredentials credentials =
                new SigningCredentials(
                    securityKey,
                    SecurityAlgorithms.HmacSha256);

            JwtSecurityToken token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: expiresAt,
                signingCredentials: credentials);

            string tokenString =
                new JwtSecurityTokenHandler().WriteToken(token);

            return new AuthResponseDto
            {
                UserId = user.Id,
                Email = user.Email ?? string.Empty,
                Token = tokenString,
                ExpiresAt = expiresAt
            };
        }
    }
}