using System.Collections.Generic;

namespace MvcExampleP33.Models;

public class RoleItem
{
    public string Name { get; set; } = "";
    public bool Selected { get; set; }
}

public class UserRolesViewModel
{
    public int UserId { get; set; }
    public string Email { get; set; } = "";
    public List<RoleItem> Roles { get; set; } = new();
}