using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BusinessDeveloperSite.Pages
{
    public class ProjectViewModel
    {
        public string Title { get; set; }
        public string Category { get; set; }
        public string ImageUrl { get; set; }
        public string Description { get; set; }
    }

    public class PortfolioModel : PageModel
    {
        public List<ProjectViewModel> Projects { get; set; }

        public void OnGet()
        {
            // »Ì«‰«  „“Ì›… ·„Õ«ﬂ«… ﬁ«⁄œ… «·»Ì«‰« 
            Projects = new List<ProjectViewModel>
            {
                new ProjectViewModel {
                    Title = " Ê”⁄… ‘—ﬂ… Aurora Logistics",
                    Category = "Strategy",
                    ImageUrl = "/images/project1.jpg",
                    Description = "«” —« ÌÃÌ… œŒÊ· ”Êﬁ œÊ·Ì ÃœÌœ Ê“Ì«œ… «·√—»«Õ »‰”»… 25%."
                },
                new ProjectViewModel {
                    Title = "«· ÕÊ· «·—ﬁ„Ì ·‹ Retail Co",
                    Category = "Digital Transformation",
                    ImageUrl = "/images/project2.jpg",
                    Description = "√ „ … «·⁄„·Ì«  «·≈œ«—Ì… Ê ﬁ·Ì· «· ﬂ«·Ì› «· ‘€Ì·Ì…."
                },
                new ProjectViewModel {
                    Title = "‘—«ﬂ… œÊ·Ì… ·ﬁÿ«⁄ «·ÿ«ﬁ…",
                    Category = "Partnerships",
                    ImageUrl = "/images/project3.jpg",
                    Description = "»‰«¡  Õ«·› «” —« ÌÃÌ »Ì‰ ‘—ﬂ Ì‰ · ÿÊÌ— Õ·Ê· «·ÿ«ﬁ… «·„” œ«„…."
                }
            };
        }
    }
}
