using AutoMapper;
using dv_apicommerce.Repository;

namespace APITransactionsTest.Services
{
    public class ClienteServiceTests
    {
        private readonly Mock<IClienteRepository> _mockRepo;
        private readonly IMapper _mapper;
        private readonly ClienteService _service;

        public ClienteServiceTests()
        {
            _mockRepo = new Mock<IClienteRepository>();

            // Configuración básica de AutoMapper
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Cliente, ClienteDto>();
                cfg.CreateMap<ClienteRegisterDto, Cliente>();
                cfg.CreateMap<ClienteUpdateDto, Cliente>();
            });
            _mapper = config.CreateMapper();

            _service = new ClienteService(_mockRepo.Object, _mapper);
        }

        [Fact]
        public void GetUsers_ShouldReturnListOfClienteDto()
        {
            // Arrange
            var clientes = new List<Cliente>
            {
                new Cliente { PersonId = 1, Name = "User1", Password = "dummy-pass1" },
                new Cliente { PersonId = 2, Name = "User2", Password = "dummy-pass2" }
            };
            _mockRepo.Setup(x => x.GetUsers()).Returns(clientes);

            // Act
            var result = _service.GetUsers();

            // Assert
            var okResult = Assert.IsType<Microsoft.AspNetCore.Mvc.OkObjectResult>(result);
            var returnClientes = Assert.IsType<List<ClienteDto>>(okResult.Value);
            returnClientes.Should().HaveCount(2);
        }

        [Fact]
        public void GetClient_ShouldReturnClienteDto_WhenClientExists()
        {
            // Arrange
            var cliente = new Cliente { PersonId = 1, Name = "User1", Password = "dummy-pass1" };
            _mockRepo.Setup(x => x.GetUser(1)).Returns(cliente);

            // Act
            var result = _service.GetClient(1);

            // Assert
            var okResult = Assert.IsType<Microsoft.AspNetCore.Mvc.OkObjectResult>(result);
            var returnCliente = Assert.IsType<ClienteDto>(okResult.Value);
            returnCliente.PersonId.Should().Be(1);
            returnCliente.Name.Should().Be("User1");
        }

        [Fact]
        public void GetClient_ShouldReturnNotFound_WhenClientDoesNotExist()
        {
            // Arrange
            _mockRepo.Setup(x => x.GetUser(1)).Returns((Cliente?)null);

            // Act
            var result = _service.GetClient(1);

            // Assert
            Assert.IsType<Microsoft.AspNetCore.Mvc.NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task RegisterClient_ShouldReturnCreatedAtRouteResult_WhenValid()
        {
            // Arrange
            var createDto = new ClienteRegisterDto
            {
                Name = "NewUser",
                Password = "pass123",
                Gender = "F",
                Age = 25,
                Address = "Street 123",
                Identification = "ID123",
                Phone = "123456789"
            };

            var createdCliente = new Cliente
            {
                PersonId = 1,
                Name = createDto.Name,
                Password = "hashedpass",
                Gender = createDto.Gender,
                Age = createDto.Age,
                Address = createDto.Address,
                Identification = createDto.Identification,
                Phone = createDto.Phone
            };

            _mockRepo.Setup(x => x.IsUniqueUser(createDto.Name)).Returns(true);
            _mockRepo.Setup(x => x.Register(createDto)).ReturnsAsync(createdCliente);

            // Act
            var result = await _service.RegisterClient(createDto);

            // Assert
            var createdResult = Assert.IsType<Microsoft.AspNetCore.Mvc.CreatedAtRouteResult>(result);
            var returnDto = Assert.IsType<ClienteDto>(createdResult.Value);
            returnDto.Name.Should().Be("NewUser");
        }

        [Fact]
        public async Task LoginClient_ShouldReturnOk_WhenCredentialsValid()
        {
            // Arrange
            var loginDto = new ClienteLoginDto { Name = "User1", Password = "pass123" };
            var loginResponse = new ClienteLoginResponseDto
            {
                Cliente = new ClienteRegisterDto { Name = "User1", Password = "hashedpass" },
                Token = "token123",
                Message = "User logged successfully"
            };
            _mockRepo.Setup(x => x.Login(loginDto)).ReturnsAsync(loginResponse);

            // Act
            var result = await _service.LoginClient(loginDto);

            // Assert
            var okResult = Assert.IsType<Microsoft.AspNetCore.Mvc.OkObjectResult>(result);
            var response = Assert.IsType<ClienteLoginResponseDto>(okResult.Value);
            response.Token.Should().Be("token123");
            response.Cliente!.Name.Should().Be("User1");
        }

        [Fact]
        public async Task DeleteClient_ShouldReturnNoContent_WhenClientExists()
        {
            // Arrange
            var cliente = new Cliente { PersonId = 1, Name = "User1", Password = "dummy-pass1" };
            _mockRepo.Setup(x => x.GetUser(1)).Returns(cliente);
            _mockRepo.Setup(x => x.Delete(1)).Returns(Task.CompletedTask);

            // Act
            var result = await _service.DeleteClient(1);

            // Assert
            Assert.IsType<Microsoft.AspNetCore.Mvc.NoContentResult>(result);
        }

        [Fact]
        public async Task UpdateClient_ShouldReturnOk_WhenClientExists()
        {
            // Arrange
            var updateDto = new ClienteUpdateDto
            {
                PersonId = 1,
                Name = "UpdatedUser",
                Gender = "M",
                Age = 30,
                Address = "Street Updated",
                Identification = "ID999",
                Phone = "987654321",
                Password = "newpass"
            };
            var cliente = new Cliente { PersonId = 1, Name = "User1", Password = "dummy-pass1" };

            _mockRepo.Setup(x => x.GetUser(1)).Returns(cliente);
            _mockRepo.Setup(x => x.Update(1, updateDto)).Returns(Task.CompletedTask);

            // Act
            var result = await _service.UpdateClient(1, updateDto);

            // Assert
            var okResult = Assert.IsType<Microsoft.AspNetCore.Mvc.OkObjectResult>(result);
            var returnDto = Assert.IsType<ClienteUpdateDto>(okResult.Value);
            returnDto.Name.Should().Be("UpdatedUser");
        }
    }
}


