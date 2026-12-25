using TeacherManagement.Samples;
using Xunit;

namespace TeacherManagement.EntityFrameworkCore.Applications;

[Collection(TeacherManagementTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<TeacherManagementEntityFrameworkCoreTestModule>
{

}
