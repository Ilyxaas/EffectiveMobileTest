using WebApplication1.Services;

namespace WebApplication2.Services;

/// <summary>
/// Сервис для работы с рекламными пространствами
/// </summary>

public class PlaceServices : IPlaceServices
{
    private const string NameSeparate = ":";

    private List<(Node? node, string name)> _places = [];
    
    /// <summary>
    /// Метод загрузки из файла
    /// </summary>
    /// <param name="file">файл</param>
    public async Task LoadFromFile(IFormFile file)
    {
        _places = new();
        using (var stream = file.OpenReadStream())
        using (var reader = new StreamReader(stream))
        {
            string? line;
            while ((line = await reader.ReadLineAsync()) != null)
            {
                
              var temp = line.Split(NameSeparate);
              var newPlace = (new Node(temp[1]), temp[0]);
              Console.WriteLine(temp[0]);
              _places.Add(newPlace);
            }
        }
    }
    /// <summary>
    /// Метод поиска.
    /// Для поиска разбиваем Url на элементы и делаем поисх
    /// </summary>
    /// <param name="url"></param>
    /// <returns>List строк - название площадки</returns>
    public async Task<List<string>> FindByUrl(string url)
    {
        List<string> result = new();
        Queue<string> queue = new();
        if (url == "/")
        {
            queue.Enqueue("/");
        }
        else
        {
            var arr = url.Split('/');
            for (int i = 1; i < arr.Length; i++)
            {
                queue.Enqueue($"/{arr[i]}");
            }
        }
        foreach (var place in _places)
        { 
            if (place.node is not null)
                if (place.node.Find(new Queue<string>(queue), place.node))
                    result.Add(place.name);
        }
        return result;
    }
}