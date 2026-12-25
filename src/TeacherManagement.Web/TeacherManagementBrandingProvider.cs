using Volo.Abp.Ui.Branding;
using Volo.Abp.DependencyInjection;
using Microsoft.Extensions.Localization;
using TeacherManagement.Localization;

namespace TeacherManagement.Web;

[Dependency(ReplaceServices = true)]
public class TeacherManagementBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<TeacherManagementResource> _localizer;

    public TeacherManagementBrandingProvider(IStringLocalizer<TeacherManagementResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["Menu:TeacherManagement"];

    public override string? LogoUrl => "~/images/logo/leptonxlite/logo-light-thumbnail.png";

    public override string? LogoIconUrl => "~/images/logo/leptonxlite/logo-dark-thumbnail.png";
}
