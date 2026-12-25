using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace TeacherManagement.Teachers;

public interface ITeacherAppService : 
    ICrudAppService<
        TeacherDto,
        Guid,
        GetTeacherListDto,
        CreateUpdateTeacherDto>
{
    

}
