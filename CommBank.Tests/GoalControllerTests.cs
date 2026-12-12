using CommBank.Controllers;
using CommBank.Services;
using CommBank.Models;
using CommBank.Tests.Fake;
using Microsoft.AspNetCore.Mvc;

namespace CommBank.Tests;

public class GoalControllerTests
{
    private readonly FakeCollections collections;

    public GoalControllerTests()
    {
        collections = new();
    }

    [Fact]
    public async void GetAll()
    {
        // Arrange
        var goals = collections.GetGoals();
        var users = collections.GetUsers();
        IGoalsService goalsService = new FakeGoalsService(goals, goals[0]);
        IUsersService usersService = new FakeUsersService(users, users[0]);
        GoalController controller = new(goalsService, usersService);

        // Act
        var httpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext();
        controller.ControllerContext.HttpContext = httpContext;
        var result = await controller.Get();

        // Assert
        var index = 0;
        foreach (Goal goal in result)
        {
            Assert.IsAssignableFrom<Goal>(goal);
            Assert.Equal(goals[index].Id, goal.Id);
            Assert.Equal(goals[index].Name, goal.Name);
            index++;
        }
    }

    [Fact]
    public async void Get()
    {
        // Arrange
        var goals = collections.GetGoals();
        var users = collections.GetUsers();
        IGoalsService goalsService = new FakeGoalsService(goals, goals[0]);
        IUsersService usersService = new FakeUsersService(users, users[0]);
        GoalController controller = new(goalsService, usersService);

        // Act
        var httpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext();
        controller.ControllerContext.HttpContext = httpContext;
        var result = await controller.Get(goals[0].Id!);

        // Assert
        Assert.IsAssignableFrom<Goal>(result.Value);
        Assert.Equal(goals[0], result.Value);
        Assert.NotEqual(goals[1], result.Value);
    }

    [Fact]
    public async Task GetForUser()
    {
        const string ownerId = "62a29c15f4605c4c9fa7f306";
        var goals = collections.GetGoals();
        goals[0].UserId = goals[2].UserId = ownerId;
        goals[1].UserId = "62a29c15f4605c4c9fa7f307";
        goals[0].Icon = "🏡";
        var users = collections.GetUsers();
        var controller = new GoalController(
            new FakeGoalsService(goals, goals[0]),
            new FakeUsersService(users, users[0]));

        var result = await controller.GetForUser(ownerId);

        Assert.NotNull(result);
        Assert.Equal(2, result!.Count);
        Assert.All(result, item =>
        {
            var goal = Assert.IsAssignableFrom<Goal>(item);
            Assert.Equal(ownerId, goal.UserId);
        });
        Assert.Equal("🏡", Assert.Single(result, g => g.Id == goals[0].Id).Icon);
        Assert.Null(Assert.Single(result, g => g.Id == goals[2].Id).Icon);
    }

    [Fact]
    public async Task GetForUser_ReturnsEmptyListWhenNoGoalsMatch()
    {
        var goals = collections.GetGoals();
        var users = collections.GetUsers();
        var controller = new GoalController(
            new FakeGoalsService(goals, goals[0]),
            new FakeUsersService(users, users[0]));

        var result = await controller.GetForUser("62a29c15f4605c4c9fa7f308");

        Assert.NotNull(result);
        Assert.Empty(result!);
    }
}
