using AutoMapper;
using Hotel_Hols.DTOs;
using Hotel_Hols.Models;

namespace Hotel_Hols.Mapper
{
    public class ProfileMapping : Profile
    {
        public ProfileMapping()
        {
            CreateMap<Staff, StaffDTO>();

            CreateMap<Department, DepartmentDTO>();

            CreateMap<Room, RoomDTO>();

            CreateMap<Guest, GuestDTO>();

            CreateMap<UpdateGuestDTO, Guest>();
            CreateMap<UpdateRoomDTO, Room>();
            CreateMap<UpdateStaffDTO, Staff>();

            CreateMap<CreateGuestDTO, Guest>();
            CreateMap<CreateRoomDTO, Room>();
            CreateMap<CreateStaffDTO, Staff>();
        }
    }
}
