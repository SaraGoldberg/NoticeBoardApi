using AutoMapper;
using NoticeBoardApi.Models;
using NoticeBoardApi.Models.DTOs;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace NoticeBoardApi.Profiles
{
    public class NoticeProfile : Profile
    {
        public NoticeProfile()
        {
            CreateMap<NoticeCreateDto, Notice>();
            CreateMap<LocationDto, Location>();

            CreateMap<NoticeUpdateDto, Notice>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<Notice, NoticeResponseDto>();
            CreateMap<Location, LocationDto>();
        }
    }
}