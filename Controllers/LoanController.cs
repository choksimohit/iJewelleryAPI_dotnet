using Microsoft.AspNetCore.Mvc;
using System;
using System.Data;
using iJewelleryApi.Models;
using System.Diagnostics;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace iJewelleryApi.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class LoanController : ControllerBase
    {
        private readonly DataAccess _dataAccess;

        public LoanController(DataAccess dataAccess)
        {
            _dataAccess = dataAccess;
       
        }

        [HttpPost("insertLoan")]
        public async Task<IActionResult> InsertLoan([FromBody] InsertLoanRequest request)
        {
            return await Helper.ExecuteWithLoggingAsync(
                this,
                url: "insertLoan",
                method: "POST",
                request: request,
                action: () =>
                {
                    var result = _dataAccess.InsertLoan(
                        request.LoanNumber,
                        request.LoanDate,
                        request.Name,
                        request.Address,
                        request.Phone,
                        request.MetalType,
                        request.MetalPrice,
                        request.ItemTypeID,
                        request.ItemWeight,
                        request.ItemDescription,
                        request.LoanAmount,
                        request.LoanSourceID,
                        request.CreatedBy
                    );
                    return Helper.ToDictionaryList(result);
                },
                dataAccess: _dataAccess
            );
        }


        [HttpPost("updateLoan")]
        public async Task<IActionResult> UpdateLoan([FromBody] UpdateLoanRequest request)
        {
            return await ExecuteWithLoggingAsync("updateLoan", "POST", request, () =>
            {
                var result = _dataAccess.UpdateLoan(
                    request.LoanNumber, request.LoanDate, request.Name, request.Address, request.Phone,
                    request.MetalType, request.MetalPrice, request.ItemTypeID, request.ItemWeight,
                    request.ItemDescription, request.LoanAmount, request.LoanSourceID, request.IsClosure, request.CreatedBy
                );
                return Helper.ToDictionaryList(result);
            });
        }

        [HttpDelete("deleteLoan")]
        public async Task<IActionResult> DeleteLoan(string loanNumber, string createdBy)
        {
            return await ExecuteWithLoggingAsync("deleteLoan", "DELETE", new { loanNumber, createdBy }, () =>
            {
                var result = _dataAccess.DeleteLoan(loanNumber, createdBy);
                return Helper.ToDictionaryList(result);
            });
        }

        [HttpGet("getAllLoans")]
        public async Task<IActionResult> GetAllLoans(long loanNumber)
        {
            return await ExecuteWithLoggingAsync("getAllLoans", "GET", new { loanNumber }, () =>
            {
                var result = _dataAccess.GetAllLoans(loanNumber);
                return Helper.ToDictionaryList(result);
            });
        }

        [HttpGet("getAllLoansByMobile")]
        public async Task<IActionResult> GetAllLoansByMobile(string mobile)
        {
            return await ExecuteWithLoggingAsync("getAllLoansByMobile", "GET", new { mobile }, () =>
            {
                var result = _dataAccess.GetAllLoansFromMobile(mobile);
                return Helper.ToDictionaryList(result);
            });
        }

        [HttpGet("getAllLoansByName")]
        public async Task<IActionResult> GetAllLoansByName(string name)
        {
            return await ExecuteWithLoggingAsync("getAllLoansByName", "GET", new { name }, () =>
            {
                var result = _dataAccess.GetAllLoansByName(name);
                return Helper.ToDictionaryList(result);
            });
        }

        [HttpGet("getAllLoansByAddress")]
        public async Task<IActionResult> GetAllLoansByAddress(string address)
        {
            return await ExecuteWithLoggingAsync("getAllLoansByAddress", "GET", new { address }, () =>
            {
                var result = _dataAccess.GetAllLoansByAddress(address);
                return Helper.ToDictionaryList(result);
            });
        }

        [HttpGet("getAllLoansBySource")]
        public async Task<IActionResult> GetAllLoansBySource(int loanSourceId)
        {
            return await ExecuteWithLoggingAsync("getAllLoansBySource", "GET", new { loanSourceId }, () =>
            {
                var result = _dataAccess.GetAllLoansBySource(loanSourceId);
                return Helper.ToDictionaryList(result);
            });
        }

        [HttpGet("getLoanForClosure")]
        public async Task<IActionResult> GetLoanForClosure(long loanNumber)
        {
            return await ExecuteWithLoggingAsync("getLoanForClosure", "GET", new { loanNumber }, () =>
            {
                var result = _dataAccess.GetLoanForClosure(loanNumber);
                return Helper.ToDictionaryList(result);
            });
        }

        [HttpPost("updateLoanClosure")]
        public async Task<IActionResult> UpdateLoanClosure([FromBody] UpdateLoanClosureRequest request)
        {
            return await ExecuteWithLoggingAsync("updateLoanClosure", "POST", request, () =>
            {
                var result = _dataAccess.UpdateLoanClosure(
                    request.LoanNumber, request.ClosureDate, request.ClosureAmount,
                    request.ClosureComments, request.ClosureBy);
                return Helper.ToDictionaryList(result);
            });
        }

        [HttpPost("updateLoanSource")]
        public async Task<IActionResult> UpdateLoanSource([FromBody] UpdateLoanSourceRequest request)
        {
            return await ExecuteWithLoggingAsync("updateLoanSource", "POST", request, () =>
            {
                var result = _dataAccess.UpdateLoanSource(
                    request.LoanNumber, request.LoanSourceUpdateDate, request.NewLoanSourceID,
                    request.NewLoanSourceAmount, request.Description, request.CreatedBy);
                return Helper.ToDictionaryList(result);
            });
        }

        [HttpPost("updatePartLoan")]
        public async Task<IActionResult> UpdatePartLoan([FromBody] UpdatePartLoanRequest request)
        {
            return await ExecuteWithLoggingAsync("updatePartLoan", "POST", request, () =>
            {
                var result = _dataAccess.UpdatePartLoan(
                    request.LoanNumber, request.NewLoanDate, request.NetPayableAmount,
                    request.AdditionalLoanAmount, request.CreatedBy
                );
                return Helper.ToDictionaryList(result);
            });
        }

        [HttpGet("getLoanTransactions")]
        public async Task<IActionResult> GetLoanTransactions(long loanNumber)
        {
            return await ExecuteWithLoggingAsync("getLoanTransactions", "GET", new { loanNumber }, () =>
            {
                var result = _dataAccess.GetLoanTransactions(loanNumber);
                return Helper.ToDictionaryList(result);
            });
        }

        [HttpGet("getMissingLoanNumbers")]
        public async Task<IActionResult> GetMissingLoanNumbers()
        {
            return await ExecuteWithLoggingAsync("getMissingLoanNumbers", "GET", new { }, () =>
            {
                var result = _dataAccess.GetMissingLoanNumbers();
                return Helper.ToDictionaryList(result);
            });
        }

        [HttpGet("getLoanByLoanAmountGreaterThan")]
        public async Task<IActionResult> GetLoanByLoanAmountGreaterThan(double amount, int loanSourceId)
        {
            return await ExecuteWithLoggingAsync("getLoanByLoanAmountGreaterThan", "GET", new { amount, loanSourceId }, () =>
            {
                var result = _dataAccess.GetLoanByLoanAmountGreaterThan(amount, loanSourceId);
                return Helper.ToDictionaryList(result);
            });
        }

        [HttpGet("getLoanByNameSearchQuery")]
        public async Task<IActionResult> GetLoanByNameSearchQuery(string name)
        {
            return await ExecuteWithLoggingAsync("getLoanByNameSearchQuery", "GET", new { name }, () =>
            {
                var result = _dataAccess.GetLoanByNameSearchQuery(name);
                return Helper.ToDictionaryList(result);
            });
        }

        [HttpGet("getNextLoanNumber")]
        public async Task<IActionResult> GetNextLoanNumber()
        {
            return await ExecuteWithLoggingAsync("getNextLoanNumber", "GET", new { }, () =>
            {
                return _dataAccess.GetMaxLoanNumber();
            });
        }

        [HttpGet("getMonthsBetween")]
        public async Task<IActionResult> GetMonthsBetween(DateTime FromDate, DateTime ToDate)
        {
            return await ExecuteWithLoggingAsync("getMonthsBetween", "GET", new { FromDate, ToDate }, () =>
            {
                return _dataAccess.GetMonthsBetween(FromDate, ToDate);
            });
        }
    }
}
