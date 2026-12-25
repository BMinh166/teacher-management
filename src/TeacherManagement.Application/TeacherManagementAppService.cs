using TeacherManagement.Localization;
using Volo.Abp.Application.Services;

namespace TeacherManagement;

/* Inherit your application services from this class.
 */
public abstract class TeacherManagementAppService : ApplicationService
{
    protected TeacherManagementAppService()
    {
        LocalizationResource = typeof(TeacherManagementResource);
    }
}
