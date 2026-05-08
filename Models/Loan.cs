// LoanRequestDTOs.cs
using System;

namespace iJewelleryApi.Models
{
    public class InsertLoanRequest
    {
        public string LoanNumber { get; set; }
        public DateTime LoanDate { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string MetalType { get; set; }
        public double MetalPrice { get; set; }
        public long ItemTypeID { get; set; }
        public double ItemWeight { get; set; }
        public string ItemDescription { get; set; }
        public double LoanAmount { get; set; }
        public long LoanSourceID { get; set; }
        public string CreatedBy { get; set; }
    }

    public class UpdateLoanRequest : InsertLoanRequest
    {
        public int IsClosure { get; set; }
    }

    public class UpdateLoanClosureRequest
    {
        public string LoanNumber { get; set; }
        public DateTime ClosureDate { get; set; }
        public double ClosureAmount { get; set; }
        public string ClosureComments { get; set; }
        public string ClosureBy { get; set; }
    }

    public class UpdateLoanSourceRequest
    {
        public string LoanNumber { get; set; }
        public DateTime LoanSourceUpdateDate { get; set; }
        public long NewLoanSourceID { get; set; }
        public decimal NewLoanSourceAmount { get; set; }
        public string Description { get; set; }
        public string CreatedBy { get; set; }
    }

    public class UpdatePartLoanRequest
    {
        public string LoanNumber { get; set; }
        public DateTime NewLoanDate { get; set; }
        public double NetPayableAmount { get; set; }
        public double AdditionalLoanAmount { get; set; }
        public string CreatedBy { get; set; }
    }
}
