using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Services;

namespace TeacherManagement.Students;

public interface IStudentAppService :
    ICrudAppService<
        StudentDto,
        Guid,
        GetStudentListDto,
        CreateUpdateStudentDto>
{

}
