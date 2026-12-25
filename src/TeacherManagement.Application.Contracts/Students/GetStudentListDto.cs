using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;

namespace TeacherManagement.Students;
public class GetStudentListDto : PagedAndSortedResultRequestDto
{
    public Guid TeacherId { get; set; }
    public string? Filter { get; set; }
}
