using FinanceMarketSimulator.BLL.DTOs;
using Microsoft.AspNetCore.Identity;

namespace FinanceMarketSimulator.BLL.Interfaces
{
    public interface IAuthService
    {
        Task<IdentityResult> RegisterAsync(RegisterDto request);

        Task<AuthResponseDto?> LoginAsync(LoginDto request);
    }
}