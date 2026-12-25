using System;
using Volo.Abp.Application.Dtos;

namespace TeacherManagement.Teachers;
public class TeacherDto : FullAuditedEntityDto<Guid>
{
    public string FullName { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
}
