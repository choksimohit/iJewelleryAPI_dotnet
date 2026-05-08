using iJewelleryApi;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Diagnostics;
using System.Text.Json;

namespace iJewelleryApi.Models
{
    public static class Helper
    {
        public static List<Dictionary<string, object>> ToDictionaryList(DataTable table)
        {
            var list = new List<Dictionary<string, object>>();
            if (table == null || table.Rows.Count == 0)
                return list;

            foreach (DataRow row in table.Rows)
            {
                var dict = new Dictionary<string, object>();
                foreach (DataColumn col in table.Columns)
                {
                    dict[col.ColumnName] = row[col];
                }
                list.Add(dict);
            }

            return list;
        }

        public static async Task<IActionResult> ExecuteWithLoggingAsync<T>(
            ControllerBase controller,
        string url,
            string method,
            object request,
            Func<T> action,
            DataAccess dataAccess)
        {
            Stopwatch sw = Stopwatch.StartNew();
            string responseJson = "";

           

            try
            {
                var result = action.Invoke();
                responseJson = JsonSerializer.Serialize(result);

                return controller.Ok(result);
            }
            catch (Exception ex)
            {
                await dataAccess.LogApiCallToDb(
                    method: method,
                    url: url,
                    requestBody: JsonSerializer.Serialize(request),
                    responseBody: ex.Message,
                    statusCode: 500,
                    executionTimeMs: sw.ElapsedMilliseconds,
                    userAgent: controller.Request.Headers["User-Agent"].ToString(),
                    clientIP: controller.HttpContext.Connection.RemoteIpAddress?.ToString(),
                    exception: ex.ToString()
                );

                return controller.StatusCode(500, "An error occurred.");
            }
            finally
            {
                sw.Stop();
                if (!string.IsNullOrEmpty(responseJson))
                {
                    await dataAccess.LogApiCallToDb(
                        method: method,
                        url: url,
                        requestBody: JsonSerializer.Serialize(request),
                        responseBody: responseJson,
                        statusCode: 200,
                        executionTimeMs: sw.ElapsedMilliseconds,
                        userAgent: controller.Request.Headers["User-Agent"].ToString(),
                        clientIP: controller.HttpContext.Connection.RemoteIpAddress?.ToString(),
                        exception: "Success."
                    );
                }
            }
        }

    }

}