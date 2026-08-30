using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using versta_test.Models;
using versta_test.Data;

namespace versta_test.Pages.Orders;
public class OrdersCreateModel : PageModel
{
    AppDbContext _context;
    public OrdersCreateModel(AppDbContext context)
    {
        _context = context;
    }
  
    [BindProperty]
    public OrderViewModel Input { get; set; } = null!;


    public string SuccessMessage { get; set; }

    public void OnGet()
    {
      
    }

    // Обработчик POST-запроса
    public async Task<IActionResult> OnPostAsync()
    {
    
        // if (!ModelState.IsValid)
        // {
       
        //     return Page(); 
        // }
    Console.WriteLine($"Input is null: {Input == null}");
    
    if (Input != null)
    {
        Console.WriteLine($"SenderCity: '{Input.SenderCity}'");
        Console.WriteLine($"SenderAddress: '{Input.SenderAddress}'");
        Console.WriteLine($"RecipientCity: '{Input.RecipientCity}'");
        Console.WriteLine($"RecipientAddress: '{Input.RecipientAddress}'");
        Console.WriteLine($"CargoMass: {Input.CargoMass}");
        Console.WriteLine($"DateOfReceiving: {Input.DateOfReceiving}");
    }

        var order = new Order()
        {
            RecipientAddress = Input.RecipientAddress,
            
            RecipientCity = Input.RecipientCity,

            SenderAddress = Input.SenderAddress,

            SenderCity = Input.SenderCity,
            
            DateOfReceiving = Input.DateOfReceiving,

            CargoMass = Input.CargoMass
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
   
        return RedirectToPage(); 
    }
}