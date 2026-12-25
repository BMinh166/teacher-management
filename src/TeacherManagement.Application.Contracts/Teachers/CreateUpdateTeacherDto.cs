using System;
using System.ComponentModel.DataAnnotations;

namespace TeacherManagement.Teachers;

public class CreateUpdateTeacherDto
{
    [Required]
    [StringLength(TeacherConsts.MaxFullNameLength)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    public DateTime BirthDate { get; set; }

    [Required]
    [StringLength(TeacherConsts.MaxEmailLength)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(TeacherConsts.MaxPhoneLength)]
    [Phone]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(TeacherConsts.MaxSubjectLength)]
    public string Subject { get; set; } = string.Empty;
}
