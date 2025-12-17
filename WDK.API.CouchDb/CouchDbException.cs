using System;
using System.Net;

namespace WDK.API.CouchDb
{
    public sealed class CouchDbException : Exception
    {
        public CouchDbException(string message, HttpStatusCode statusCode, string responseBody, Exception innerException = null)
            : base(message, innerException)
        {
            StatusCode = statusCode;
            ResponseBody = responseBody;
        }

        public HttpStatusCode StatusCode { get; }
        public string ResponseBody { get; }
    }
}
