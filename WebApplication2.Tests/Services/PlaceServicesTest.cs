using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using NUnit.Framework;
using WebApplication2.Services;

namespace WebApplication2.Tests.Services;

/// <summary>
/// Тесты для проверки базовой функциональности
/// Файлы могут не прикрепиться в проект. Ссылка может быть относительной для проекта. и устройства.
/// </summary>

[TestFixture]
[TestOf(typeof(PlaceServices))]
public class PlaceServicesTest
{
    
    
    private IFormFile CreateFormFile(string fileName)
    {
        var filePath = Path.Combine(TestContext.CurrentContext.TestDirectory, fileName);
        var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
        return new FormFile(fileStream, 0, fileStream.Length, "file", Path.GetFileName(filePath))
        {
            Headers = new HeaderDictionary(),
            ContentType = "text/plain"
        };
    }

    /// <summary>
    /// Тест на то, что файл создается успешно
    /// </summary>
    [Test]
    public async Task LoadFile()
    {
        var placeServices = new PlaceServices();

        await placeServices.LoadFromFile(CreateFormFile("TestFile.txt"));
        
        Assert.Pass();
    }
    
    /// <summary>
    /// Тест на то, что данные перезаписываются полностью
    /// </summary>
    [Test]
    public async Task LoadFile2()
    {
        var placeServices = new PlaceServices();

        await placeServices.LoadFromFile(CreateFormFile("TestFile.txt"));
        
        await placeServices.LoadFromFile(CreateFormFile("TestFile2.txt"));
        
        Assert.That((await placeServices.FindByUrl("/123")).Count == 0, Is.True);
    }
    
    [Test]
    public async Task FindUrl_1()
    {
        var placeServices = new PlaceServices();
        
        await placeServices.LoadFromFile(CreateFormFile("TestFile2.txt"));
        
        Assert.That((await placeServices.FindByUrl("/gr")).Count == 1, Is.True);
    }
    
    [Test]
    public async Task FindUrl_2()
    {
        var placeServices = new PlaceServices();
        
        await placeServices.LoadFromFile(CreateFormFile("TestFile2.txt"));
        
        Assert.That((await placeServices.FindByUrl("/gr/msk")).Count == 1, Is.True);
    }
    
    [Test]
    public async Task FindUrl_3()
    {
        var placeServices = new PlaceServices();
        
        await placeServices.LoadFromFile(CreateFormFile("TestFile2.txt"));
        
        Assert.That((await placeServices.FindByUrl("/gr/msk/saratov")).Count == 1, Is.True);
    }
    
    [Test]
    public async Task FindUrl_4()
    {
        var placeServices = new PlaceServices();
        
        await placeServices.LoadFromFile(CreateFormFile("TestFile.txt"));
        
        Assert.That((await placeServices.FindByUrl("/ru")).Count == 2, Is.True);
    }
    
    [Test]
    public async Task FindUrl_5()
    {
        var placeServices = new PlaceServices();
        
        await placeServices.LoadFromFile(CreateFormFile("TestFile.txt"));
        
        var res = (await placeServices.FindByUrl("/ru/svrd/revda"));
        
        Assert.That(res.Count == 3, Is.True);
    }
    
    [Test]
    public async Task FindUrl_6()
    {
        var placeServices = new PlaceServices();
        
        await placeServices.LoadFromFile(CreateFormFile("TestFile.txt"));
        
        var res = (await placeServices.FindByUrl("/ru/svrd/revda"));
        
        Assert.That(res.Count == 3, Is.True);
    }
}