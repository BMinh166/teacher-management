using Microsoft.AspNetCore.Authorization;
using TeacherManagement.Permissions;
using System;
using System.Threading.Tasks;
using TeacherManagement.Teachers;
using Microsoft.AspNetCore.Mvc;
namespace TeacherManagement.Web.Pages.Teachers;
[Authorize(TeacherManagementPermissions.Teachers.Default)]
[Authorize(TeacherManagementPermissions.Teachers.Edit)]
public class EditModalModel : TeacherManagementPageModel
{
    [HiddenInput]
    [BindProperty(SupportsGet = true)]
    public Guid Id { get; set; }
    [BindProperty]
    public CreateUpdateTeacherDto Teacher { get; set; } = new();
    private readonly ITeacherAppService _teacherAppService;

    public EditModalModel(ITeacherAppService teacherAppService)
    {
        _teacherAppService = teacherAppService;
    }

    public async Task OnGetAsync()
    {
        var teacherDto = await _teacherAppService.GetAsync(Id);
        Teacher = ObjectMapper.Map<TeacherDto, CreateUpdateTeacherDto>(teacherDto);
    }

    public async Task<IActionResult> OnPostAsync()
    {
        ValidateModel();
        await _teacherAppService.UpdateAsync(Id, Teacher);
        return NoContent();
    }
}
