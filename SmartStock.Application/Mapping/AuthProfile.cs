using AutoMapper;
using SmartStock.Application.DTOs.Auth;
using SmartStock.Domain.Entities.Auth;

namespace SmartStock.Application.Mapping;

public class AuthProfile : Profile
{
    public AuthProfile()
    {
        CreateMap<ApplicationUser, AuthResponse>()
            .ForMember(dest => dest.Username,
                opt => opt.MapFrom(src => src.UserName))
            .ForMember(dest => dest.Email,
                opt => opt.MapFrom(src => src.Email))
              .ForMember(dest => dest.userId,
                opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Token,
                opt => opt.Ignore())
            .ForMember(dest => dest.ExpiresAt,
                opt => opt.Ignore())
            .ForMember(dest => dest.Roles,
                opt => opt.Ignore());

        CreateMap<ApplicationUser, AssignRoleResponse>()
            .ForMember(dest => dest.UserId,
                opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.UserName,
                opt => opt.MapFrom(src => src.UserName))
            .ForMember(dest => dest.AssignedRole,
                opt => opt.Ignore());
    }
}