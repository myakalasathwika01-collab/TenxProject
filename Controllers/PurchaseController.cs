using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TenxProject.DAL;
using TenxProject.Models;

namespace TenxProject.Controllers
{
    public class PurchaseController : Controller
    {
        AppDbContext db = new AppDbContext();

        private List<Supplier> GetStaticSuppliers()
        {
            return new List<Supplier>
            {
                new Supplier { SupplierId = 1, SupplierName = "Global Tech Solutions" },
                new Supplier { SupplierId = 2, SupplierName = "Apex Manufacturing" },
                new Supplier { SupplierId = 3, SupplierName = "Reliable Logistics" }
            };
        }

        private List<Item> GetStaticItems()
        {
            return new List<Item>
            {
                new Item { ItemId = 1, ItemName = "Laptop Pro 15" },
                new Item { ItemId = 2, ItemName = "Wireless Mouse" },
                new Item { ItemId = 3, ItemName = "Mechanical Keyboard" },
                new Item { ItemId = 4, ItemName = "USB-C Hub" }
            };
        }

        public ActionResult Create()
        {
            // Insert items if table is empty
            if (!db.Items.Any())
            {
                var items = GetStaticItems();

                foreach (var item in items)
                {
                    db.Items.Add(item);
                }

                db.SaveChanges();
            }

            // Insert suppliers if empty
            if (!db.Suppliers.Any())
            {
                var suppliers = GetStaticSuppliers();

                foreach (var supplier in suppliers)
                {
                    db.Suppliers.Add(supplier);
                }

                db.SaveChanges();
            }
            ViewBag.SupplierList = new SelectList(db.Suppliers.ToList(), "SupplierId", "SupplierName");
            ViewBag.ItemList = new SelectList(db.Items.ToList(), "ItemId", "ItemName");
            return View();
        }

        [HttpPost]
        public ActionResult Create(PurchaseOrder model)
        {
            if (ModelState.IsValid)
            {
                db.PurchaseOrders.Add(model);
                db.SaveChanges();

                // Save Details
                //foreach (var item in model.PurchaseOrderDetails)
                //{
                //    item.PurchaseOrderId = model.PurchaseOrderId;
                //    db.PurchaseOrderDetails.Add(item);
                //}

                //db.SaveChanges();

                return RedirectToAction("Create");
            }
            ViewBag.SupplierList = new SelectList(db.Suppliers.ToList(), "SupplierId", "SupplierName");
            ViewBag.ItemList = new SelectList(db.Items.ToList(), "ItemId", "ItemName");

            return View(model);
        }
    }
}