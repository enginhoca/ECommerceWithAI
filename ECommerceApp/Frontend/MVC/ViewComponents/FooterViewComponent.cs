using Microsoft.AspNetCore.Mvc;

namespace MVC.ViewComponents;

public class FooterViewComponent : ViewComponent
{
    public IViewComponentResult Invoke() => View();
}
