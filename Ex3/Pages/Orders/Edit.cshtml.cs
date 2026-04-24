using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Ex3.Models;

namespace Ex3.Pages.Orders
{
    public class EditModel : PageModel
    {
        private readonly Ex3.Models.AppDbContext _context;

        public EditModel(Ex3.Models.AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Order Order { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            Order = await _context.Orders
                .Include(o => o.Agent)
                .Include(o => o.User)
                .FirstOrDefaultAsync(m => m.OrderId == id);

            if (Order == null)
                return NotFound();

            ViewData["AgentId"] = new SelectList(_context.Agents, "AgenId", "AgentName");
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "UserName");

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ViewData["AgentId"] = new SelectList(_context.Agents, "AgenId", "AgentName");
                ViewData["UserId"] = new SelectList(_context.Users, "UserId", "UserName");
                return Page();
            }

            _context.Attach(Order).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

        private bool OrderExists(int id)
        {
            return _context.Orders.Any(e => e.OrderId == id);
        }
    }
}
