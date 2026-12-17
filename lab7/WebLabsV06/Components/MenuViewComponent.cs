using Microsoft.AspNetCore.Mvc;
using WebLabsV06.Models;

namespace WebLabsV06.Components;

/// <summary>
/// Компонент представления главного меню (лабораторная работа №3).
/// </summary>
public class MenuViewComponent : ViewComponent
{
    // Инициализация списка элементов меню
    private readonly List<MenuItem> _menuItems = new()
    {
        new MenuItem { Controller = "Home", Action = "Index", Text = "Lab 2" },
        new MenuItem { Controller = "Product", Action = "Index", Text = "Каталог" },
        new MenuItem { IsPage = true, Area = "Admin", Page = "/Index", Text = "Администрирование" }
    };

    public IViewComponentResult Invoke()
    {
        // Получение значений сегментов маршрута
        var controller = ViewContext.RouteData.Values["controller"];
        var page = ViewContext.RouteData.Values["page"];
        var area = ViewContext.RouteData.Values["area"];

        foreach (var item in _menuItems)
        {
            item.Active = "";

            var matchController = controller?.Equals(item.Controller) ?? false;
            var matchPage = item.IsPage && (page?.Equals(item.Page) ?? false);
            var matchArea = !item.IsPage && (area?.Equals(item.Area) ?? false);

            if (matchController || matchPage || matchArea)
            {
                item.Active = "active";
            }
        }

        return View(_menuItems);
    }
}
