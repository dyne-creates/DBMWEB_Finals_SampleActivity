using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PersonalFile.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }

        public string FullName { get; set; } = "Dwayne Hinnong";
        public string Gender { get; set; } = "Male";
        public int Age { get; set; } = 19;
        public string PlaceOfBirth { get; set; } = "Santa Ana, La Trinidad";
        public string Hobbies { get; set; } = "Playing Guitar, Listening to Music, and Playing Basketball";
        public void OnGet()
        {

        }
    }
}
