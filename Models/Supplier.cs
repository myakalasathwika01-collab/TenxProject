using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TenxProject.Models
{
	public class Supplier
	{
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public string Address { get; set; }
        public string ContactPerson { get; set; }
    }
}