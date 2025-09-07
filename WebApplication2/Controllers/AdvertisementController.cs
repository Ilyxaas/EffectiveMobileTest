using Microsoft.AspNetCore.Mvc;
using WebApplication1.Services;

namespace WebApplication2.Controllers;

[ApiController]
[Route("api/[controller]/")]
public class AdvertisementController : Controller
{
    private readonly IPlaceServices _placeServices;
    public AdvertisementController(IPlaceServices placeServices)
    {
        _placeServices = placeServices;
    }
    
    /// <summary>
    /// Обработчик файлов
    /// </summary>
    /// <param name="file">файл вида .txt</param>
    /// <returns>200 если все успешно</returns>
    [HttpPost("load-from-file")]
    public async Task<IActionResult> LoadFromFile(IFormFile file)
    {
        if (file.ContentType != "text/plain")
            return BadRequest("File Type is not Correct");
        try
        {
            await _placeServices.LoadFromFile(file);
            return Ok();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return BadRequest("Error");
        }
        
    }

    [HttpGet("get-places")]
    public async Task<IActionResult> GetPlaces(string address)
    {
        try
        {
            return Ok(_placeServices.FindByUrl(address));
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return BadRequest("Error");
        }
        
    }
}