namespace CareerFlow.Utilities
{
    public class ApiException : Exception
    {
        public int ErrorCode { get; set; }

        public ApiException() : base() { }

        public ApiException(string message) : base(message) { }

        public ApiException(string message, int errorCode) : base(message)
        {
            ErrorCode = errorCode;
        }
    }
}