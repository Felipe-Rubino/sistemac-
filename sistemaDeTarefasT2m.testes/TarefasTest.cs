using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using sistemaDeTarefasT2m.Controllers;
using sistemaDeTarefasT2m.IService;
using sistemaDeTarefasT2m.Entity;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using sistemaDeTarefasT2m.DTO;

namespace sistemaDeTarefasT2m.Tests.Controllers
{
    public class TarefasControllerTests
    {
        private readonly Mock<ITarefasService> _mockTarefaService;
        private readonly TarefasController _controller;

        public TarefasControllerTests()
        {
            _mockTarefaService = new Mock<ITarefasService>();
            _controller = new TarefasController(_mockTarefaService.Object);
        }

        [Fact]
        public async Task GetAllTarefas_ShouldReturnTarefasList_WhenTarefasExist()
        {
            var userId = 1;
            var expectedTarefas = new List<TarefasDto>
            {
                new TarefasDto(1, "Descrição 1", DateTime.Now, null, StatusEnum.Pendente, "Teste"),
                new TarefasDto(2, "Descrição 2", DateTime.Now, null, StatusEnum.EmAndamento, "Teste2")
            };

            _mockTarefaService
                .Setup(s => s.GetAllTarefasByUserId(userId))
                .ReturnsAsync(expectedTarefas);

            var result = await _controller.GetAllTarefas(userId);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedTarefas = Assert.IsType<List<TarefasDto>>(okResult.Value);

            Assert.Equal(2, returnedTarefas.Count);
            Assert.Equal(expectedTarefas[0].Descricao, returnedTarefas[0].Descricao);
            Assert.Equal(expectedTarefas[1].Status, returnedTarefas[1].Status);
        }

        [Fact]
        public async Task GetAllTarefas_ShouldReturnEmptyList_WhenNoTarefasExist()
        {

            var userId = 1;

            _mockTarefaService
                .Setup(s => s.GetAllTarefasByUserId(userId))
                .ReturnsAsync(new List<TarefasDto>());


            var result = await _controller.GetAllTarefas(userId);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedTarefas = Assert.IsType<List<TarefasDto>>(okResult.Value);
            Assert.Empty(returnedTarefas);
        }

        [Fact]
        public async Task GetAllTarefas_ShouldReturnStatusCode500_WhenExceptionOccurs()
        {
            var userId = 1;

            _mockTarefaService
                .Setup(s => s.GetAllTarefasByUserId(userId))
                .ThrowsAsync(new Exception("Database error"));

            var result = await _controller.GetAllTarefas(userId);

            var statusCodeResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Contains("Internal server error", statusCodeResult.Value.ToString());
        }
        [Fact]
        public async Task AddTarefaAsync_ShouldReturnCreated_WhenSuccessful()
        {
            var createTarefaDto = new CreateTarefaDto(
                Descricao: "Nova Tarefa",
                Titulo: "Teste",
                DataConclusao: DateTime.Now.AddDays(1),
                userid: 1
            );

            _mockTarefaService
                .Setup(s => s.AddTarefaAsync(It.IsAny<CreateTarefaDto>()))
                .Returns(Task.CompletedTask);

            var result = await _controller.AddTarefaAsync(createTarefaDto);

            Assert.IsType<CreatedResult>(result.Result);
        }

        [Fact]
        public async Task AddTarefaAsync_ShouldReturnStatusCode500_WhenExceptionOccurs()
        {
            var createTarefaDto = new CreateTarefaDto(
                Descricao: "Tarefa com Erro",
                Titulo: "Teste2",
                DataConclusao: DateTime.Now.AddDays(1),
                userid: 2
            );

            _mockTarefaService
                .Setup(s => s.AddTarefaAsync(It.IsAny<CreateTarefaDto>()))
                .ThrowsAsync(new Exception("Database error"));

            var result = await _controller.AddTarefaAsync(createTarefaDto);

            var statusCodeResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Contains("Internal server error", statusCodeResult.Value.ToString());
        }
        [Fact]
        public async Task UpdateTarefa_ShouldReturnNoContent_WhenSuccessful()
        {
            var id = 1;
            var userid = 1;
            var updateTarefaDto = new UpdateTarefaDto
            {
                Descricao = "Tarefa Atualizada",
                DataConclusao = DateTime.Now.AddDays(2),
                Status = StatusEnum.EmAndamento
            };

            _mockTarefaService
                .Setup(s => s.UpdateTarefaAsync(userid, id, It.IsAny<UpdateTarefaDto>()))
                .Returns(Task.CompletedTask);

            var result = await _controller.UpdateTarefa(id, userid, updateTarefaDto);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task UpdateTarefa_ShouldReturnStatusCode500_WhenExceptionOccurs()
        {
            var id = 1;
            var userid = 1;
            var updateTarefaDto = new UpdateTarefaDto
            {
                Descricao = "Tarefa com Erro",
                DataConclusao = DateTime.Now.AddDays(2),
                Status = StatusEnum.Pendente
            };

            _mockTarefaService
                .Setup(s => s.UpdateTarefaAsync(userid, id, It.IsAny<UpdateTarefaDto>()))
                .ThrowsAsync(new Exception("Database error"));

            var result = await _controller.UpdateTarefa(userid, id, updateTarefaDto);

            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Contains("Erro interno", statusCodeResult.Value.ToString());
        }

        [Fact]
        public async Task UpdateTarefa_ShouldReturnNotFound_WhenTarefaNotExists()
        {
            var id = 999;
            var userid = 999;
            var updateTarefaDto = new UpdateTarefaDto
            {
                Descricao = "Tarefa Inexistente",
                DataConclusao = DateTime.Now.AddDays(2),
                Status = StatusEnum.Pendente
            };

            _mockTarefaService
                .Setup(s => s.UpdateTarefaAsync(userid, id, It.IsAny<UpdateTarefaDto>()))
                .ThrowsAsync(new Exception("Tarefa não encontrada."));

            var result = await _controller.UpdateTarefa(userid, id, updateTarefaDto);

            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Contains("Tarefa não encontrada", statusCodeResult.Value.ToString());
        }
        [Fact]
        public async Task DeleteTarefa_ShouldReturnNoContent_WhenSuccessful()
        {
            var id = 1;
            var userid = 1;
            _mockTarefaService
                .Setup(s => s.DeleteTarefaAsync(userid, id))
                .Returns(Task.CompletedTask);

            var result = await _controller.DeleteTarefa(userid, id);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteTarefa_ShouldReturnStatusCode500_WhenExceptionOccurs()
        {
            var id = 1;
            var userid = 1;
            _mockTarefaService
                .Setup(s => s.DeleteTarefaAsync(userid, id))
                .ThrowsAsync(new Exception("Database error"));

            var result = await _controller.DeleteTarefa(userid, id);

            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Contains("Erro interno", statusCodeResult.Value.ToString());
        }

        [Fact]
        public async Task DeleteTarefa_ShouldReturnNotFound_WhenTarefaNotExists()
        {
            var id = 999;
            var userid = 999;
            _mockTarefaService
                .Setup(s => s.DeleteTarefaAsync(userid, id))
                .ThrowsAsync(new Exception("Tarefa não encontrada."));

            var result = await _controller.DeleteTarefa(userid, id);

            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Contains("Tarefa não encontrada", statusCodeResult.Value.ToString());
        }
    }
}