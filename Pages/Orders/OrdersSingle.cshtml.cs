using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using versta_test.Data;
using versta_test.Models;

namespace versta_test.Pages.Orders;

public class OrdersSingleModel : PageModel
{
    private readonly AppDbContext _context;

    public OrdersSingleModel(AppDbContext context)
    {
        _context = context;
    }

    public Order OrderSingle { get; set; } = new();

    public async Task OnGetAsync(int id)
    {
        OrderSingle = await _context.Orders
            .Where(o => o.Id == id)
            .FirstAsync();
    }
}