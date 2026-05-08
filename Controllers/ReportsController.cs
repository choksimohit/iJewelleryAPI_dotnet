// ReportsController.cs
using Microsoft.AspNetCore.Mvc;
using iJewelleryApi.Models;
using System.Diagnostics;
using System.Text.Json;

namespace iJewelleryApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly DataAccess _dataAccess;

        public ReportsController(DataAccess dataAccess)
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

        [HttpGet("getInterestEarned")]
        public async Task<IActionResult> GetInterestEarned()
        {
            return await ExecuteWithLoggingAsync("getInterestEarned", "GET", null, () =>
            {
                var dt = _dataAccess.GetInterestEarned();
                return Helper.ToDictionaryList(dt);
            });
        }

        [HttpGet("getDailyTransaction")]
        public async Task<IActionResult> GetDailyTransaction()
        {
            return await ExecuteWithLoggingAsync("getDailyTransaction", "GET", null, () =>
            {
                var ds = _dataAccess.GetDailyTransaction();
                return Helper.ToDictionaryList(ds.Tables[0]);
            });
        }

        [HttpGet("getLoanTransactions")]
        public async Task<IActionResult> GetLoanTransactions(long loanNumber)
        {
            return await ExecuteWithLoggingAsync("getLoanTransactions", "GET", new { loanNumber }, () =>
            {
                var dt = _dataAccess.GetLoanTransactions(loanNumber);
                return Helper.ToDictionaryList(dt);
            });
        }

        [HttpGet("getLoanSourceWiseAmountTotal")]
        public async Task<IActionResult> GetLoanSourceWiseAmountTotal()
        {
            return await ExecuteWithLoggingAsync("getLoanSourceWiseAmountTotal", "GET", null, () =>
            {
                var dt = _dataAccess.Get_LoanSourceWiseAmountTotal();
                return Helper.ToDictionaryList(dt);
            });
        }

    }
}
