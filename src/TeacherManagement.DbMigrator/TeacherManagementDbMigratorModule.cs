using TeacherManagement.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace TeacherManagement.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(TeacherManagementEntityFrameworkCoreModule),
    typeof(TeacherManagementApplicationContractsModule)
)]
public class TeacherManagementDbMigratorModule : AbpModule
{
}
