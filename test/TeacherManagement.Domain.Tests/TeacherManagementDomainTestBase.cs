using Volo.Abp.Modularity;

namespace TeacherManagement;

/* Inherit from this class for your domain layer tests. */
public abstract class TeacherManagementDomainTestBase<TStartupModule> : TeacherManagementTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
