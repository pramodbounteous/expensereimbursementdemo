using demo.Roles.Dto;
using System.Collections.Generic;

namespace demo.Web.Models.Roles;

public class RoleListViewModel
{
    public IReadOnlyList<PermissionDto> Permissions { get; set; }
}
