using AutoMapper;
using BookStore.Business.Dtos.Requests;
using BookStore.Business.Dtos.Responses;
using BookStore.Entities.Concrete;

namespace BookStore.Business.Mappings;

public sealed class MappingProfile: Profile
{
    public MappingProfile()
    {
        CreateMap<Book, BookResponse>();

        CreateMap<CreateBookRequest, Book>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore());

        CreateMap<UpdateBookRequest, Book>()
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore());
    }
}
