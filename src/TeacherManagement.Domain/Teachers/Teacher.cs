using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace TeacherManagement.Teachers;
public class Teacher : FullAuditedAggregateRoot<Guid>
{
    public string FullName { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
}

