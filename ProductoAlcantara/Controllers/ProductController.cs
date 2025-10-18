using ProductoAlcantara.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProductoAlcantara.Controllers
{
    public class ProductController : Controller
    {
        // GET: Product
        public ActionResult Index()
        {
            var products = Session["Products"] as List<ProductModel>;

            if (products == null)
            {
                products = new List<ProductModel>
        {
            new ProductModel { Id = 1, Name = "Torta de chocolate", Price = 4, ExpirationDate = DateTime.Now.AddDays(7) },
            new ProductModel { Id = 2, Name = "Fruta", Price = 3, ExpirationDate = DateTime.Now.AddDays(2) },
            new ProductModel { Id = 3, Name = "Leche", Price = 6, ExpirationDate = DateTime.Now.AddDays(5) }
        };
                Session["Products"] = products;
            }

            return View(products);
        }


        // GET: Product/Details/5
        public ActionResult Details(int id)
        {
            var products = Session["Products"] as List<ProductModel>;
            var product = products?.FirstOrDefault(x => x.Id == id);
            return View(product);
        }

        // GET: Product/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Product/Create
        [HttpPost]
        public ActionResult Create(ProductModel model)
        {
            try
            {
                var products = Session["Products"] as List<ProductModel> ?? new List<ProductModel>();

                model.Id = products.Count > 0 ? products.Max(p => p.Id) + 1 : 1;

                products.Add(model);
                Session["Products"] = products;

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Product/Edit/5
        public ActionResult Edit(int id)
        {
            var products = Session["Products"] as List<ProductModel>;
            var product = products?.FirstOrDefault(x => x.Id == id);
            return View(product);
        }

        // POST: Product/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, ProductModel model)
        {
            try
            {
                var products = Session["Products"] as List<ProductModel>;

                var existingProduct = products.FirstOrDefault(p => p.Id == id);
                if (existingProduct != null)
                {
                    existingProduct.Name = model.Name;
                    existingProduct.Price = model.Price;
                    existingProduct.ExpirationDate = model.ExpirationDate;
                }

                Session["Products"] = products;

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Product/Delete/5
        public ActionResult Delete(int id)
        {
            var products = Session["Products"] as List<ProductModel>;
            var product = products?.FirstOrDefault(x => x.Id == id);
            return View(product);
        }

        // POST: Product/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, ProductModel model)
        {
            try
            {
                var products = Session["Products"] as List<ProductModel>;
                var productToRemove = products.FirstOrDefault(p => p.Id == id);
                if (productToRemove != null)
                {
                    products.Remove(productToRemove);
                    Session["Products"] = products;
                }

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
