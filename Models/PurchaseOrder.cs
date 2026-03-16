using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;


namespace TenxProject.Models
{
    public class PurchaseOrder
    {
        [Key]
        public int PurchaseOrderId { get; set; }

        public int SupplierId { get; set; }
        public DateTime PurchaseDate { get; set; }
        public string Address { get; set; }
        public string ContactPerson { get; set; }


        public decimal TotalAmount { get; set; }
        public decimal TotalTax { get; set; }
        public decimal Discount { get; set; }
        public decimal NetAmount { get; set; }

        public string PaymentMode { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal DueAmount { get; set; }

        public string Remarks { get; set; }

        public List<PurchaseOrderDetail> PurchaseOrderDetails { get; set; }

        public PurchaseOrder()
        {
            PurchaseOrderDetails = new List<PurchaseOrderDetail>();
        }
    }
}