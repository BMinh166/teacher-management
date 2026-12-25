using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TeacherManagement.Students;

public class CreateUpdateStudentDto
{
    [Required]
    public Guid TeacherId { get; set; }

    [Required]
    [StringLength(StudentConsts.MaxFullNameLength)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    public DateTime BirthDate { get; set; }

    [Required]
    [StringLength (StudentConsts.MaxEmailLength)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(StudentConsts.MaxPhoneLength)]
    [Phone]
    public string PhoneNumber { get; set; } = string.Empty;
}
