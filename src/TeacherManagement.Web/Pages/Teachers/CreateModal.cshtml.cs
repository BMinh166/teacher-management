using Microsoft.AspNetCore.Authorization;
using TeacherManagement.Permissions;
using System.Threading.Tasks;
using TeacherManagement.Teachers;
using Microsoft.AspNetCore.Mvc;
namespace TeacherManagement.Web.Pages.Teachers
{
    [Authorize(TeacherManagementPermissions.Teachers.Default)]
    [Authorize(TeacherManagementPermissions.Teachers.Create)]
    public class CreateModalModel : TeacherManagementPageModel
    {
        [BindProperty]
        public CreateUpdateTeacherDto Teacher { get; set; } = new();
        private readonly ITeacherAppService _teacherAppService;
        public CreateModalModel(ITeacherAppService teacherAppService)
        {
            _teacherAppService = teacherAppService;
        }
        public void OnGet()
        {
            Teacher = new CreateUpdateTeacherDto();
        }
        public async Task<IActionResult> OnPostAsync()
        {
            ValidateModel();
            await _teacherAppService.CreateAsync(Teacher);
            return NoContent();
        }
    }
}
