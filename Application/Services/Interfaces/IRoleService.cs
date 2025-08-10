using Application.DTOs.Request;
using Application.DTOs.Response;

namespace Application.Services.Interfaces
{
    public interface IRoleService
    {
        public Task<GeneralResponseDto<RoleResponseDto[]>> GetAll();
        public Task<GeneralResponseDto<RoleResponseDto>> Add(RoleRequestDto user);
        public Task<GeneralResponseDto<RoleResponseDto>> Update(int id, RoleRequestDto user);
        public Task<GeneralResponseDto<string>> Delete(int id);
    }
}
