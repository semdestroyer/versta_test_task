using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using versta_test.Models;
using versta_test.Data;

public class OrderCreateModel : PageModel
{
    AppDbContext _context;
    public OrderCreateModel(AppDbContext context)
    {
        _context = context;
    }
    // [BindProperty] обязателен для привязки данных формы при POST-запросе
    [BindProperty]
    public OrderViewModel Input { get; set; }

    // Свойство для отображения результата после успешной отправки
    public string SuccessMessage { get; set; }

    public void OnGet()
    {
        // Инициализация данных при первом открытии страницы (если нужно)
    }

    // Обработчик POST-запроса
    public async Task<IActionResult> OnPost()
    {
        // 1. Проверяем валидность данных
        if (!ModelState.IsValid)
        {

            // Если есть ошибки, возвращаем эту же страницу, чтобы отобразить их
            return Page(); 
        }


        var order = new Order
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
        // 2. Здесь сохраняем данные в БД, отправляем email и т.д.
        // var db = ...;

        // 3. Паттерн PRG (Post-Redirect-Get): 
        // Чтобы при обновлении страницы (F5) браузер не предлагал "Отправить форму повторно",
        // мы перенаправляем пользователя на эту же страницу.
        return RedirectToPage(); 
    }
}