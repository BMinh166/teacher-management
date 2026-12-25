using Volo.Abp.Modularity;

namespace TeacherManagement;

[DependsOn(
    typeof(TeacherManagementApplicationModule),
    typeof(TeacherManagementDomainTestModule)
)]
public class TeacherManagementApplicationTestModule : AbpModule
{

}
