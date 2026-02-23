using ConwayGameOfLife.API.Data;
using ConwayGameOfLife.API.Models;
using ConwayGameOfLife.API.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ConwayGameOfLife.Tests;

public class GameServiceFinalStateTests : IDisposable
{
    private readonly GameDbContext _db;
    private readonly GameService _service;

    public GameServiceFinalStateTests()
    {
        var options = new DbContextOptionsBuilder<GameDbContext>()
            .UseInMemoryDatabase($"GameOfLifeTests_{Guid.NewGuid()}")
            .Options;

        _db = new GameDbContext(options);
        _service = new GameService(_db);
    }

    public void Dispose() => _db.Dispose();

    [Fact]
    public async Task GetState_NonExistentId_ThrowsKeyNotFoundException()
    {
        // Arrange
        var fakeId = Guid.NewGuid();
        var expectedMessage = $"Board with ID {fakeId} not found.";

        // Act & Assert
        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _service.GetCurrentStateAsync(fakeId));

        Assert.Equal(expectedMessage, exception.Message);
    }

    [Fact]
    public async Task FinalState_Block_ReturnsStable()
    {
        int[][] block =
        [
            [0,0,0,0],
            [0,1,1,0],
            [0,1,1,0],
            [0,0,0,0]
        ];

        var upload = await _service.UploadBoardAsync(new UploadBoardRequest(block));

        var result = await _service.GetFinalStateAsync(upload.Id, maxAttempts: 50);

        Assert.Contains("Stable", result.Conclusion);
        Assert.True(result.GenerationsComputed >= 1);
    }

    [Fact]
    public async Task FinalState_Blinker_ReturnsOscillating()
    {
        int[][] blinker =
        [
            [0,0,0],
            [1,1,1],
            [0,0,0]
        ];

        var upload = await _service.UploadBoardAsync(new UploadBoardRequest(blinker));

        var result = await _service.GetFinalStateAsync(upload.Id, maxAttempts: 50);

        Assert.Contains("Oscillating", result.Conclusion);
    }

    [Fact]
    public async Task FinalState_Glider_WithSmallMaxAttempts_Throws()
    {
        int[][] glider =
        [
            [0,1,0,0,0],
            [0,0,1,0,0],
            [1,1,1,0,0],
            [0,0,0,0,0],
            [0,0,0,0,0]
        ];

        var upload = await _service.UploadBoardAsync(new UploadBoardRequest(glider));

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.GetFinalStateAsync(upload.Id, maxAttempts: 5));
    }
    [Fact]
    public async Task FinalState_Glider_WithSufficientAttempts_ReturnsStable()
    {
        int[][] glider =
        [
            [0,1,0,0,0],
            [0,0,1,0,0],
            [1,1,1,0,0],
            [0,0,0,0,0],
            [0,0,0,0,0]
        ];

        var upload = await _service.UploadBoardAsync(new UploadBoardRequest(glider));

        var result = await _service.GetFinalStateAsync(upload.Id, maxAttempts: 50);
        Assert.Contains("Stable", result.Conclusion);
    }
}
