using ClassLibrary1;
using CoreApplication.Enums;
using Microsoft.Extensions.Localization;
using resourses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.wrapers
{
    public class Response<T>
    {
        private readonly IStringLocalizer<SharedResource> localizer;
        public bool Succeeded { get; set; }
        public string Message { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
        public T Data { get; set; }
        public HttpStatuses StatusCode { get; set; }
        public Response()
        {
        }
        public Response(IStringLocalizer<SharedResource> _localizer)
        {
            localizer = _localizer;
        }
        private Response(string Errormessage)
        {
            Succeeded = false;
            StatusCode = Errormessage == SharedResourceMessages.ErrorMsg ? HttpStatuses.Status500InternalServerError : HttpStatuses.Status401Unauthorized;
            Errors = new List<string> { Errormessage };
        }
        public Response(T data, HttpStatuses statusCode, string message = null)
        {
            Succeeded = true;
            StatusCode = statusCode;
            Message = message;
            Data = data;
        }
        public Response(HttpStatuses statusCode, string errorMessage)
        {
            Succeeded = false;
            StatusCode = statusCode;
            bool isDevelopment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development";

            if (!isDevelopment && StatusCode == HttpStatuses.Status500InternalServerError)
            {
                Errors = new List<string> { SharedResourceMessages.unExpectedError };
            }
            else
            {
                Errors = new List<string> { errorMessage };
            }
        }


        public static implicit operator Response<T>(string ErrorMessage)
        {
            return new Response<T>(ErrorMessage);
        }
    }
}
