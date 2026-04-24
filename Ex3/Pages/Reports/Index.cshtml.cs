using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Ex3.Models;

namespace Ex3.Pages.Reports
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _db;

        public IndexModel(AppDbContext db)
        {
            _db = db;
        }

        // DATA
        public List<dynamic> BestItems { get; set; }
        public List<dynamic> FilterByUser { get; set; }
        public List<dynamic> FilterByItem { get; set; }

        public List<User> Users { get; set; }
        public List<Item> Items { get; set; }

        // SELECTED VALUE (giữ dropdown)
        [BindProperty(SupportsGet = true)]
        public int? SelectedUserId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? SelectedItemId { get; set; }

        public void OnGet()
        {
            // Load dropdown
            Users = _db.Users.ToList();
            Items = _db.Items.ToList();

            // ================= BEST ITEMS =================
            BestItems = _db.OrderDetails
                .GroupBy(x => x.Item.ItemName)
                .Select(g => new
                {
                    ItemName = g.Key,
                    TotalQty = g.Sum(x => x.Quantity)
                })
                .OrderByDescending(x => x.TotalQty)
                .Take(5)
                .ToList<dynamic>();

            // ================= FILTER BY USER =================
            if (SelectedUserId.HasValue)
            {
                FilterByUser = _db.OrderDetails
                    .Where(x => x.Order.UserId == SelectedUserId)
                    .Select(x => new
                    {
                        UserName = x.Order.User.UserName,
                        ItemName = x.Item.ItemName,
                        Quantity = x.Quantity
                    })
                    .ToList<dynamic>();
            }
            else
            {
                FilterByUser = new List<dynamic>();
            }

            // ================= FILTER BY ITEM =================
            if (SelectedItemId.HasValue)
            {
                FilterByItem = _db.OrderDetails
                    .Where(x => x.ItemId == SelectedItemId)
                    .Select(x => new
                    {
                        UserName = x.Order.User.UserName,
                        ItemName = x.Item.ItemName,
                        Quantity = x.Quantity
                    })
                    .ToList<dynamic>();
            }
            else
            {
                FilterByItem = new List<dynamic>();
            }
        }
    }
}