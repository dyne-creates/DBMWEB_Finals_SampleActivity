using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PersonalFile.Pages
{

    public class ContactModel : PageModel
    {
        //Declaring properties
        public string ContactEmail { get; set; } = "dpogi@email.com";
        public long PhoneNumber { get; set; } = 9199111199;
        public string Address { get; set; } = "Nagtagaan, Natividad, Nagcoloran";
        public void OnGet()
        {

        }
    }
}
