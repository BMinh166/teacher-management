using Volo.Abp.Modularity;

namespace TeacherManagement;

public abstract class TeacherManagementApplicationTestBase<TStartupModule> : TeacherManagementTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
