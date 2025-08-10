using Application.DTOs.Request;
using Application.DTOs.Response;
using Domain.Entities;

namespace Application.Services.Interfaces
{
    public interface IUserService
    {
        public Task<GeneralResponseDto<UserResponseDto[]>> GetAll();
        public Task<GeneralResponseDto<UserResponseDto>> Add(UserRequestDto user);
        public Task<GeneralResponseDto<UserResponseDto>> Update(int id, UserRequestDto user);
        public Task<GeneralResponseDto<string>> Delete(int id);
        public Task<GeneralResponseDto<UserResponseDto>> UpdateNewPassword(LoginRequestDto loginProperties);
    }
}
