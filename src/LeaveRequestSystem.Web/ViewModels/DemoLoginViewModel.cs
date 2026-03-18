using LeaveRequestSystem.Web.Models;

namespace LeaveRequestSystem.Web.ViewModels;

public class DemoLoginViewModel
{
    public int? SelectedUserId { get; set; }

    public IEnumerable<DemoUserOption> Users { get; set; } = Enumerable.Empty<DemoUserOption>();
}

public class DemoUserOption
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public UserRole Role { get; set; }
}
