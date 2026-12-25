using Xunit;

namespace TeacherManagement.EntityFrameworkCore;

[CollectionDefinition(TeacherManagementTestConsts.CollectionDefinitionName)]
public class TeacherManagementEntityFrameworkCoreCollection : ICollectionFixture<TeacherManagementEntityFrameworkCoreFixture>
{

}
