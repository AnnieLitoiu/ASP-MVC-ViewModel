using ExoViewModel.Models.Formation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ExoViewModel.Controllers
{
    public class FormationController : Controller
    {
        private static IEnumerable<DetailsViewModel> _formations = [
            new DetailsViewModel() {
                FormationName = "WAD25",
                ReferentName = "Lenoir Nicole",
                StartDate = new DateOnly(2025,5,1),
                EndDate = new DateOnly(2026,5,1),
                Students = [
                    "Chloe Fersing",
                    "Karima Belabbas",
                    "\"Akwa\" Lisa Poinambalom",
                    "Laura Coudyzer",
                    "Sihame Amarouchi",
                    "Chuong Tran"
                    ]
                },
            new DetailsViewModel() {
                FormationName = "WEB25",
                ReferentName = "Sonia",
                StartDate = new DateOnly(2025,5,1),
                EndDate = new DateOnly(2026,5,1),
                Students = [
                    "Orsula Karmous",
                    "Sahar Dellouz",
                    "Anaïs Kadri",
                    "Yuliia Krempolska",
                    "Ayla Dogan",
                    "Ceren Dogan"
                    ]
                }
            ];
        public IActionResult Index()
        {
            IEnumerable<ListItemViewModel> model = _formations.Select(f => new ListItemViewModel() { 
                FormationName = f.FormationName,
                StudentCount = f.StudentCount,
                ReferentName = f.ReferentName
            }).ToArray();
            return View(model);
        }

        public IActionResult Details(string id)
        {
            DetailsViewModel model = _formations.SingleOrDefault(f => f.FormationName == id);
            return View(model);
        }
    }
}
