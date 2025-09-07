namespace WebApplication1.Services;

public interface IPlaceServices
{
    Task LoadFromFile(IFormFile file);
    Task<List<string>> FindByUrl(string url);
}