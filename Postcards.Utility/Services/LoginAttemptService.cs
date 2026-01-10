using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Postcards.Models;

namespace Postcards.Utility.Services
{
    public class LoginAttemptService
    {
        //private readonly ApplicationDbContext _dbContext;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<LoginAttemptService> _logger;

        //public LoginAttemptService(ApplicationDbContext dbContext,
        //                           UserManager<ApplicationUser> userManager,
        //                           ILogger<LoginAttemptService> logger)
        //{
        //    _dbContext = dbContext;
        //    _userManager = userManager;
        //    _logger = logger;
        //}

        public async Task LogLoginAttemptAsync(string userId, string userName, string result,
                                                string ipAddress, string authProvider,
                                                bool isTwoFactorUsed, string userAgent,
                                                string browser, string operatingSystem,
                                                string deviceType)
        {
            var loginAttempt = new AppUseInfo
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                UserName = userName,
                LoginTimeUTC = DateTime.UtcNow,
                LoginResult = result,
                IPAddress = ipAddress,
                AuthProvider = authProvider,
                IsTwoFactorUsed = isTwoFactorUsed,
                UserAgent = userAgent,
                Browser = browser,
                OperatingSystem = operatingSystem,
                DeviceType = deviceType
            };

            try
            {
                //_dbContext.AppUseInfos.Add(loginAttempt);
                //await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error logging login attempt for user {userName}: {ex.Message}");
            }
        }
    }
}
