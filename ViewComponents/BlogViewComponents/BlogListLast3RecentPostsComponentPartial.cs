using InsureYouAI.Context;
using Microsoft.AspNetCore.Mvc;

namespace InsureYouAI.ViewComponents.BlogViewComponents
{
    public class BlogListLast3RecentPostsComponentPartial: ViewComponent
    {
        private readonly InsureContext _context;

        public BlogListLast3RecentPostsComponentPartial(InsureContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var values = _context.Articles.OrderByDescending(x => x.ArticleId).Take(3).ToList();
            return View(values);
        }
    }
}
