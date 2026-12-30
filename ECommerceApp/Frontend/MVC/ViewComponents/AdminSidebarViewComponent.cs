using Microsoft.AspNetCore.Mvc;

namespace MVC.ViewComponents;

public class AdminSidebarViewComponent : ViewComponent
{
    public IViewComponentResult Invoke() => View();
}
