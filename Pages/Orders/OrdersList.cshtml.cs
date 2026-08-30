using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using versta_test.Data;
using versta_test.Models;

namespace versta_test.Pages.Orders;

public class OrdersListModel : PageModel
{
    private readonly AppDbContext _context;

    public OrdersListModel(AppDbContext context)
    {
        _context = context;
    }

    public List<Order> Orders { get; set; } = new();

    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    

    public int TotalPages { get; set; }
    public List<int> PageNumbers { get; set; } = new();

    public async Task OnGetAsync(int pageIndex = 1)
    {
        PageIndex = pageIndex;


        var totalOrders = await _context.Orders.CountAsync();

        TotalPages = (int)Math.Ceiling((double)totalOrders / PageSize);
        if (TotalPages == 0) TotalPages = 1; 

        Orders = await _context.Orders
            .OrderByDescending(o => o.CreatedAt)
            .Skip((PageIndex - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        var startPage = Math.Max(1, PageIndex - 2);
        var endPage = Math.Min(TotalPages, PageIndex + 2);
        

        if (TotalPages <= 5)
        {
            startPage = 1;
            endPage = TotalPages;
        }

        PageNumbers = Enumerable.Range(startPage, endPage - startPage + 1).ToList();
    }
}