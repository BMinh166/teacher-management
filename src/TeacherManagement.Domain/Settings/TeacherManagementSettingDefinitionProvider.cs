using Volo.Abp.Settings;

namespace TeacherManagement.Settings;

public class TeacherManagementSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(TeacherManagementSettings.MySetting1));
    }
}
