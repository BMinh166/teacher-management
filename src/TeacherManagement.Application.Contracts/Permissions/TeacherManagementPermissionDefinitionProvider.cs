using TeacherManagement.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace TeacherManagement.Permissions;

public class TeacherManagementPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(TeacherManagementPermissions.GroupName);

        var booksPermission = myGroup.AddPermission(TeacherManagementPermissions.Books.Default, L("Permission:Books"));
        booksPermission.AddChild(TeacherManagementPermissions.Books.Create, L("Permission:Books.Create"));
        booksPermission.AddChild(TeacherManagementPermissions.Books.Edit, L("Permission:Books.Edit"));
        booksPermission.AddChild(TeacherManagementPermissions.Books.Delete, L("Permission:Books.Delete"));

        var authorsPermission = myGroup.AddPermission(TeacherManagementPermissions.Authors.Default, L("Permission:Authors"));
        authorsPermission.AddChild(TeacherManagementPermissions.Authors.Create, L("Permission:Authors.Create"));
        authorsPermission.AddChild(TeacherManagementPermissions.Authors.Edit, L("Permission:Authors.Edit"));
        authorsPermission.AddChild(TeacherManagementPermissions.Authors.Delete, L("Permission:Authors.Delete"));

        var teachersPermission = myGroup.AddPermission(TeacherManagementPermissions.Teachers.Default, L("Permission:Teachers"));
        teachersPermission.AddChild(TeacherManagementPermissions.Teachers.Create, L("Permission:Teachers.Create"));
        teachersPermission.AddChild(TeacherManagementPermissions.Teachers.Edit, L("Permission:Teachers.Edit"));
        teachersPermission.AddChild(TeacherManagementPermissions.Teachers.Delete, L("Permission:Teachers.Delete"));

        var studentsPermission = myGroup.AddPermission(TeacherManagementPermissions.Students.Default, L("Permission:Students"));
        studentsPermission.AddChild(TeacherManagementPermissions.Students.Create, L("Permission:Students.Create"));
        studentsPermission.AddChild(TeacherManagementPermissions.Students.Edit, L("Permission:Students.Edit"));
        studentsPermission.AddChild(TeacherManagementPermissions.Students.Delete, L("Permission:Students.Delete"));

        //Define your own permissions here. Example:
        //myGroup.AddPermission(TeacherManagementPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<TeacherManagementResource>(name);
    }
}
