using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BusinessDeveloperSite.Pages
{
    public class BlogPostViewModel
    {
        public string Title { get; set; }
        public string Excerpt { get; set; }
        public string Date { get; set; }
        public string Tag { get; set; }
        public string ImageUrl { get; set; }
    }

    public class BlogModel : PageModel
    {
        public List<BlogPostViewModel> Posts { get; set; }

        public void OnGet()
        {
            Posts = new List<BlogPostViewModel>
            {
                new BlogPostViewModel {
                    Title = "ßíİ ÊÚíÏ ÕíÇÛÉ ÇÓÊÑÇÊíÌíÉ ÔÑßÊß İí 2026¿",
                    Excerpt = "ÇáÃÓæÇŞ ÊÊÛíÑ ÈÓÑÚÉ ãĞåáÉ. İí åĞÇ ÇáãŞÇá ääÇŞÔ ßíİíÉ ÇáÍİÇÙ Úáì ÇáãÑæäÉ ÇáÇÓÊÑÇÊíÌíÉ.",
                    Date = "15 İÈÑÇíÑ 2026",
                    Tag = "Strategy",
                    ImageUrl = "/images/blog1.jpg"
                },
                new BlogPostViewModel {
                    Title = "ÇáĞßÇÁ ÇáÇÕØäÇÚí İí ÎÏãÉ ÊØæíÑ ÇáÃÚãÇá",
                    Excerpt = "ÃÏæÇÊ ÈÓíØÉ íãßäåÇ ÃÊãÊÉ ÚãáíÇÊ ÇáÈÍË Úä ÇáÚãáÇÁ ÇáãÍÊãáíä æÊæİíÑ ÓÇÚÇÊ ãä ÇáÚãá.",
                    Date = "10 İÈÑÇíÑ 2026",
                    Tag = "Tech",
                    ImageUrl = "/images/blog2.jpg"
                },
                new BlogPostViewModel {
                    Title = "ÓíßæáæÌíÉ ÇáÊİÇæÖ İí ÇáÕİŞÇÊ ÇáßÈÑì",
                    Excerpt = "Îáİ ßá ÚŞÏ ÖÎã åäÇß İåã ÚãíŞ ááÏæÇİÚ ÇáÈÔÑíÉ. Åáíß Ãåã 5 ŞæÇÚÏ ááÊİÇæÖ.",
                    Date = "02 İÈÑÇíÑ 2026",
                    Tag = "Negotiation",
                    ImageUrl = "/images/blog3.jpg"
                }
            };
        }
    }
}
