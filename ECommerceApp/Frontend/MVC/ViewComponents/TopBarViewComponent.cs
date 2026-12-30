using Microsoft.AspNetCore.Mvc;

namespace MVC.ViewComponents;

public class TopBarViewComponent : ViewComponent
{
    public IViewComponentResult Invoke() => View();
}
