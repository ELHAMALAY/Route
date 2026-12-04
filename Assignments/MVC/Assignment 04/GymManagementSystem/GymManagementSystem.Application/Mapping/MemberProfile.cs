using AutoMapper;
using GymManagementSystem.Application.ViewModels.Members;
using GymManagementSystem.Domain.Common;
using GymManagementSystem.Domain.Entities;

namespace GymManagementSystem.Application.Mapping
{
    public class MemberProfile : Profile
    {
        public MemberProfile()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender,
                    opt => opt.MapFrom(src => src.Gender.ToString()));

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address,
                    opt => opt.MapFrom(src => new Address
                    {
                        BuildingNumber = src.BuildingNumber.ToString(),
                        Street = src.Street,
                        City = src.City
                    }))
                .ForMember(dest => dest.DateOfBirth,
                    opt => opt.MapFrom(src =>
                        src.DateOfBirth.ToDateTime(TimeOnly.MinValue)));

            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(dest => dest.Address,
                    opt => opt.MapFrom(src => new Address
                    {
                        BuildingNumber = src.BuildingNumber.ToString(),
                        Street = src.Street,
                        City = src.City
                    }))
                .ForMember(dest => dest.DateOfBirth,
                    opt => opt.MapFrom(src =>
                        src.DateOfBirth.ToDateTime(TimeOnly.MinValue)));

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(dest => dest.BuildingNumber,
                    opt => opt.MapFrom(src =>
                        int.Parse(src.Address.BuildingNumber)))
                .ForMember(dest => dest.DateOfBirth,
                    opt => opt.MapFrom(src =>
                        DateOnly.FromDateTime(src.DateOfBirth)));
        }
    }
}