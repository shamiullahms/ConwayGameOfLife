namespace ConwayGameOfLife.API.Models;

// Upload a new board: State is a 2D array of 0/1.
public record UploadBoardRequest(int[][] State);

// Response with board ID
public record UploadBoardResponse(Guid Id);

// Response with current/next state
public record BoardStateResponse(Guid Id, int[][] State, int Rows, int Columns);

// Request for advancing X steps (if you want body-based version)
public record AdvanceStepsRequest(int Steps);

// Response when final state is reached
public record FinalStateResponse(Guid Id, int[][] State, int Rows, int Columns,
    string Conclusion, int GenerationsComputed);

// Standard error response
public record ErrorResponse(string Error);
