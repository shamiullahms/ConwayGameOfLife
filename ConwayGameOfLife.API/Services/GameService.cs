using ConwayGameOfLife.API.Data;
using ConwayGameOfLife.API.Models;
using System.Text.Json;

namespace ConwayGameOfLife.API.Services;

public class GameService : IGameService
{
    private readonly GameDbContext _db;
    private const int MIN_STEPS = 1;
    private const int MIN_MAX_ATTEMPTS = 1;

    public GameService(GameDbContext db)
    {
        _db = db;
    }

    // 1. Upload board
    public async Task<UploadBoardResponse> UploadBoardAsync(UploadBoardRequest request)
    {
        ValidateState(request.State);

        var id = Guid.NewGuid();
        var entity = new BoardEntity
        {
            Id = id,
            StateJson = JsonSerializer.Serialize(request.State),
            Rows = request.State.Length,
            Columns = request.State[0].Length,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        _db.Boards.Add(entity);
        await _db.SaveChangesAsync();

        return new UploadBoardResponse(id);
    }

    // Get current state
    public async Task<BoardStateResponse> GetCurrentStateAsync(Guid boardId)
    {
        var entity = await GetBoardOrThrowAsync(boardId);
        var state = DeserializeState(entity.StateJson);
        return new BoardStateResponse(entity.Id, state, entity.Rows, entity.Columns);
    }

    // 2. Get next state
    public async Task<BoardStateResponse> GetNextStateAsync(Guid boardId)
    {
        var entity = await GetBoardOrThrowAsync(boardId);
        var current = DeserializeState(entity.StateJson);
        var next = ComputeNextGeneration(current);

        entity.StateJson = JsonSerializer.Serialize(next);
        entity.UpdatedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return new BoardStateResponse(entity.Id, next, entity.Rows, entity.Columns);
    }

    // 3. Advance X steps
    public async Task<BoardStateResponse> AdvanceStepsAsync(Guid boardId, int steps)
    {
        if (steps < MIN_STEPS)
            throw new ArgumentException($"Steps must be at least {MIN_STEPS}.");

        var entity = await GetBoardOrThrowAsync(boardId);
        var state = DeserializeState(entity.StateJson);

        for (int i = 0; i < steps; i++)
        {
            state = ComputeNextGeneration(state);
        }

        entity.StateJson = JsonSerializer.Serialize(state);
        entity.UpdatedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return new BoardStateResponse(entity.Id, state, entity.Rows, entity.Columns);
    }

    // 4. Final state with maxAttempts
    public async Task<FinalStateResponse> GetFinalStateAsync(Guid boardId, int maxAttempts)
    {
        if (maxAttempts < MIN_MAX_ATTEMPTS)
            throw new ArgumentException($"maxAttempts must be at least {MIN_MAX_ATTEMPTS}.");

        var entity = await GetBoardOrThrowAsync(boardId);
        var state = DeserializeState(entity.StateJson);

        // Track seen states to detect still lives / oscillators.
        var seenHashes = new HashSet<int>();
        seenHashes.Add(ComputeHash(state));

        int generations = 0;

        for (int i = 0; i < maxAttempts; i++)
        {
            var next = ComputeNextGeneration(state);
            generations++;
            int hash = ComputeHash(next);

            if (seenHashes.Contains(hash))
            {
                entity.StateJson = JsonSerializer.Serialize(next);
                entity.UpdatedAtUtc = DateTime.UtcNow;
                await _db.SaveChangesAsync();

                string conclusion = StatesEqual(state, next)
                    ? "Stable (still life or all dead)"
                    : "Oscillating (periodic cycle detected)";

                return new FinalStateResponse(entity.Id, next, entity.Rows, entity.Columns,
                    conclusion, generations);
            }

            seenHashes.Add(hash);
            state = next;
        }

        // Did not converge within maxAttempts
        throw new InvalidOperationException(
            $"Board did not reach a final state after {maxAttempts} generations.");
    }

    /// <summary>
    /// Computes next generation using Conway's Game of Life rules:
    /// - Survival: 2-3 live neighbors
    /// - Birth: exactly 3 live neighbors
    /// - Death: under/overpopulation
    /// </summary>
    public static int[][] ComputeNextGeneration(int[][] current)
    {
        int rows = current.Length;
        int cols = current[0].Length;
        var next = new int[rows][];

        for (int r = 0; r < rows; r++)
        {
            next[r] = new int[cols];
            for (int c = 0; c < cols; c++)
            {
                int liveNeighbors = CountLiveNeighbors(current, r, c, rows, cols);
                bool alive = current[r][c] == 1;

                if (alive && (liveNeighbors == 2 || liveNeighbors == 3))    //Survival
                    next[r][c] = 1;
                else if (!alive && liveNeighbors == 3)                      //Birth
                    next[r][c] = 1;
                else
                    next[r][c] = 0;
            }
        }

        return next;
    }

    public static int CountLiveNeighbors(int[][] board, int row, int col, int rows, int cols)
    {
        int count = 0;
        for (int dr = -1; dr <= 1; dr++)
        {
            for (int dc = -1; dc <= 1; dc++)
            {
                if (dr == 0 && dc == 0) continue;
                int nr = row + dr;
                int nc = col + dc;
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && board[nr][nc] == 1)
                    count++;
            }
        }
        return count;
    }

    // ── Helpers ──

    private async Task<BoardEntity> GetBoardOrThrowAsync(Guid boardId)
    {
        var entity = await _db.Boards.FindAsync(boardId);
        if (entity is null)
            throw new KeyNotFoundException($"Board with ID {boardId} not found.");
        return entity;
    }

    private static int[][] DeserializeState(string json)
    {
        return JsonSerializer.Deserialize<int[][]>(json)
            ?? throw new InvalidOperationException("Failed to deserialize board state.");
    }

    private static void ValidateState(int[][] state)
    {
        if (state is null || state.Length == 0)
            throw new ArgumentException("Board state cannot be null or empty.");

        int cols = state[0].Length;
        if (cols == 0)
            throw new ArgumentException("Board must have at least one column.");

        foreach (var row in state)
        {
            if (row.Length != cols)
                throw new ArgumentException("All rows must have the same number of columns.");
            foreach (var cell in row)
            {
                if (cell != 0 && cell != 1)
                    throw new ArgumentException("Cell values must be 0 (dead) or 1 (alive).");
            }
        }
    }
    private static int ComputeHash(int[][] state)
    {
        unchecked
        {
            int hash = 17;
            foreach (var row in state)
                foreach (int cell in row)
                    hash = hash * 31 + cell;
            return hash;
        }
    }

    private static bool StatesEqual(int[][] a, int[][] b)
    {
        if (a.Length != b.Length) return false;
        for (int r = 0; r < a.Length; r++)
        {
            if (a[r].Length != b[r].Length) return false;
            for (int c = 0; c < a[r].Length; c++)
            {
                if (a[r][c] != b[r][c]) return false;
            }
        }
        return true;
    }
}
