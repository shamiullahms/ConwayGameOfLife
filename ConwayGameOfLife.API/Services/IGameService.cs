using ConwayGameOfLife.API.Models;

namespace ConwayGameOfLife.API.Services;

public interface IGameService
{
    Task<UploadBoardResponse> UploadBoardAsync(UploadBoardRequest request);
    Task<BoardStateResponse> GetCurrentStateAsync(Guid boardId);
    Task<BoardStateResponse> GetNextStateAsync(Guid boardId);
    Task<BoardStateResponse> AdvanceStepsAsync(Guid boardId, int steps);
    Task<FinalStateResponse> GetFinalStateAsync(Guid boardId, int maxAttempts);
}
