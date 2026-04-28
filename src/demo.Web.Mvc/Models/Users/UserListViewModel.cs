using demo.Roles.Dto;
using System.Collections.Generic;

namespace demo.Web.Models.Users;

public class UserListViewModel
{
    public IReadOnlyList<RoleDto> Roles { get; set; }
}
