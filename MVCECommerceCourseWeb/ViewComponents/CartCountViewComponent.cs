using Microsoft.AspNetCore.Mvc;
using MVCECommerceCourse.Business.Services.IServices;
using MVCECommerceCourse.Utility;
using System.Security.Claims;

namespace MVCECommerceCourseWeb.ViewComponents
{
    public class CartCountViewComponent : ViewComponent
    {
        private readonly IShoppingCartService _shoppingCartService;

        public CartCountViewComponent(IShoppingCartService shoppingCartService)
        {
            _shoppingCartService = shoppingCartService;
        }

        public async Task <IViewComponentResult> InvokeAsync()
        {
            //User not authenticated. Return the value of 0 (0 in cart)
            if (!User.Identity.IsAuthenticated)
            {
                HttpContext.Session.Remove(SD.SessionCart);
                return View(0);
            }

            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimsIdentity?.FindFirst(ClaimTypes.NameIdentifier);

            //Claim (User) not found. Return the value of 0 (0 in cart)
            if (claim == null)
            {
                HttpContext.Session.Remove(SD.SessionCart);
                return View(0);
            }

            //Because the user can be found, try to get the session data
            var sessionCount = HttpContext.Session.GetInt32(SD.SessionCart);
            if (sessionCount.HasValue)
            {
                return View(sessionCount.Value);
            }

            //If there's empty data for the SessionCart, get it from the database and set it
            var cartCount = await _shoppingCartService.GetCartCountAsync(claim.Value);
            HttpContext.Session.SetInt32(SD.SessionCart, cartCount);
            return View(cartCount);
        }
    }
}
