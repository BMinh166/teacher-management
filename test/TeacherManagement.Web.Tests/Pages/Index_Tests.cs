using System.Net;
using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace TeacherManagement.Pages;

[Collection(TeacherManagementTestConsts.CollectionDefinitionName)]
public class Index_Tests : TeacherManagementWebTestBase
{
    [Fact]
    public async Task Home_Redirects_To_Teachers_With_The_Business_Layout()
    {
        using var redirect = await GetResponseAsync("/", HttpStatusCode.Found);
        redirect.Headers.Location.ShouldNotBeNull();
        redirect.Headers.Location.OriginalString.ShouldBe("/Teachers");

        var page = await GetResponseAsStringAsync(redirect.Headers.Location.OriginalString);
        page.ShouldContain("<body class=\"tm-business\">");
        page.ShouldContain("id=\"TeachersTable\"");
    }
}
