using ConwayGameOfLife.API.Services;
using Xunit;

namespace ConwayGameOfLife.Tests;

public class GameEngineTests
{
    #region
    [Fact]
    public void SingleCellDead_StaysDead()
    {
        int[][] board = [[0]];

        var next = GameService.ComputeNextGeneration(board);

        Assert.Single(next);
        Assert.Single(next[0]);
        Assert.Equal(0, next[0][0]);
    }

    [Fact]
    public void AllOnesDiesFromOverpopulation()
    {
        int[][] board =
        [
        [1,1,1],
        [1,1,1],
        [1,1,1]
        ];

        int[][] expectedGen1 =
        [
        [1,0,1],
        [0,0,0],
        [1,0,1]
        ];

        int[][] expectedGen2 =
        [
        [0,0,0],
        [0,0,0],
        [0,0,0]
        ];
        var gen2 = GameService.ComputeNextGeneration(board);
        gen2 = GameService.ComputeNextGeneration(gen2);

        AssertBoardsEqual(expectedGen2, gen2);
    }

    [Fact]
    public void LoneCell_DiesFromIsolation()
    {
        int[][] board =
        [
            [0,0,0],
            [0,1,0],
            [0,0,0]
        ];

        int[][] expected =
        [
            [0,0,0],
            [0,0,0],
            [0,0,0]
        ];

        var next = GameService.ComputeNextGeneration(board);
        AssertBoardsEqual(expected, next);
    }

    [Fact]
    public void EdgeCells_BehaveCorrectly()
    {
        int[][] board =
        [
            [1,0],
            [0,0]
        ];

        int[][] expected =
        [
            [0,0],
            [0,0]
        ];

        var next = GameService.ComputeNextGeneration(board);
        AssertBoardsEqual(expected, next);
    }
    #endregion

    [Fact]
    public void AllDead_StaysDead()
    {
        int[][] board =
        [
            [0,0,0],
            [0,0,0],
            [0,0,0]
        ];

        var next = GameService.ComputeNextGeneration(board);

        Assert.Equal(board.Length, next.Length);
        Assert.All(next, row => Assert.All(row, cell => Assert.Equal(0, cell)));
    }

    [Fact]
    public void Block_IsStillLife()
    {
        int[][] block =
        [
            [0,0,0,0],
            [0,1,1,0],
            [0,1,1,0],
            [0,0,0,0]
        ];

        var next = GameService.ComputeNextGeneration(block);

        AssertBoardsEqual(block, next);
    }

    [Fact]
    public void Block_IsStillLifeBeeHive()
    {
        int[][] block =
        [
            [0,1,1,0],
            [1,0,0,1],
            [0,1,1,0]
        ];

        var next = GameService.ComputeNextGeneration(block);

        AssertBoardsEqual(block, next);
    }

    [Fact]
    public void Blinker_Oscillates_Period2()
    {
        int[][] gen0 =
        [
            [0,0,0],
            [1,1,1],
            [0,0,0]
        ];

        int[][] gen1Expected =
        [
            [0,1,0],
            [0,1,0],
            [0,1,0]
        ];

        var gen1 = GameService.ComputeNextGeneration(gen0);
        AssertBoardsEqual(gen1Expected, gen1);

        var gen2 = GameService.ComputeNextGeneration(gen1);
        AssertBoardsEqual(gen0, gen2);
    }

    [Fact]
    public void Blinker_Oscillates_TrafficLigths()
    {
        int[][] gen0 =
        [
            [0,0,0,0,1,0,0,0,0],
            [0,0,0,0,1,0,0,0,0],
            [0,0,0,0,1,0,0,0,0],
            [0,0,0,0,0,0,0,0,0],
            [1,1,1,0,0,0,1,1,1],
            [0,0,0,0,0,0,0,0,0],
            [0,0,0,0,1,0,0,0,0],
            [0,0,0,0,1,0,0,0,0],
            [0,0,0,0,1,0,0,0,0],
        ];

        int[][] gen1Expected =
        [
            [0,0,0,0,0,0,0,0,0],
            [0,0,0,1,1,1,0,0,0],
            [0,0,0,0,0,0,0,0,0],
            [0,1,0,0,0,0,0,1,0],
            [0,1,0,0,0,0,0,1,0],
            [0,1,0,0,0,0,0,1,0],
            [0,0,0,0,0,0,0,0,0],
            [0,0,0,1,1,1,0,0,0],
            [0,0,0,0,0,0,0,0,0],
        ];

        var gen1 = GameService.ComputeNextGeneration(gen0);
        AssertBoardsEqual(gen1Expected, gen1);

        var gen2 = GameService.ComputeNextGeneration(gen1);
        AssertBoardsEqual(gen0, gen2);
    }

    [Fact]
    public void Glider_Moves_OneStep()
    {
        int[][] glider =
        [
            [0,1,0,0],
            [0,0,1,0],
            [1,1,1,0],
            [0,0,0,0]
        ];

        int[][] expectedGen1 =
        [
            [0,0,0,0],
            [1,0,1,0],
            [0,1,1,0],
            [0,1,0,0]
        ];

        int[][] expectedGen4 =
        [
            [0,0,0,0],
            [0,0,1,0],
            [0,0,0,1],
            [0,1,1,1]
        ];

        var gen1 = GameService.ComputeNextGeneration(glider);

        AssertBoardsEqual(expectedGen1, gen1);

        var gen2 = GameService.ComputeNextGeneration(gen1);
        var gen3 = GameService.ComputeNextGeneration(gen2);
        var gen4 = GameService.ComputeNextGeneration(gen3);

        AssertBoardsEqual(expectedGen4, gen4);
        var gen5 = GameService.ComputeNextGeneration(gen4);
        var gen6 = GameService.ComputeNextGeneration(gen5);
        var gen7 = GameService.ComputeNextGeneration(gen6);
        var gen8 = GameService.ComputeNextGeneration(gen7);

    }

    private static void AssertBoardsEqual(int[][] expected, int[][] actual)
    {
        Assert.Equal(expected.Length, actual.Length);
        for (int r = 0; r < expected.Length; r++)
        {
            Assert.Equal(expected[r].Length, actual[r].Length);
            for (int c = 0; c < expected[r].Length; c++)
            {
                Assert.Equal(expected[r][c], actual[r][c]);
            }
        }
    }
}
