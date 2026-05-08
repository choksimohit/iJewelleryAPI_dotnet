// CustomerController.cs
using Microsoft.AspNetCore.Mvc;
using iJewelleryApi.Models;

namespace iJewelleryApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly DataAccess _dataAccess;

        public CustomerController(DataAccess dataAccess)
        {
            _dataAccess = dataAccess;
        }

        [HttpPost("upsertCustomer")]
        public IActionResult UpsertCustomer([FromBody] UpsertCustomerRequest request)
        {
            var result = _dataAccess.UpsertCustomer(
                request.CustID,
                request.CustomerName,
                request.CareOfCustomerName,
                request.Phone,
                request.AddressLine1,
                request.AddressLine2,
                request.Village,
                request.CreatedBy,
                request.IsUpdate
            );
            return Ok(result);
        }

        [HttpGet("getCustomersByMobile")]
        public IActionResult GetCustomersByMobile(string mobile)
        {
            var result = _dataAccess.GetAllCustomers_byMobile(mobile);
            return Ok(Helper.ToDictionaryList(result));
        }

        [HttpGet("getCustomersById")]
        public IActionResult GetCustomersById(int custId)
        {
            var result = _dataAccess.GetAllCustomers_byCustID(custId);
            return Ok(Helper.ToDictionaryList(result));
        }

        [HttpGet("getCustomersByName")]
        public IActionResult GetCustomersByName(string name)
        {
            var result = _dataAccess.GetAllCustomers_byName(name);
            return Ok(Helper.ToDictionaryList(result));
        }

        [HttpGet("getCustomersByAddress")]
        public IActionResult GetCustomersByAddress(string address)
        {
            var result = _dataAccess.GetAllCustomers_byAddress(address);
            return Ok(Helper.ToDictionaryList(result));
        }

        [HttpPost("insertCustomerLedger")]
        public IActionResult InsertCustomerLedger([FromBody] InsertCustomerLedgerRequest request)
        {
            var result = _dataAccess.InsertCustomerLedger(
                request.CustomerID,
                request.LedgerDate,
                request.Credit,
                request.Debit,
                request.InvoiceNo,
                request.Description,
                request.CreatedBy
            );
            return Ok(result);
        }

        [HttpGet("getCustomerLedger")]
        public IActionResult GetCustomerLedger(int customerId)
        {
            var result = _dataAccess.GetAllCustomersLedger(customerId);
            return Ok(Helper.ToDictionaryList(result));
        }
    }
}
