using Riok.Mapperly.Abstractions;
using Volo.Abp.Mapperly;
using TeacherManagement.Authors;
using TeacherManagement.Teachers;
using TeacherManagement.Books;
using TeacherManagement.Students;

namespace TeacherManagement;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class TeacherManagementBookToBookDtoMapper : MapperBase<Book, BookDto>
{
    [MapperIgnoreTarget(nameof(BookDto.AuthorName))]
    public override partial BookDto Map(Book source);

    [MapperIgnoreTarget(nameof(BookDto.AuthorName))]
    public override partial void Map(Book source, BookDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class TeacherManagementCreateUpdateBookDtoToBookMapper : MapperBase<CreateUpdateBookDto, Book>
{
    public override partial Book Map(CreateUpdateBookDto source);

    public override partial void Map(CreateUpdateBookDto source, Book destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class TeacherManagementAuthorToAuthorDtoMapper : MapperBase<Author, AuthorDto>
{
    public override partial AuthorDto Map(Author source);

    public override partial void Map(Author source, AuthorDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class TeacherManagementCreateUpdateAuthorDtoToAuthorMapper : MapperBase<CreateUpdateAuthorDto, Author>
{
    public override partial Author Map(CreateUpdateAuthorDto source);

    public override partial void Map(CreateUpdateAuthorDto source, Author destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class TeacherManagementAuthorToAuthorExcelDtoMapper : MapperBase<Author, AuthorExcelDto>
{
    public override partial AuthorExcelDto Map(Author source);

    public override partial void Map(Author source, AuthorExcelDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class TeacherManagementTeacherToTeacherDtoMapper : MapperBase<Teacher, TeacherDto>
{
    public override partial TeacherDto Map(Teacher source);
    public override partial void Map(Teacher source, TeacherDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class TeacherManagementCreateUpdateTeacherDtoToTeacherMapper :
    MapperBase<CreateUpdateTeacherDto, Teacher>
{
    public override partial Teacher Map(CreateUpdateTeacherDto source);
    public override partial void Map(CreateUpdateTeacherDto source, Teacher destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class TeacherManagementStudentToStudentDtoMapper : MapperBase<Student, StudentDto>
{
    public override partial StudentDto Map(Student source);
    public override partial void Map(Student source, StudentDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class TeacherManagementCreateStudentDtoToStudentMapper :
    MapperBase<CreateUpdateStudentDto, Student>
{
    public override partial Student Map(CreateUpdateStudentDto source);
    public override partial void Map(CreateUpdateStudentDto source, Student destination);
}
