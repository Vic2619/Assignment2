using Ex3.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Ex3.Pages.Orders
{
    public class InvoiceModel : PageModel
    {
        private readonly AppDbContext _context;

        public InvoiceModel(AppDbContext context)
        {
            _context = context;
        }

        public Order Order { get; set; }

        public decimal Total { get; set; }

        public IActionResult OnGet(int id)
        {
            Order = _context.Orders
                .Include(o => o.Agent)
                .Include(o => o.User)
                .Include(o => o.OrderDetails)
                    .ThenInclude(d => d.Item)
                .FirstOrDefault(o => o.OrderId == id);

            if (Order == null)
                return RedirectToPage("Index");

            Total = Order.OrderDetails.Sum(x => x.Quantity * x.UnitAmount);

            return Page();
        }
    }
}