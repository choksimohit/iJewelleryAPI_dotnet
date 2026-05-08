// AuthController.cs
using Microsoft.AspNetCore.Mvc;
using iJewelleryApi.Models;
using System.Diagnostics;
using System.Text.Json;

namespace iJewelleryApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly DataAccess _dataAccess;

        public AuthController(DataAccess dataAccess)
        {
            _dataAccess = dataAccess;
        }
        private async Task<IActionResult> ExecuteWithLoggingAsync<T>(string url, string method, object request, Func<T> action)
        {
            Stopwatch sw = Stopwatch.StartNew();
            string responseJson = "";
            try
            {
                var result = action.Invoke();
                responseJson = JsonSerializer.Serialize(result);

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _dataAccess.LogApiCallToDb(
                    method: method,
                    url: url,
                    requestBody: JsonSerializer.Serialize(request),
                    responseBody: ex.Message,
                    statusCode: 500,
                    executionTimeMs: sw.ElapsedMilliseconds,
                    userAgent: Request.Headers["User-Agent"].ToString(),
                    clientIP: HttpContext.Connection.RemoteIpAddress?.ToString(),
                    exception: ex.ToString()
                );
                return StatusCode(500, "An error occurred.");
            }
            finally
            {
                sw.Stop();
                if (!string.IsNullOrEmpty(responseJson))
                {
                    await _dataAccess.LogApiCallToDb(
                        method: method,
                        url: url,
                        requestBody: JsonSerializer.Serialize(request),
                        responseBody: responseJson,
                        statusCode: 200,
                        executionTimeMs: sw.ElapsedMilliseconds,
                        userAgent: Request.Headers["User-Agent"].ToString(),
                        clientIP: HttpContext.Connection.RemoteIpAddress?.ToString(),
                        exception: "Success."
                    );
                }
            }
        }


        [HttpGet("getUserAuthenticationAll")]
        public async Task<IActionResult> GetUserAuthenticationAll(string pageURL, string UserId)
        {
            return await ExecuteWithLoggingAsync("getUserAuthenticationAll", "GET", new { pageURL, UserId }, () =>
            {
                var result = _dataAccess.GetUserAuthenticationAll(pageURL, UserId);
                return Helper.ToDictionaryList(result);
            });
        }
    }
}
