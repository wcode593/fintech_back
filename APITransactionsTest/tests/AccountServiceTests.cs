using APITransactions.Application.DTOs.Account;
using APITransactions.Domain.Entities;
using APITransactions.Infrastructure.Repositories.IRepository;
using AutoMapper;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace APITransactionsTest
{
    public class AccountServiceTests
    {
        private readonly Mock<IAccountRepository> _accountRepoMock;
        private readonly IMapper _mapper;
        private readonly AccountService _service;

        public AccountServiceTests()
        {
            _accountRepoMock = new Mock<IAccountRepository>();

            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Account, AccountResponseDtos>();
                cfg.CreateMap<CreateAccountDto, Account>()
                    .ForMember(dest => dest.Balance, opt => opt.MapFrom(src => 200M)); // asigna balance por default
                cfg.CreateMap<UpdateAccountDto, Account>();
            });
            _mapper = config.CreateMapper();

            _service = new AccountService(_accountRepoMock.Object, _mapper);
        }

        [Fact]
        public void GetAccounts_ShouldReturnOkResult_WithAccountsList()
        {
            var accounts = new List<Account>
            {
                new Account { AccountId = 1, AccountNumber = "123", Balance = 1000, AccountType = AccountType.Ahorros },
                new Account { AccountId = 2, AccountNumber = "456", Balance = 500, AccountType = AccountType.Corriente }
            };
            _accountRepoMock.Setup(r => r.GetAccounts()).Returns(accounts);

            var result = _service.GetAccounts() as OkObjectResult;

            result.Should().NotBeNull();
            var value = result!.Value as List<AccountResponseDtos>;
            value.Should().HaveCount(2);
            value![0].AccountNumber.Should().Be("123");
            value[1].Balance.Should().Be(500);
        }

        [Fact]
        public void GetAccount_ShouldReturnNotFound_WhenAccountDoesNotExist()
        {
            _accountRepoMock.Setup(r => r.GetAccount(It.IsAny<int>())).Returns((Account?)null);

            var result = _service.GetAccount(99);

            result.Should().BeOfType<NotFoundObjectResult>();
        }

        [Fact]
        public void CreateAccount_ShouldReturnCreated_WhenAccountIsValid()
        {
            var dto = new CreateAccountDto { AccountNumber = "789", AccountType = AccountType.Ahorros, ClienteId = 1 };
            _accountRepoMock.Setup(r => r.CreateAccount(It.IsAny<Account>())).Returns(true);

            var result = _service.CreateAccount(dto) as CreatedAtRouteResult;

            result.Should().NotBeNull();
            var value = result!.Value as AccountResponseDtos;
            value!.AccountNumber.Should().Be("789");
            value.Balance.Should().Be(200M); // coincide con el mapping
        }

        [Fact]
        public void UpdateAccount_ShouldReturnNoContent_WhenUpdateSucceeds()
        {
            var existingAccount = new Account { AccountId = 1, AccountNumber = "123", Balance = 500M, AccountType = AccountType.Ahorros };
            _accountRepoMock.Setup(r => r.GetAccount(1)).Returns(existingAccount);
            _accountRepoMock.Setup(r => r.UpdateAccount(It.IsAny<Account>())).Returns(true);

            var dto = new UpdateAccountDto { AccountNumber = "1234", AccountType = AccountType.Corriente };

            var result = _service.UpdateAccount(1, dto);

            result.Should().BeOfType<NoContentResult>();
            existingAccount.Balance.Should().Be(500M);
            existingAccount.AccountType.Should().Be(AccountType.Corriente);
        }

        [Fact]
        public void DeleteAccount_ShouldReturnNoContent_WhenAccountExists()
        {
            var account = new Account { AccountId = 1, AccountNumber = "123", Balance = 100, AccountType = AccountType.Ahorros };
            _accountRepoMock.Setup(r => r.GetAccount(1)).Returns(account);

            var result = _service.DeleteAccount(1);

            result.Should().BeOfType<NoContentResult>();
            _accountRepoMock.Verify(r => r.DeleteAccount(account), Times.Once);
        }
    }
}

