// CustomerRequestDTOs.cs
using System;

namespace iJewelleryApi.Models
{
    public class UpsertCustomerRequest
    {
        public int CustID { get; set; }
        public string CustomerName { get; set; }
        public string CareOfCustomerName { get; set; }
        public long Phone { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string Village { get; set; }
        public string CreatedBy { get; set; }
        public bool IsUpdate { get; set; }
    }

    public class InsertCustomerLedgerRequest
    {
        public int CustomerID { get; set; }
        public DateTime LedgerDate { get; set; }
        public decimal Credit { get; set; }
        public decimal Debit { get; set; }
        public string InvoiceNo { get; set; }
        public string Description { get; set; }
        public string CreatedBy { get; set; }
    }
}