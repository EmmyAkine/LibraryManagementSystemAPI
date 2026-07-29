namespace LibraryManagementSystemAPI.Services {
    public class Result {
        public bool IsSuccess { get; init; }
        public string SuccessMessage { get; init; } = "";
        public ErrorType? ErrorType { get; init; }
        public string ErrorMessage { get; init; } = "";
        public object? Data { get; init; }


        public static Result Success(string message = "", object? details = null) => new() {
            IsSuccess = true,
            SuccessMessage = message,
            Data = details
        };

        public static Result Failure(ErrorType errorType, string errorMsg = "", object? details = null) => new() {
            IsSuccess = false,
            ErrorType = errorType,
            ErrorMessage = errorMsg,
            Data = details
        };
    }

    public enum ErrorType {
        Validation,
        NotFound,
        Conflict,
        Unauthorized,
        Internal,
        BadRequest,
        Forbidden,
        NoContent
    }
}
