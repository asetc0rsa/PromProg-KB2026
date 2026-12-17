namespace WebLabsV06.Models;

/// <summary>
/// Описание пункта главного меню (лабораторная работа №3).
/// </summary>
public class MenuItem
{
    // является ли страницей (Razor Page) или методом контроллера
    public bool IsPage { get; set; } = false;

    // имя области
    public string Area { get; set; } = "";

    // имя действия контроллера
    public string Action { get; set; } = "";

    // имя контроллера
    public string Controller { get; set; } = "";

    // имя страницы
    public string Page { get; set; } = "";

    // класс CSS для текущего (активного) пункта меню
    public string Active { get; set; } = "";

    // текст надписи
    public string Text { get; set; } = "";
}
