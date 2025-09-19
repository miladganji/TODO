using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TOTO.Application.Command.TODO;
using TOTO.Application.Dto.User;
using TOTO.Domain.Entities;

namespace TOTO.Application.Helpers
{
    public class MapperProfile:Profile
    {
        public MapperProfile()
        {
            CreateMap<User, GetUserByIdDto>();
            CreateMap<User, GetAllUserDto>();
            CreateMap<UpdateToDoCommand, ToDo>();
            CreateMap<UpdateToDoCommand,UpdateToDoCommand>();
            // هر نگاشت دیگه ای که نیاز داری اینجا تعریف کن
        }
    }
}
