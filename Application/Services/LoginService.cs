using Application.DTOs.Request;
using Application.DTOs.Response;
using Application.Services.Interfaces;
using Domain.Entities;
using Global;
using Infraestructure.Repositories;
using Infraestructure.Repositories.Interfaces;
using System.Text.Json;

namespace Application.Services
{
    public class LoginService : ILoginService
    {
        public readonly IUserRepository UserRepository;
        public readonly ILogActionsRepository LogActionsRepository;

        public LoginService(IUserRepository userRepository, ILogActionsRepository logActionsRepository)
        {
            UserRepository = userRepository;
            LogActionsRepository = logActionsRepository;
        }

        public async Task<GeneralResponseDto<UserResponseDto>> Authenticate(LoginRequestDto loginProperties)
        {
            User? userByEmail = await UserRepository.GetByEmail(loginProperties.Email);

            if (userByEmail == null)
                throw new Exception($"No se encontró un usuario con el correo electrónico {loginProperties.Email}");

            if (userByEmail.ChangePasswordRequired)
                throw new Exception($"El usuario con el correo electrónico {loginProperties.Email} debe cambiar la contrseña");

            Functions globalFunctions = new Functions();

            if (string.IsNullOrEmpty(userByEmail.Password) || !globalFunctions.VerifyPassword(userByEmail, userByEmail.Password, loginProperties.Password))
                throw new Exception("Los datos de inicio de sesión son incorrectos");

            await LogActionsRepository.Add(new LogActions("Login", "Authenticate", $"Inicia sesión el usuario con correo electrónico {loginProperties.Email}"));

            return new GeneralResponseDto<UserResponseDto>
            {
                Success = true,
                Description = "Inicio de sesión exitoso",
                Data = new UserResponseDto(userByEmail.Id, userByEmail.FirstName, userByEmail.LastName, userByEmail.Email, userByEmail.ChangePasswordRequired, userByEmail.RegisterDate, userByEmail.Role?.Id, userByEmail.Role?.Name, userByEmail.Role?.RegisterDate)
            };
        }

        public async Task<GeneralResponseDto<string>> HashearPassword(LoginRequestDto loginProperties)
        {
            User? userByEmail = await UserRepository.GetByEmail(loginProperties.Email);

            if (userByEmail == null)
                throw new Exception($"No se encontró un usuario con el correo electrónico {loginProperties.Email}");

            Functions globalFunctions = new Functions();

            return new GeneralResponseDto<string>
            {
                Success = true,
                Description = "Inicio de sesión exitoso",
                Data = globalFunctions.HashPassword(userByEmail, loginProperties.Password)
            };
        }
    }
}
