using Microsoft.AspNetCore.Mvc;
using MVCECommerceCourse.Business.Services.IServices;
using Microsoft.AspNetCore.Authorization;
using MVCECommerceCourse.Utility;


namespace MVCECommerceCourseWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.RoleAdmin)]
    public class OrderController : Controller
    {
        //Since ApplicationDbContext is already created, no need to make a new one and just get the context
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            //Because we use GetAll for product, we dont need to ask for the product again
            //var products = await _productService.GetAllProductsAsync();
            return View("Index"); 
        }
    
        #region API CALLS
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var orders = await _orderService.GetAllOrderAsync();

            return Json(new { data = orders });
        }
        #endregion
    }
}
