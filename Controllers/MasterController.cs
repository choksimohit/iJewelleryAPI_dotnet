// MasterDataController.cs
using iJewelleryApi.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text.Json;

namespace iJewelleryApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MasterDataController : ControllerBase
    {
        private readonly DataAccess _dataAccess;

        public MasterDataController(DataAccess dataAccess)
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


        [HttpGet("getAllVillages")]
        public async Task<IActionResult> GetAllVillages()
        {
            return await ExecuteWithLoggingAsync("getAllVillages", "GET", null, () =>
            {
                var result = _dataAccess.GetAllVillages();
                return Helper.ToDictionaryList(result);
            });
        }

        [HttpGet("getAllItemTypes")]
        public async Task<IActionResult> GetAllItemTypes()
        {
            return await ExecuteWithLoggingAsync("getAllItemTypes", "GET", null, () =>
            {
                var result = _dataAccess.GetAllItemType();
                return Helper.ToDictionaryList(result);
            });
        }

        [HttpGet("getAllMetalTypes")]
        public async Task<IActionResult> GetAllMetalTypes()
        {
            return await ExecuteWithLoggingAsync("getAllMetalTypes", "GET", null, () =>
            {
                var result = _dataAccess.GetAllMetalType();
                return Helper.ToDictionaryList(result);
            });
        }

        [HttpGet("getAllLoanSources")]
        public async Task<IActionResult> GetAllLoanSources()
        {
            return await ExecuteWithLoggingAsync("getAllLoanSources", "GET", null, () =>
            {
                var result = _dataAccess.GetAllLoanSource();
                return Helper.ToDictionaryList(result);
            });
        }

        [HttpGet("getAllLoanSourceUpdateLogs")]
        public async Task<IActionResult> GetAllLoanSourceUpdateLogs()
        {
            return await ExecuteWithLoggingAsync("getAllLoanSourceUpdateLogs", "GET", null, () =>
            {
                var result = _dataAccess.GetAllLoanSourceUpdateLog();
                return Helper.ToDictionaryList(result);
            });
        }
    }
}
