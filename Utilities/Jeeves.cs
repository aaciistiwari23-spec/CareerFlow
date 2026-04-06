namespace CareerFlow.Utilities
{
    public static class Jeeves
    {
        public static string ApiBaseUrl = "https://example-job-api-url/";
        public static string DataFileName = "CareerFlowData.json";

        public static ApiException GetApiException(string details)
        {
            return new ApiException($"API Error: {details}");
        }
    }
}