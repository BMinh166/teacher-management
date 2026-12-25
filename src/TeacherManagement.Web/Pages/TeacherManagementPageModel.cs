using TeacherManagement.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;

namespace TeacherManagement.Web.Pages;

public abstract class TeacherManagementPageModel : AbpPageModel
{
    protected TeacherManagementPageModel()
    {
        LocalizationResourceType = typeof(TeacherManagementResource);
    }
}
