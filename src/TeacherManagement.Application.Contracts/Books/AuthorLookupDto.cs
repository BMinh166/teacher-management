using System;
using Volo.Abp.Application.Dtos;

namespace TeacherManagement.Books;

public class AuthorLookupDto : EntityDto<Guid>
{
    public string Name { get; set; }
}
