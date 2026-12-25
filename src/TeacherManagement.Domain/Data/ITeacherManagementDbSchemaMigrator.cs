using System.Threading.Tasks;

namespace TeacherManagement.Data;

public interface ITeacherManagementDbSchemaMigrator
{
    Task MigrateAsync();
}
