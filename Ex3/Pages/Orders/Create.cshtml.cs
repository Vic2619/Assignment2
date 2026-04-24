using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Ex3.Models;

namespace Ex3.Pages.Orders
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;

        public CreateModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Order Order { get; set; } = new Order();

        public IActionResult OnGet()
        {
            LoadData();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            ModelState.Remove("Order.Agent");
            ModelState.Remove("Order.User");

            if (!ModelState.IsValid)
            {
                LoadData();
                return Page();
            }

            Order.OrderDate = DateTime.Now;

            _context.Orders.Add(Order);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

        private void LoadData()
        {
            ViewData["AgentId"] =
                new SelectList(_context.Agents, "AgenId", "AgentName");

            ViewData["UserId"] =
                new SelectList(_context.Users, "UserId", "UserName");
        }
    }
}