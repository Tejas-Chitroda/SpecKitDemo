using LeaveRequestSystem.Web.Data;
using LeaveRequestSystem.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace LeaveRequestSystem.Web.Services;

public class CurrentUserService
{
    private const string SessionKey = "ActiveUserId";

    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ApplicationDbContext _dbContext;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor, ApplicationDbContext dbContext)
    {
        _httpContextAccessor = httpContextAccessor;
        _dbContext = dbContext;
    }

    public async Task<User?> GetCurrentUserAsync()
    {
        var session = _httpContextAccessor.HttpContext?.Session;
        if (session is null)
        {
            return null;
        }

        var idString = session.GetString(SessionKey);
        if (!int.TryParse(idString, out var userId))
        {
            return null;
        }

        return await _dbContext.Users.AsNoTracking()
            .FirstOrDefaultAsync(user => user.Id == userId);
    }

    public void SetActiveUser(int userId)
    {
        _httpContextAccessor.HttpContext?.Session.SetString(SessionKey, userId.ToString());
    }

    public void ClearActiveUser()
    {
        _httpContextAccessor.HttpContext?.Session.Remove(SessionKey);
    }

    public int? GetActiveUserId()
    {
        var idString = _httpContextAccessor.HttpContext?.Session.GetString(SessionKey);
        return int.TryParse(idString, out var id) ? id : null;
    }
}
