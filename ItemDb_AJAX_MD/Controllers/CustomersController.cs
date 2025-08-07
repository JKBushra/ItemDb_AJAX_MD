using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ItemDb_AJAX_MD.Models;
using ItemDb_AJAX_MD.Models.ViewModels;

namespace ItemDb_AJAX_MD.Controllers
{
    public class CustomersController : Controller
    {
        // GET: Customer
        ItemDBContext db = new ItemDBContext();
        
        public ActionResult Index()
        {
            var cstmrs = db.Customers.Include(x => x.OrderEntries.Select(b => b.Item)).OrderByDescending(x => x.CustomerId).ToList();
            return View(cstmrs);
        }
        public ActionResult AddNewItem(int? id)
        {
            ViewBag.Items = new SelectList(db.Items.ToList(), "ItemId", "ItemName", (id != null) ? id.ToString() : "");
            return PartialView("_addNewItem");
        }
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(CustomerVM customerVM, int[] itemId)
        {
            if (ModelState.IsValid)
            {
                Customer customer = new Customer
                {
                    CustomerName = customerVM.CustomerName,
                    BirthDate = customerVM.BirthDate,
                    Age = customerVM.Age,
                    MaritalStatus = customerVM.MaritalStatus
                };
                //Image
                HttpPostedFileBase file = customerVM.PictureFile;
                if (file != null)
                {
                    string filePath = Path.Combine("/Images/", DateTime.Now.Ticks.ToString() + Path.GetExtension(file.FileName));
                    file.SaveAs(Server.MapPath(filePath));
                    customer.Picture = filePath;
                }

                //Item List

                foreach (var item in itemId)
                {
                    OrderEntry orderEntry = new OrderEntry()
                    {
                        Customer = customer,
                        CustomerId = customer.CustomerId,
                        ItemId = item
                    };
                    db.OrderEntries.Add(orderEntry);
                }
                db.SaveChanges();
                return PartialView("_success");

            }
            return PartialView("_error");
        }
        public ActionResult Edit(int? id)
        {
            Customer customer = db.Customers.First(x => x.CustomerId == id);
            var customerItem = db.OrderEntries.Where(x => x.CustomerId == id).ToList();
            CustomerVM customerVM = new CustomerVM()
            {
                CustomerId = customer.CustomerId,
                CustomerName = customer.CustomerName,
                Age = customer.Age,
                BirthDate = customer.BirthDate,
                Picture = customer.Picture,
                MaritalStatus = customer.MaritalStatus
            };

            if (customerItem.Count() > 0)
            {
                foreach (var item in customerItem)
                {
                    customerVM.ItemList.Add(item.ItemId);
                }
            }
            return View(customerVM);
        }

        [HttpPost]
        public ActionResult Edit(CustomerVM customerVM, int[] itemId)
        {
            if (ModelState.IsValid)
            {
                Customer customer = new Customer
                {
                    CustomerId = customerVM.CustomerId,
                    CustomerName = customerVM.CustomerName,
                    BirthDate = customerVM.BirthDate,
                    Age = customerVM.Age,
                    MaritalStatus = customerVM.MaritalStatus
                };

                //for image
                HttpPostedFileBase file = customerVM.PictureFile;
                var prePic = customerVM.Picture;
                if (file != null)
                {
                    string filePath = Path.Combine("/Images/", DateTime.Now.Ticks.ToString() + Path.GetExtension(file.FileName));
                    file.SaveAs(Server.MapPath(filePath));
                    customer.Picture = filePath;
                }
                else
                {
                    customer.Picture = prePic;
                }

                //Item
                var existingItemEntry = db.OrderEntries.Where(x => x.CustomerId == customer.CustomerId).ToList();
                //delete
                foreach (var orderEntry in existingItemEntry)
                {
                    db.OrderEntries.Remove(orderEntry);
                }

                //Add Item
                foreach (var item in itemId)
                {
                    OrderEntry orderEntry = new OrderEntry()
                    {
                        Customer = customer,
                        CustomerId = customer.CustomerId,
                        ItemId = item
                    };
                    db.OrderEntries.Add(orderEntry);
                }
                db.Entry(customer).State = EntityState.Modified;
                db.SaveChanges();
                return PartialView("_success");

            }
            return PartialView("_error");
        }

        public ActionResult Delete(int? id)
        {
            var customer = db.Customers.Find(id);
            var existingItemEntry = db.OrderEntries.Where(x => x.CustomerId == customer.CustomerId).ToList();
            //delete
            foreach (var orderEntry in existingItemEntry)
            {
                db.OrderEntries.Remove(orderEntry);
            }
            db.Entry(customer).State = EntityState.Deleted;
            db.SaveChanges();
            return RedirectToAction("Index");
        }

    }
}