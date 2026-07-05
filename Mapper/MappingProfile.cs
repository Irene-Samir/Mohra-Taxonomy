using AutoMapper;
using El_3ear.Dtos;
using El_3ear.Models;
using static El_3ear.Dtos.AnimalDtos;
using static El_3ear.Dtos.CategoryDtos;

namespace El_3ear.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // ===========================
            // Category
            // ===========================

            CreateMap<Category, CategoryDtos>();

            CreateMap<CreateCategoryDto, Category>()
                .ForMember(dest => dest.ImageUrl,
                    opt => opt.Ignore());

            CreateMap<UpdateCategoryDto, Category>()
                .ForMember(dest => dest.ImageUrl,
                    opt => opt.Ignore());


            // ===========================
            // Animal
            // ===========================

            CreateMap<Animal, GetAnimalDto>()
                .ForMember(dest => dest.CategoryName,
                    opt => opt.MapFrom(src => src.Category.Name));

            CreateMap<CreateAnimalDto, Animal>();

            CreateMap<UpdateAnimalDto, Animal>();


            // ===========================
            // Animal Images
            // ===========================

            CreateMap<AnimalImage, AnimalImageDto>();
           

            CreateMap<UploadAnimalImageDto, AnimalImage>();
        }
    }
}