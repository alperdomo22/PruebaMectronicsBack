using Application.DTOs.Request;
using Application.DTOs.Response;
using Application.Services.Interfaces;
using Domain.Entities;
using Global;
using Infraestructure.Repositories.Interfaces;

namespace Application.Services
{
    public class UserService : IUserService
    {
        public readonly IUserRepository UserRepository;
        public readonly IRoleRepository RoleRepository;

        public UserService(IUserRepository userRepository, IRoleRepository roleRepository)
        {
            UserRepository = userRepository;
            RoleRepository = roleRepository;
        }

        public async Task<GeneralResponseDto<UserResponseDto[]>> GetAll()
        {
            UserResponseDto[] users = (await UserRepository
                .GetAll())
                .Select(user => new UserResponseDto(
                    user.Id,
                    user.FirstName,
                    user.LastName,
                    user.Email,
                    user.ChangePasswordRequired,
                    user.RegisterDate,
                    user.Role?.Id,
                    user.Role?.Name,
                    user.Role?.RegisterDate
                ))
                .ToArray();

            return new GeneralResponseDto<UserResponseDto[]>
            {
                Success = true,
                Description = "Consulta realizada con exito",
                Data = users
            };
        }

        public async Task<GeneralResponseDto<UserResponseDto>> Add(UserRequestDto user)
        {
            User newUser = await UserRepository.Add(await ValidateAddUser(user));

            return new GeneralResponseDto<UserResponseDto>
            {
                Success = true,
                Description = "Usuario registrado con exito",
                Data = new UserResponseDto(
                    newUser.Id,
                    newUser.FirstName,
                    newUser.LastName,
                    newUser.Email,
                    newUser.ChangePasswordRequired,
                    newUser.RegisterDate,
                    newUser.Role?.Id,
                    newUser.Role?.Name,
                    newUser.Role?.RegisterDate
                )
            };
        }

        public async Task<GeneralResponseDto<UserResponseDto>> Update(int id, UserRequestDto user)
        {
            User updateUser = await UserRepository.Update(id, await ValidateUpdateUser(id, user));

            return new GeneralResponseDto<UserResponseDto>
            {
                Success = true,
                Description = "Usuario actualizado con exito",
                Data = new UserResponseDto(
                    updateUser.Id,
                    updateUser.FirstName,
                    updateUser.LastName,
                    updateUser.Email,
                    updateUser.ChangePasswordRequired,
                    updateUser.RegisterDate,
                    updateUser.Role?.Id,
                    updateUser.Role?.Name,
                    updateUser.Role?.RegisterDate
                )
            };
        }

        public async Task<GeneralResponseDto<string>> Delete(int id)
        {
            await ValidateDeleteUser(id);

            await UserRepository.Delete(id);

            return new GeneralResponseDto<string>
            {
                Success = true,
                Description = "Usuario eliminado con exito",
                Data = "Usuario eliminado con exito"
            };
        }

        public async Task<GeneralResponseDto<UserResponseDto>> UpdateNewPassword(LoginRequestDto loginProperties)
        {
            User userToChangePassword = await ValidateUpdatePasswordUser(loginProperties);

            Functions globalFunctions = new Functions();
            User updatedUser = await UserRepository.UpdateNewPassword(userToChangePassword.Id, globalFunctions.HashPassword(userToChangePassword, loginProperties.Password));

            return new GeneralResponseDto<UserResponseDto>
            {
                Success = true,
                Description = "Contraseña actualizada con exito",
                Data = new UserResponseDto(
                    updatedUser.Id,
                    updatedUser.FirstName,
                    updatedUser.LastName,
                    updatedUser.Email,
                    updatedUser.ChangePasswordRequired,
                    updatedUser.RegisterDate,
                    updatedUser.Role?.Id,
                    updatedUser.Role?.Name,
                    updatedUser.Role?.RegisterDate
                )
            };
        }

        private async Task<User> ValidateAddUser(UserRequestDto user)
        {
            User newUser = new(user.FirstName, user.LastName, user.Email, true, user.RoleId);

            if ((await UserRepository.GetByEmail(newUser.Email)) != null)
                throw new Exception($"Ya existe un usuario con el correo {newUser.Email}");

            if (user.RoleId != null && (await RoleRepository.GetById(user.RoleId.Value)) == null)
                throw new Exception($"El rol con id {user.RoleId} relacionado al usuario no existe");

            return newUser;
        }

        private async Task<User> ValidateUpdateUser(int id, UserRequestDto user)
        {
            User? currentUser = await UserRepository.GetById(id);

            if (currentUser == null)
                throw new Exception($"El usuario con id {id} no existe.");

            User? userByEmail = await UserRepository.GetByEmail(user.Email);

            if (userByEmail != null && currentUser.Id != userByEmail.Id)
                throw new Exception($"Ya existe un usuario con el correo {user.Email}");

            if (user.RoleId != null && (await RoleRepository.GetById(user.RoleId.Value)) == null)
                throw new Exception($"El rol con id {user.RoleId} relacionado al usuario no existe");

            currentUser.FirstName = user.FirstName;
            currentUser.LastName = user.LastName;
            currentUser.Email = user.Email;
            currentUser.RoleId = user.RoleId;

            return currentUser;
        }

        private async Task<User> ValidateUpdatePasswordUser(LoginRequestDto loginProperties)
        {
            User? userByEmail = await UserRepository.GetByEmail(loginProperties.Email);

            if (userByEmail == null)
                throw new Exception($"No existe un usuario con el correo {loginProperties.Email}");

            return userByEmail;
        }

        private async Task ValidateDeleteUser(int id)
        {
            User? currentUser = await UserRepository.GetById(id);

            if (currentUser == null)
                throw new Exception($"El usuario con id {id} no existe.");
        }
    }
}
