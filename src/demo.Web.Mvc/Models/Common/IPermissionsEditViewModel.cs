using demo.Roles.Dto;
using System.Collections.Generic;

namespace demo.Web.Models.Common;

public interface IPermissionsEditViewModel
{
    List<FlatPermissionDto> Permissions { get; set; }
}