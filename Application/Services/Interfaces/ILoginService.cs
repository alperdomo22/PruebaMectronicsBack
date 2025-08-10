using Application.DTOs.Request;
using Application.DTOs.Response;

namespace Application.Services.Interfaces
{
    public interface ILoginService
    {
        public Task<GeneralResponseDto<UserResponseDto>> Authenticate(LoginRequestDto loginProperties);
        public Task<GeneralResponseDto<string>> HashearPassword(LoginRequestDto loginProperties);
    }
}
