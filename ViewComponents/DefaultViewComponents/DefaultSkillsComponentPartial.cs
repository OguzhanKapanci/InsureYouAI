using Microsoft.AspNetCore.Mvc;

namespace InsureYouAI.ViewComponents.DefaultViewComponents;

public class DefaultSkillsComponentPartial : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }

}

