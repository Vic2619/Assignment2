using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Ex3.Models;

namespace Ex3.Pages.OrderDetails
{
    public class IndexModel : PageModel
    {
        private readonly Ex3.Models.AppDbContext _context;

        public IndexModel(Ex3.Models.AppDbContext context)
        {
            _context = context;
        }

        public IList<OrderDetail> OrderDetail { get;set; } = default!;

        public async Task OnGetAsync()
        {
            OrderDetail = await _context.OrderDetails
                .Include(o => o.Item)
                .Include(o => o.Order).ToListAsync();
        }
    }
}
