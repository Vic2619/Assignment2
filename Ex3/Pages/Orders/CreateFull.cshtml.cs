using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Ex3.Models;

namespace Ex3.Pages.Orders
{
    public class CreateFullModel : PageModel
    {
        private readonly AppDbContext _context;

        public CreateFullModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Order Order { get; set; }

        [BindProperty]
        public List<int> itemId { get; set; }

        [BindProperty]
        public List<int> qty { get; set; }

        public IActionResult OnGet()
        {
            ViewData["AgentId"] = new SelectList(_context.Agents, "AgenId", "AgentName");
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "UserName");

            return Page();
        }

        public IActionResult OnPost()
        {
            Order.OrderDate = System.DateTime.Now;

            _context.Orders.Add(Order);
            _context.SaveChanges();

            for (int i = 0; i < itemId.Count; i++)
            {
                var detail = new OrderDetail
                {
                    OrderId = Order.OrderId,
                    ItemId = itemId[i],
                    Quantity = qty[i],
                    UnitAmount = 0
                };

                _context.OrderDetails.Add(detail);
            }

            _context.SaveChanges();

            return RedirectToPage("/Orders/Index");
        }
    }
}