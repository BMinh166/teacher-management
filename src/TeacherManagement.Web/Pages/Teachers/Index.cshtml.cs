using Microsoft.AspNetCore.Authorization;
using TeacherManagement.Permissions;

namespace TeacherManagement.Web.Pages.Teachers;

[Authorize(TeacherManagementPermissions.Teachers.Default)]
public class IndexModel : TeacherManagementPageModel
{
}
