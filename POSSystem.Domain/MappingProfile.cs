using AutoMapper;
using POSSystem.Domain.GetModels;
using POSSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain {
    public class MappingProfile : Profile {
        public MappingProfile() {
            CreateMap<GetUserDTO, UserDTO>().ReverseMap();
            CreateMap<GetProductCategoryDTO, ProductCategoryDTO>().ReverseMap();
            CreateMap<GetUnitOfMeasureDTO, UnitOfMeasureDTO>().ReverseMap();
            
        }
        public static MapperConfiguration GetConfig() {
            return new MapperConfiguration(c => c.AddProfile(new MappingProfile()));
        }
    }
}
