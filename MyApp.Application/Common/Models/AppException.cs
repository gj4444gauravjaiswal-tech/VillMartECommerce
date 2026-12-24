namespace MyApp.Application.Common.Models
{
    public class AppException : Exception
    {
        public int StatusCode { get; }
        public List<string>? Errors { get; }

        public AppException(string message, int statusCode = 400, List<string>? errors = null)
            : base(message)
        {
            StatusCode = statusCode;
            Errors = errors ?? new List<string> { message };
        }
    }
}
