using Microsoft.AspNetCore.Mvc;

namespace WebLabsV06.Components;

/// <summary>
/// Компонент представления корзины заказа (лабораторная работа №3).
/// </summary>
public class CartViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}
