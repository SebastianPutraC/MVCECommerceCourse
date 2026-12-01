using Microsoft.AspNetCore.Mvc;
using MVCECommerceCourse.Business.Services.IServices;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVCECommerceCourse.Models;
using MVCECommerceCourse.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using MVCECommerceCourse.Utility;


namespace MVCECommerceCourseWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.RoleAdmin)]
    public class ProductController : Controller
    {
        //Since ApplicationDbContext is already created, no need to make a new one and just get the context
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductController(IProductService productService, ICategoryService categoryService, IWebHostEnvironment webHostEnvironment)
        {
            _productService = productService;
            _categoryService = categoryService;
            _webHostEnvironment = webHostEnvironment;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            //Because we use GetAll for product, we dont need to ask for the product again
            //var products = await _productService.GetAllProductsAsync();
            return View("Index"); 
        }

        public async Task<IActionResult> Upsert(int? id)
        {
            // Example Using ViewData and ViewBag
            /*IEnumerable<SelectListItem> categoryList = (await _categoryService.GetAllCategoriesAsync())
                .Select(c=> new SelectListItem
                {
                    Text=c.Name,
                    Value=c.Id.ToString()
                });

            //Pretty much do the same thing
            //ViewData["categoryList"] = categoryList;
            ViewBag.CategoryList = categoryList;*/

            var categories = await _categoryService.GetAllCategoriesAsync();
            ProductVM productVM = new()
            {
                CategoryList = categories.Select(c => new SelectListItem
                {
                    Text = c.Name,
                    Value = c.Id.ToString()
                }),
                Product = new Product()
            };

            //Seperate update and create function using id value
            if (id == null || id == 0)
            {
                //Create
                return View(productVM);
            }
            else
            {
                //Update
                productVM.Product = await _productService.GetProductByIdAsync(id.Value);
                return View(productVM);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Upsert")]
        public async Task<IActionResult> UpsertPOST(ProductVM productVM, IFormFile? file)
        {
            //Default error by checking on the DB requirement
            if (ModelState.IsValid)
            {
                string wwwRootPath = _webHostEnvironment.WebRootPath;
                if (file != null)
                {
                    //Random number and character for the new image
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                    //This is the path that will be saved on the database's ImageUrl
                    string productPath = Path.Combine("images", "products");

                    string finalPath = Path.Combine(wwwRootPath, productPath);

                    if (!Directory.Exists(finalPath))
                    {
                        Directory.CreateDirectory(finalPath);
                    }
                    using (var fileStream = new FileStream(Path.Combine(finalPath, fileName), FileMode.Create))
                    {
                        file.CopyTo(fileStream);
                    }
                    //?
                    productVM.Product.ImageUrl = Path.Combine(@"\", productPath, fileName).Replace("\\", "/");
                }

                //Seperate update and create function using id value
                if (productVM.Product.Id == null || productVM.Product.Id == 0)
                {
                    await _productService.CreateProductAsync(productVM.Product);
                }
                else
                {
                    await _productService.UpdateProductAsync(productVM.Product);
                }

                TempData["success"] = "Product created successfully";

                return RedirectToAction("Index");
            }
            else
            {
                var categories = await _categoryService.GetAllCategoriesAsync();
                productVM = new()
                {
                    CategoryList = categories.Select(c => new SelectListItem
                    {
                        Text = c.Name,
                        Value = c.Id.ToString()
                    }),
                    Product = new Product()
                };
            }
            return View();
        }

        //public async Task<IActionResult> Delete(int? id)
        //{
        //    if (id == null || id == 0)
        //    {
        //        return NotFound();
        //    }

        //    var product = await _productService.GetProductByIdAsync(id.Value);
        //    if (product == null)
        //    {
        //        return NotFound();
        //    }

        //    return View(product);
        //}
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //[ActionName("Delete")]
        //public async Task<IActionResult> DeletePOST(int id)
        //{
        //    await _productService.DeleteProductAsync(id);
        //    TempData["success"] = "Product deleted successfully";

        //    return RedirectToAction("Index");
        //}


        #region API CALLS
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var products = await _productService.GetAllProductsAsync(true);

            return Json(new { data = products });
        }
        [HttpDelete]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return Json(new { success = false, message = "Invalid ID" });
            }

            var productToBeDeleted = await _productService.GetProductByIdAsync(id.Value);
            if (productToBeDeleted == null)
            {
                return Json(new { success = false, message = "Error while deleting" });
            }

            //delete product image if that exists
            if (!string.IsNullOrEmpty(productToBeDeleted.ImageUrl))
            {
                var imagePath = Path.Combine(_webHostEnvironment.WebRootPath, 
                    productToBeDeleted.ImageUrl.TrimStart('\\', '/'));

                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }
            }


            await _productService.DeleteProductAsync(id.Value);
            return Json(new { success = true, message = "Delete Successful" });


        }
        #endregion
    }
}
