using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Ex3.Models;

namespace Ex3.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly AppDbContext _db;

        public LoginModel(AppDbContext db)
        {
            _db = db;
        }

        [BindProperty]
        public string UserName { get; set; } = "";

        [BindProperty]
        public string Password { get; set; } = "";

        public string Msg { get; set; } = "";

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            // ki?m tra r?ng
            if (string.IsNullOrWhiteSpace(UserName) ||
                string.IsNullOrWhiteSpace(Password))
            {
                Msg = "Please enter Username and Password";
                return Page();
            }

            // ki?m tra ??ng nh?p
            var user = _db.Users.FirstOrDefault(x =>
                x.UserName == UserName &&
                x.Password == Password &&
                x.Lock == false);

            // ?úng tài kho?n
            if (user != null)
            {
                HttpContext.Session.SetString("user", user.UserName);
                return RedirectToPage("/Items/Index");
            }

            // sai tài kho?n
            Msg = "Invalid Username or Password";
            return Page();
        }
    }
}