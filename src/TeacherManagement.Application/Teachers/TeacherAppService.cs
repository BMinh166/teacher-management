using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;
using TeacherManagement.Permissions;
using TeacherManagement.Students;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace TeacherManagement.Teachers;

[Authorize(TeacherManagementPermissions.Teachers.Default)]
public class TeacherAppService : ApplicationService, ITeacherAppService
{
    private readonly IRepository<Teacher, Guid> _repository;
    private readonly IRepository<Student, Guid> _studentRepository;

    public TeacherAppService(IRepository<Teacher, Guid> repository, IRepository<Student, Guid> studentRepository)
    {
        _repository = repository;
        _studentRepository = studentRepository;
    }

    [Authorize(TeacherManagementPermissions.Teachers.Create)]
    public async Task<TeacherDto> CreateAsync(CreateUpdateTeacherDto input)
    {
        var teacher = ObjectMapper.Map<CreateUpdateTeacherDto, Teacher>(input);
        await _repository.InsertAsync(teacher);
        return ObjectMapper.Map<Teacher, TeacherDto>(teacher);
    }

    [Authorize(TeacherManagementPermissions.Teachers.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        var hasStudents = await _studentRepository.AnyAsync(
            x => x.TeacherId == id
        );
        if (hasStudents)
        {
            throw new BusinessException(
                TeacherManagementDomainErrorCodes
                    .CannotDeleteTeacherWithStudents);
        }
        await _repository.DeleteAsync(id);
    }

    public async Task<TeacherDto> GetAsync(Guid id)
    {
        var teacher = await _repository.GetAsync(id);
        return ObjectMapper.Map<Teacher, TeacherDto>(teacher);
    }

    public async Task<PagedResultDto<TeacherDto>> GetListAsync(GetTeacherListDto input)
    {
        var queryable = await _repository.GetQueryableAsync();
        var query = queryable.WhereIf(
            !string.IsNullOrWhiteSpace(input.Filter),
            x => x.FullName.ToLower().Contains(input.Filter!.ToLower())
        );
        var totalCount = await AsyncExecuter.CountAsync(query);
        query = query.OrderBy(input.Sorting.IsNullOrWhiteSpace() ? "FullName" : input.Sorting)
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount);
        var teachers = await AsyncExecuter.ToListAsync(query);
        return new PagedResultDto<TeacherDto>(
            totalCount,
            ObjectMapper.Map<List<Teacher>, List<TeacherDto>>(teachers));
    }

    [Authorize(TeacherManagementPermissions.Teachers.Edit)]
    public async Task<TeacherDto> UpdateAsync(Guid id, CreateUpdateTeacherDto input)
    {
        var teacher = await _repository.GetAsync(id);
        ObjectMapper.Map<CreateUpdateTeacherDto, Teacher>(input, teacher);
        await _repository.UpdateAsync(teacher);
        return ObjectMapper.Map<Teacher, TeacherDto>(teacher);
    }
}
