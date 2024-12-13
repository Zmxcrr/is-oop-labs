using Lab5.Application.Abstractions.Repositories;
using Lab5.Application.Accounts;
using Lab5.Application.Contracts.Accounts;
using Lab5.Application.Contracts.Operations;
using Lab5.Application.Models.Accounts;
using Lab5.Application.Models.MoneyModel;
using Lab5.Application.Models.Users;
using Lab5.Application.Operations;
using Lab5.Application.Users;
using NSubstitute;
using Xunit;

namespace Lab5.Tests;

public class BankAccountTests
{
    private readonly User.Normal _user;
    private readonly IBalanceRepository _balanceRepository;
    private readonly NormalUserService _normalUserService;

    public BankAccountTests()
    {
        var code = new PinCode(0000);
        var account = new Account(0, code);
        _user = new User.Normal(account);

        IAccountRepository accountRepository = Substitute.For<IAccountRepository>();
        _balanceRepository = Substitute.For<IBalanceRepository>();
        IOperationRepository operationRepository = Substitute.For<IOperationRepository>();

        IAccountService accountService = new AccountService(accountRepository, _balanceRepository);
        IOperationService operationService = new OperationService(operationRepository);
        var currentUserService = new CurrentUserService
        {
            User = _user,
        };

        _normalUserService = new NormalUserService(currentUserService, accountService, operationService);
    }

    [Fact]
    public void Withdraw_WhenBalanceIsSufficient_ShouldUpdateBalanceCorrectly()
    {
        var balance = new Money(100);
        var withdraw = new Money(50);
        MoneyOperationResult expectedResult = new MoneyOperationResult.Success();

        SetUpBalanceRepository(balance);

        MoneyOperationResult result = _normalUserService.Withdraw(withdraw);

        Assert.Equal(expectedResult, result);
        _balanceRepository.Received(1).SetBalanceAsync(_user.Account.Id, balance);
    }

    [Fact]
    public void Withdraw_WhenBalanceIsInsufficient_ShouldThrowException()
    {
        var balance = new Money(100);
        var withdraw = new Money(200);
        MoneyOperationResult expectedResult = new MoneyOperationResult.NotEnoughMoney(balance);

        SetUpBalanceRepository(balance);

        MoneyOperationResult result = _normalUserService.Withdraw(withdraw);

        Assert.Equal(expectedResult, result);
        _balanceRepository.DidNotReceive().SetBalanceAsync(_user.Account.Id, balance);
    }

    [Fact]
    public void Deposit_ShouldUpdateBalanceCorrectly()
    {
        var balance = new Money(100);
        var deposit = new Money(200);
        MoneyOperationResult expectedResult = new MoneyOperationResult.Success();

        SetUpBalanceRepository(balance);

        MoneyOperationResult result = _normalUserService.Deposit(deposit);

        Assert.Equal(expectedResult, result);
        _balanceRepository.Received(1).SetBalanceAsync(_user.Account.Id, balance);
    }

    private void SetUpBalanceRepository(Money balance)
    {
        _balanceRepository.FindBalanceByAccountIdAsync(_user.Account.Id).Returns(balance);
        _balanceRepository.SetBalanceAsync(default, balance).ReturnsForAnyArgs(true);
    }
}