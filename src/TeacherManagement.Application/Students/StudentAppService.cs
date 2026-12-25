using System;
using System.Collections.Generic;
using System.Linq.Dynamic.Core;
using System.Runtime.Serialization;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using TeacherManagement.Teachers;
using Microsoft.AspNetCore.Authorization;
using TeacherManagement.Permissions;

namespace TeacherManagement.Students;

[Authorize(TeacherManagementPermissions.Students.Default)]
public class StudentAppService : ApplicationService, IStudentAppService
{
    private readonly IRepository<Teacher, Guid> _teacherRepository;
    private readonly IRepository<Student, Guid> _repository;

    public StudentAppService(IRepository<Student, Guid> repository, IRepository<Teacher, Guid> teacherRepository)
    {
        _repository = repository;
        _teacherRepository = teacherRepository;
    }

    [Authorize(TeacherManagementPermissions.Students.Create)]
    public async Task<StudentDto> CreateAsync(CreateUpdateStudentDto input)
    {
        await _teacherRepository.GetAsync(input.TeacherId);
        var student = ObjectMapper.Map<CreateUpdateStudentDto, Student>(input);
        await _repository.InsertAsync(student);
        return ObjectMapper.Map<Student, StudentDto>(student);
    }

    [Authorize(TeacherManagementPermissions.Students.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        await _repository.DeleteAsync(id);
    }

    public async Task<StudentDto> GetAsync(Guid id)
    {
        var student = await _repository.GetAsync(id);
        return ObjectMapper.Map<Student, StudentDto>(student);
    }

    public async Task<PagedResultDto<StudentDto>> GetListAsync(GetStudentListDto input)
    {
        await _teacherRepository.GetAsync(input.TeacherId);
        var queryable = await _repository.GetQueryableAsync();
        var query = queryable.Where(
            x => x.TeacherId == input.TeacherId)
            .WhereIf(
            !string.IsNullOrWhiteSpace(input.Filter),
            x => x.FullName.ToLower().Contains(input.Filter!.ToLower()));
        var totalCount = await AsyncExecuter.CountAsync(query);
        query = query.OrderBy(input.Sorting.IsNullOrWhiteSpace() ? "FullName" : input.Sorting)
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount);
        var students = await AsyncExecuter.ToListAsync(query);
        return new PagedResultDto<StudentDto>(
            totalCount,
            ObjectMapper.Map<List<Student>, List<StudentDto>>(students));
    }

    [Authorize(TeacherManagementPermissions.Students.Edit)]
    public async Task<StudentDto> UpdateAsync(Guid id, CreateUpdateStudentDto input)
    {
        var student = await _repository.GetAsync(id);
        if (student.TeacherId != input.TeacherId)
        {
            await _teacherRepository.GetAsync(input.TeacherId);
        }
        ObjectMapper.Map(input, student);
        await _repository.UpdateAsync(student);
        return ObjectMapper.Map<Student, StudentDto>(student);
    }
}
