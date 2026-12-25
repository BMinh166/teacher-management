using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace TeacherManagement.Data;

/* This is used if database provider does't define
 * ITeacherManagementDbSchemaMigrator implementation.
 */
public class NullTeacherManagementDbSchemaMigrator : ITeacherManagementDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
