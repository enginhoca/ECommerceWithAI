using Microsoft.AspNetCore.Mvc;

namespace MVC.ViewComponents;

public class NavBarViewComponent : ViewComponent
{
    public IViewComponentResult Invoke() => View();
}
