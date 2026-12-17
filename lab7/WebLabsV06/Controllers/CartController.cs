using Microsoft.AspNetCore.Mvc;

namespace WebLabsV06.Controllers;

public class CartController : Controller
{
    public IActionResult Index()
    {
        ViewData["Text"] = "Корзина заказа";
        return View();
    }
}
