using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeacherManagement.Permissions;
using TeacherManagement.Students;
using TeacherManagement.Teachers;

namespace TeacherManagement.Web.Pages.Teachers;

[Authorize(TeacherManagementPermissions.Teachers.Default)]
[Authorize(TeacherManagementPermissions.Students.Default)]
[Authorize(TeacherManagementPermissions.Students.Create)]
public class CreateStudentModalModel(
    ITeacherAppService teacherAppService,
    IStudentAppService studentAppService) : TeacherManagementPageModel
{
    [BindProperty]
    public CreateUpdateStudentDto Student { get; set; } = new();

    public string TeacherName { get; private set; } = string.Empty;

    public async Task<IActionResult> OnGetAsync(Guid teacherId)
    {
        if (!ModelState.IsValid || teacherId == Guid.Empty)
        {
            return BadRequest();
        }

        var teacher = await teacherAppService.GetAsync(teacherId);
        Student.TeacherId = teacher.Id;
        TeacherName = teacher.FullName;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        ValidateModel();
        await studentAppService.CreateAsync(Student);
        return NoContent();
    }
}
