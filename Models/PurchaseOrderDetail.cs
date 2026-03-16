using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace TenxProject.Models
{
    public class PurchaseOrderDetail
    {
        [Key]
        public int DetailId { get; set; }

        public int PurchaseOrderId { get; set; }

        public int ItemId { get; set; }

        public int Qty { get; set; }
        public string Uom { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal Amount { get; set; }

        public virtual PurchaseOrder PurchaseOrder { get; set; }   
    }
}