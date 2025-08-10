using Application.DTOs.Request;
using Application.DTOs.Response;
using Application.Services.Interfaces;
using Domain.Entities;
using Infraestructure.Repositories;
using Infraestructure.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class RoleService: IRoleService
    {
        public readonly IRoleRepository RoleRepository;

        public RoleService(IRoleRepository roleRepository)
        {
            RoleRepository = roleRepository;
        }

        public async Task<GeneralResponseDto<RoleResponseDto[]>> GetAll()
        {
            RoleResponseDto[] roles = (await RoleRepository
                .GetAll())
                .Select(role => new RoleResponseDto(role.Id, role.Name, role.RegisterDate))
                .ToArray();

            return new GeneralResponseDto<RoleResponseDto[]>
            {
                Success = true,
                Description = "Consulta realizada con exito",
                Data = roles
            };
        }

        public async Task<GeneralResponseDto<RoleResponseDto>> Add(RoleRequestDto role)
        {
            Role newRole = await RoleRepository.Add(await ValidateAddRole(role));

            return new GeneralResponseDto<RoleResponseDto>
            {
                Success = true,
                Description = "Rol registrado con exito",
                Data = new RoleResponseDto(
                    newRole.Id,
                    newRole.Name,
                    newRole.RegisterDate
                )
            };
        }

        public async Task<GeneralResponseDto<RoleResponseDto>> Update(int id, RoleRequestDto role)
        {
            Role updateRole = await RoleRepository.Update(id, await ValidateUpdateRole(id, role));

            return new GeneralResponseDto<RoleResponseDto>
            {
                Success = true,
                Description = "Rol actualizado con exito",
                Data = new RoleResponseDto(
                    updateRole.Id,
                    updateRole.Name,
                    updateRole.RegisterDate
                )
            };
        }

        public async Task<GeneralResponseDto<string>> Delete(int id)
        {
            await ValidateDeleteRole(id);

            await RoleRepository.Delete(id);

            return new GeneralResponseDto<string>
            {
                Success = true,
                Description = "Rol eliminado con exito",
                Data = "Rol eliminado con exito"
            };
        }

        private async Task<Role> ValidateAddRole(RoleRequestDto role)
        {
            Role newRole = new(role.Name);

            if ((await RoleRepository.GetByName(newRole.Name)) != null)
            {
                throw new Exception($"Ya existe un rol con el nombre {newRole.Name}");
            }

            return newRole;
        }

        private async Task<Role> ValidateUpdateRole(int id, RoleRequestDto role)
        {
            Role? currentRole = await RoleRepository.GetById(id);

            if (currentRole == null)
                throw new Exception($"El rol con id {id} no existe.");

            Role? roleByEmail = await RoleRepository.GetByName(role.Name);

            if (roleByEmail != null && currentRole.Id != roleByEmail.Id)
            {
                throw new Exception($"Ya existe un rol con el nombre {role.Name}");
            }

            currentRole.Name = role.Name;

            return currentRole;
        }

        private async Task ValidateDeleteRole(int id)
        {
            Role? currentRole = await RoleRepository.GetById(id);

            if (currentRole == null)
                throw new Exception($"El rol con id {id} no existe.");
        }
    }
}
