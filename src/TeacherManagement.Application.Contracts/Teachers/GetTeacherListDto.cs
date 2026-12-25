using Volo.Abp.Application.Dtos;

namespace TeacherManagement.Teachers;

public class GetTeacherListDto : PagedAndSortedResultRequestDto
{
    public string? Filter { get; set; }
}
