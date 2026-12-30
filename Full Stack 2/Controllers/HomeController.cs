using Microsoft.AspNetCore.Mvc;

namespace Full_Stack_2.Controllers;

public class HomeController : Controller
{
    [Route("Home/Erro")]
    public IActionResult Erro() => View();
}
