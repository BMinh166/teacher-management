using Volo.Abp.Modularity;

namespace TeacherManagement;

[DependsOn(
    typeof(TeacherManagementDomainModule),
    typeof(TeacherManagementTestBaseModule)
)]
public class TeacherManagementDomainTestModule : AbpModule
{

}
