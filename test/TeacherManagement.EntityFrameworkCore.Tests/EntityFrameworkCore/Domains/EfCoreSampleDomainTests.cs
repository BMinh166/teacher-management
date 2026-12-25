using TeacherManagement.Samples;
using Xunit;

namespace TeacherManagement.EntityFrameworkCore.Domains;

[Collection(TeacherManagementTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<TeacherManagementEntityFrameworkCoreTestModule>
{

}
