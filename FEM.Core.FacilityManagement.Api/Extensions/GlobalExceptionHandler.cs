using System.Net;
using FEM.Core.FacilityManagement.Application.Extensions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace FEM.Core.FacilityManagement.Api.Extensions
{
    public class GlobalExceptionHandler : IExceptionHandler
    {

        private readonly ILogger _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
        {
            httpContext.Items.TryGetValue("CallerMemberName", out var memberName);
            httpContext.Items.TryGetValue("CallerFilePath", out var filePath);
            httpContext.Items.TryGetValue("CallerLineNumber", out var lineNumber);

            ProblemDetails problemDetails = new ProblemDetails
            {
                Type = exception.GetType().Name,
                Detail = exception.Message
            };
            switch (exception)
            {
                case ConflictException:
                    problemDetails.Status = (int)HttpStatusCode.Conflict;
                    problemDetails.Title = "Data Already Exists";
                    _logger.LogError("{FilePath}: FUnction-> {MemberName}:{LineNumber} Data Already Exists. Error: {Detail}", filePath, memberName, lineNumber, exception.Message);
                    break;

                case KeyNotFoundException:
                    problemDetails.Status = (int)HttpStatusCode.NotFound;
                    problemDetails.Title = "Not Found Error";
                    _logger.LogError("{FilePath}: FUnction-> {MemberName}:{LineNumber} Data Not Found. Error: {Detail}", filePath, memberName, lineNumber, exception.Message);
                    break;

                default:
                    problemDetails.Status = (int)HttpStatusCode.InternalServerError;
                    problemDetails.Title = "Internal Server Error";
                    _logger.LogError("{FilePath}: FUnction-> {MemberName}:{LineNumber} Internal Server Error. Error: {Detail}", filePath, memberName, lineNumber, exception.Message);
                    break;
            }

            httpContext.Response.StatusCode = (int)problemDetails.Status;

            await httpContext
                .Response
                .WriteAsJsonAsync(problemDetails, cancellationToken);

            return true;
        }
    }


}

