using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeacherManagement.Permissions;

namespace TeacherManagement.Web.Pages;

public class IndexModel : TeacherManagementPageModel
{
    public async Task<IActionResult> OnGetAsync()
    {
        if (await AuthorizationService.IsGrantedAsync(TeacherManagementPermissions.Teachers.Default))
        {
            return RedirectToPage("/Teachers/Index");
        }

        return Page();
    }
}
