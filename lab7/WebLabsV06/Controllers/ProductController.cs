using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebLabsV06.Controllers;

public class ProductController : Controller
{
    public IActionResult Index()
    {
        ViewData["Text"] = "Каталог товаров";
        return View();
    }

    // Доступ только для авторизованных пользователей (лабораторная работа №4)
    [Authorize]
    public IActionResult UserProducts()
    {
        ViewData["Text"] = "Мои товары";
        return View();
    }
}
