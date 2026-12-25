using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TeacherManagement.Data;
using Volo.Abp.DependencyInjection;

namespace TeacherManagement.EntityFrameworkCore;

public class EntityFrameworkCoreTeacherManagementDbSchemaMigrator
    : ITeacherManagementDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreTeacherManagementDbSchemaMigrator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolving the TeacherManagementDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<TeacherManagementDbContext>()
            .Database
            .MigrateAsync();
    }
}
