using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace TenxProject.Models
{
	public class Item
	{
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string Uom{ get; set; }
        public decimal Price { get; set; }
    }
}