using System.Reflection;
using ProductCategoryMvcCore.Models;
using ProductCategoryMvcCore.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace CoreMasterDetailSPAForEvidence.Controllers
{
    public class ProductsController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _web;

        public ProductsController(AppDbContext db, IWebHostEnvironment web)
        {
            _db = db;
            _web = web;
        }

        public IActionResult Index()
        {
            var products = _db.Products.Include(s => s.ProductCategory).ToList();
            return View(products);

        }
        [HttpGet]
        public ActionResult CreatePartial()
        {
            ProductViewModel product = new ProductViewModel();
            product.ProductCategorys= _db.ProductCategorys.ToList();
           
            return PartialView("_CreateProductPartial", product);

        }
        [HttpGet]
        public ActionResult Delete(int id)
        {
            var product = _db.Products.Find(id);
            if (product != null)
            {
                _db.Products.Remove(product);
                _db.SaveChanges();

            }
            return RedirectToAction("Index");
        }
        [HttpPost]

        [ValidateAntiForgeryToken]
        public ActionResult CreateProduct(ProductViewModel vobj)
        {
            if (!ModelState.IsValid)
            {
                vobj.ProductCategorys = _db.ProductCategorys.ToList();
                return View();
            }
            Product product = new Product
            {
                ProductName = vobj.ProductName,           
                ProductCategoryId = vobj.ProductCategoryId,
              
            };

            if (vobj.ProfileFile != null)
            {
                string uniqueFileName = GetFileName(vobj.ProfileFile);
                product.ImageUrl = uniqueFileName;
            }
            else
            {
                product.ImageUrl = "noimage.png";
            }

            _db.Products.Add(product);
            try
            {
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                vobj.ProductCategorys = _db.ProductCategorys.ToList();
                return View();
            }
        }
        private string GetFileName(IFormFile profileFile)
        {
            string uniqueFileName = null;
            if (profileFile != null)
            {
                uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(profileFile.FileName); ;
                var uploadFolder = Path.Combine(_web.WebRootPath, "images");
                var filePath = Path.Combine(uploadFolder, uniqueFileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    profileFile.CopyToAsync(fileStream);
                }
            }
            return uniqueFileName;
        }
        [HttpGet]
        public ActionResult EditPartial(int id)
        {
            var product = _db.Products
              
                .FirstOrDefault(x => x.ProductId == id);
            var vObj = new ProductViewModel
            {
                ProductName = product.ProductName,
                ProductId = product.ProductId,
              
                ProductCategoryId = product.ProductCategoryId,
              
                ImageUrl = product.ImageUrl,
               
                ProductCategorys = _db.ProductCategorys.ToList()
            };
            return PartialView("_EditProductPartial", vObj);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditProduct(ProductViewModel vobj, string OldImageUrl)
        {
            if (!ModelState.IsValid)
            {
                vobj.ProductCategorys = _db.ProductCategorys.ToList();
                return Json(new { success = false });
            }
            Product obj = _db.Products.Find(vobj.ProductId);
            if (obj != null)
            {
                obj.ProductName = vobj.ProductName;
                obj.ProductCategoryId = vobj.ProductCategoryId;
              
                if (vobj.ProfileFile != null)
                {
                    string uniqueFileName = GetFileName(vobj.ProfileFile);
                    obj.ImageUrl = uniqueFileName;
                }
                else
                {
                    obj.ImageUrl = OldImageUrl;
                }
              
                _db.Entry(obj).State = EntityState.Modified;
                _db.SaveChanges();
                try
                {

                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {

                    vobj.ProductCategorys = _db.ProductCategorys.ToList();
                    return Json(new { success = false });
                }
            }
            vobj.ProductCategorys = _db.ProductCategorys.ToList();
            return View(vobj);
        }
    }
}
