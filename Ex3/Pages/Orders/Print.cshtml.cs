using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Ex3.Models;
using Microsoft.EntityFrameworkCore;

namespace Ex3.Pages.Orders
{
    public class PrintModel : PageModel
    {
        private readonly AppDbContext _context;

        public PrintModel(AppDbContext context)
        {
            _context = context;
        }

        public Order Order { get; set; }

        public IActionResult OnGet(int id)
        {
            Order = _context.Orders
                .Include(x => x.Agent)
                .Include(x => x.User)
                .Include(x => x.OrderDetails)
                    .ThenInclude(od => od.Item)
                .FirstOrDefault(x => x.OrderId == id);

            if (Order == null)
                return RedirectToPage("Index");

            return Page();
        }
    }
}