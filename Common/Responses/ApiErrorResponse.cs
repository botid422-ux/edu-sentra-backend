namespace SchoolManagement.Common.Responses
{
    public class ApiErrorResponse
    {
        public bool Success { get; set; } = false;
        public string Message { get; set; } = string.Empty;
        public List<string> Errors { get; set; } = new();
        public int StatusCode { get; set; }
        public string? TraceId { get; set; }
        public DateTime Timestamp { get; set; } = DateAndTime.NP;

        public ApiErrorResponse(int statusCode, string message, IEnumerable<string>? errors = null, string? traceId = null)
        {
            StatusCode = statusCode;
            Message = message;
            Errors = errors?.ToList() ?? new List<string>();
            TraceId = traceId;
        }
    }
}