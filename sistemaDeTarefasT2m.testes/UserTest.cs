using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using sistemaDeTarefasT2m.Controllers;
using sistemaDeTarefasT2m.IService;
using sistemaDeTarefasT2m.DTO;
using System;
using System.Threading.Tasks;

namespace sistemaDeTarefasT2m.Tests.Controllers
{
    public class UserControllerTests
    {
        [Fact]
        public async Task DeleteUser_ShouldReturnNoContent_WhenSuccessful()
        {
            var mockUserService = new Mock<IUserService>();
            mockUserService
                .Setup(s => s.DeleteUserAsync(It.IsAny<int>()))
                .Returns(Task.CompletedTask);

            var controller = new UserController(mockUserService.Object);

            var result = await controller.DeleteUser(1);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteUser_ShouldReturnStatus500_WhenExceptionThrown()
        {
            var mockUserService = new Mock<IUserService>();
            mockUserService
                .Setup(s => s.DeleteUserAsync(It.IsAny<int>()))
                .ThrowsAsync(new Exception("Erro ao deletar usuário"));

            var controller = new UserController(mockUserService.Object);

            var result = await controller.DeleteUser(99);

            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal("Erro ao deletar usuário", statusResult.Value);
        }

        [Fact]
        public async Task UpdateUser_ShouldReturnNoContent_WhenSuccessful()
        {
            var mockUserService = new Mock<IUserService>();
            var userDto = new UserLoginDTO
            (
               1, 
               "Usuário Atualizado",
               "usuario@email.com",
               "32132132",
               null
            );

            mockUserService
                .Setup(s => s.UpdateUserAsync(It.IsAny<int>(), It.IsAny<UserLoginDTO>()))
                .Returns(Task.CompletedTask);

            var controller = new UserController(mockUserService.Object);

            var result = await controller.UpdateUser(1, userDto);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task UpdateUser_ShouldReturnStatus500_WhenExceptionThrown()
        {
            var mockUserService = new Mock<IUserService>();
            var userDto = new UserLoginDTO
            (
                1, 
                "Erro",
                "erro@email.com",
                "321312",
                 null
            );

            mockUserService
                .Setup(s => s.UpdateUserAsync(It.IsAny<int>(), It.IsAny<UserLoginDTO>()))
                .ThrowsAsync(new Exception("Erro ao atualizar usuário"));

            var controller = new UserController(mockUserService.Object);

            var result = await controller.UpdateUser(1, userDto);

            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
            Assert.Equal("Erro ao atualizar usuário", statusResult.Value);
        }
        [Fact]
        public async Task GetUserById_ShouldReturnUser_WhenUserExists()
        {
            var mockUserService = new Mock<IUserService>();
            var expectedUser = new UserDto
            (
                1, "Usuário Teste",
                "teste@email.com",
                null
            );

            mockUserService
                .Setup(s => s.GetUserByIdAsync(It.IsAny<int>()))
                .ReturnsAsync(expectedUser);

            var controller = new UserController(mockUserService.Object);

            var result = await controller.GetUserById(1);

            var actionResult = Assert.IsType<ActionResult<UserDto>>(result);
            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var returnedUser = Assert.IsType<UserDto>(okResult.Value);

            Assert.Equal(expectedUser.Id, returnedUser.Id);
            Assert.Equal(expectedUser.Nome, returnedUser.Nome);
            Assert.Equal(expectedUser.Email, returnedUser.Email);
        }

        [Fact]
        public async Task GetUserById_ShouldReturnNotFound_WhenUserDoesNotExist()
        {
            var mockUserService = new Mock<IUserService>();
            mockUserService
                .Setup(s => s.GetUserByIdAsync(It.IsAny<int>()))
                .ThrowsAsync(new Exception("Usuário não encontrado"));

            var controller = new UserController(mockUserService.Object);

            var result = await controller.GetUserById(99);

            var actionResult = Assert.IsType<ActionResult<UserDto>>(result); 
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(actionResult.Result); 
            Assert.Equal("Usuário não encontrado", notFoundResult.Value);
        }
        [Fact]
        public async Task GetAllUsers_ShouldReturnUsersList_WhenUsersExist()
        {
            var mockUserService = new Mock<IUserService>();
            var expectedUsers = new List<UserDto>
    {
        new UserDto(1, "User 1", "user1@email.com", null),
        new UserDto(2, "User 2", "user2@email.com", null)
    };

            mockUserService
                .Setup(s => s.GetAllUsersAsync())
                .ReturnsAsync(expectedUsers);

            var controller = new UserController(mockUserService.Object);

            var result = await controller.GetAllUsers();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedUsers = Assert.IsType<List<UserDto>>(okResult.Value);

            Assert.Equal(2, returnedUsers.Count);
            Assert.Equal(expectedUsers[0].Email, returnedUsers[0].Email);
            Assert.Equal(expectedUsers[1].Nome, returnedUsers[1].Nome);
        }

        [Fact]
        public async Task GetAllUsers_ShouldReturnStatusCode500_WhenExceptionOccurs()
        {
            var mockUserService = new Mock<IUserService>();
            mockUserService
                .Setup(s => s.GetAllUsersAsync())
                .ThrowsAsync(new Exception("Database error"));

            var controller = new UserController(mockUserService.Object);

            var result = await controller.GetAllUsers();

            var statusCodeResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Contains("Internal server error", statusCodeResult.Value.ToString());
        }
    }
}
