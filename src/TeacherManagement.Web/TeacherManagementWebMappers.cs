using Riok.Mapperly.Abstractions;
using Volo.Abp.Mapperly;
using TeacherManagement.Authors;
using TeacherManagement.Books;
namespace TeacherManagement.Web;
[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class TeacherManagementWebMappers : MapperBase<BookDto, CreateUpdateBookDto>
{
    public override partial CreateUpdateBookDto Map(BookDto source);
    public override partial void Map(BookDto source, CreateUpdateBookDto destination);
}
[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class TeacherManagementAuthorDtoToCreateUpdateAuthorDtoMapper : MapperBase<AuthorDto, CreateUpdateAuthorDto>
{
    public override partial CreateUpdateAuthorDto Map(AuthorDto source);
    public override partial void Map(AuthorDto source, CreateUpdateAuthorDto destination);
}
