using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using versta_test.Models;

namespace versta_test.Controllers;

public class OrderController : Controller
{
    public IActionResult Order()
    {
        return View();
    }


    public IActionResult OrderCreate()
    {
        return View();
    }


    public IActionResult OrderList()
    {
        return View();
    }
}
