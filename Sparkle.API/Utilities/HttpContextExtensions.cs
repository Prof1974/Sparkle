namespace Sparkle.API.Utilities
{
    public static class HttpContextExtensions
    {
        public static void InsertPaginationInformationInHeader(this HttpContext httpContext, int totalNumberOfRecords)
        {
            httpContext.Response.Headers.Append("total-number-of-records", totalNumberOfRecords.ToString());
        }
    }
}
