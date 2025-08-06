using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Newtonsoft.Json.Linq;
using sistemaDeTarefasT2m.Controllers;
using sistemaDeTarefasT2m.DTO;
using sistemaDeTarefasT2m.Entity;
using sistemaDeTarefasT2m.IService;
using sistemaDeTarefasT2m.Service;

namespace sistemaDeTarefasT2m.testes
{
    public class AuthTest
    {
        private readonly Mock<IUserService> _mockUserService;
        private readonly Mock<ITokenService> _mockTokenService;
        private readonly AuthController _controller;

     public AuthTest()
     {
            _mockUserService = new Mock<IUserService>();
            _mockTokenService = new Mock<ITokenService>();
            _controller = new AuthController(_mockUserService.Object, _mockTokenService.Object);
        }

        [Fact]
        public async Task Login_ShouldReturnToken_WhenUserIsValid()
        {
            var mockUserService = new Mock<IUserService>();
            var mockTokenService = new Mock<ITokenService>();

            var loginDto = new LoginDto ( "user@email.com",  "validpassword" );

            var user = new User
            {
                Id = 1,
                Nome = "João",
                Email = loginDto.Email,
                Senha = "hashedPassword"
            };

            mockUserService
                .Setup(s => s.ValidateUserAsync(loginDto.Email, loginDto.Senha))
                .ReturnsAsync(user);

            mockTokenService
                .Setup(s => s.GenerateToken(user))
                .Returns("mocked-jwt-token");

            var controller = new AuthController(mockUserService.Object, mockTokenService.Object);

            var result = await controller.Login(loginDto);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var obj = JObject.FromObject(okResult.Value);

            Assert.Equal("mocked-jwt-token", obj["token"]?.ToString());
        }

        [Fact]
        public async Task Login_ShouldReturnUnauthorized_WhenCredentialsAreInvalid()
        {
            var loginDto = new LoginDto("invalid@email.com", "wrongpassword");

            _mockUserService
                .Setup(s => s.ValidateUserAsync(loginDto.Email, loginDto.Senha))
                .ReturnsAsync((User)null);

            var result = await _controller.Login(loginDto);

            var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result);
            Assert.Equal("Credenciais inválidas", unauthorizedResult.Value);
        }
    }
}