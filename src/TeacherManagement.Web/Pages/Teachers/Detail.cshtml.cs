using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeacherManagement.Permissions;
using TeacherManagement.Teachers;
using Volo.Abp.Domain.Entities;

namespace TeacherManagement.Web.Pages.Teachers;

[Authorize(TeacherManagementPermissions.Teachers.Default)]
public class DetailModel(ITeacherAppService teacherAppService) : TeacherManagementPageModel
{
    public TeacherDto? Teacher { get; private set; }

    public async Task<IActionResult> OnGetAsync(Guid? id)
    {
        if (ModelState.IsValid && id.HasValue && id.Value != Guid.Empty)
        {
            try
            {
                Teacher = await teacherAppService.GetAsync(id.Value);
            }
            catch (EntityNotFoundException)
            {
                // The repository excludes soft-deleted teachers.
            }
        }

        if (Teacher is null)
        {
            Response.StatusCode = 404;
        }

        return Page();
    }
}
