using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace TeacherManagement.Pages;

[Collection(TeacherManagementTestConsts.CollectionDefinitionName)]
public class Index_Tests : TeacherManagementWebTestBase
{
    [Fact]
    public async Task Welcome_Page()
    {
        var response = await GetResponseAsStringAsync("/");
        response.ShouldNotBeNull();
    }
}
