using TeacherManagement.Books;
using Xunit;

namespace TeacherManagement.EntityFrameworkCore.Applications.Books;

[Collection(TeacherManagementTestConsts.CollectionDefinitionName)]
public class EfCoreBookAppService_Tests : BookAppService_Tests<TeacherManagementEntityFrameworkCoreTestModule>
{

}