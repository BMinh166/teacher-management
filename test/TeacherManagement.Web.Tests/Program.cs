using Microsoft.AspNetCore.Builder;
using TeacherManagement;
using Volo.Abp.AspNetCore.TestBase;

var builder = WebApplication.CreateBuilder();
builder.Environment.ContentRootPath = GetWebProjectContentRootPathHelper.Get("TeacherManagement.Web.csproj"); 
await builder.RunAbpModuleAsync<TeacherManagementWebTestModule>(applicationName: "TeacherManagement.Web");

public partial class Program
{
}
