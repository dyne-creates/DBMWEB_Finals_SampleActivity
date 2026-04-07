using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PersonalFile.Pages
{
    public class AboutModel : PageModel
    {
        //Declaring  properties
        public string[] LevelTitle { get; set; } = ["Elementary", "Secondary", "Tertiary"];
        public string[] SchoolAttended { get; set; } = ["Natividad Elementary School", "Santa Fe National High School", "University of Harvard"];
        public string[] DateFinished { get; set; } = ["March 2018", "March 2025", "April 2026 - present"];
        public void OnGet()
        {
        }
    }
}
