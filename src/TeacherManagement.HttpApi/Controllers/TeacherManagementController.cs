using TeacherManagement.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace TeacherManagement.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class TeacherManagementController : AbpControllerBase
{
    protected TeacherManagementController()
    {
        LocalizationResource = typeof(TeacherManagementResource);
    }
}
