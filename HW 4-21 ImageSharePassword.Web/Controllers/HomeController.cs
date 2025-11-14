using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using HW_4_21_ImageSharePassword.Web.Models;
using HW_4_21_ImageSharePassword.Data;
using System.Text.Json;

namespace HW_4_21_ImageSharePassword.Web.Controllers;

public class HomeController : Controller
{
    private IWebHostEnvironment _webHostEnvironment;
    private string _connectionString = @"Data Source=.\sqlexpress; Initial Catalog=Images;Integrated Security=True;Trust Server Certificate=true;";


    public HomeController(IWebHostEnvironment webHostEnvironment)
    {
        _webHostEnvironment = webHostEnvironment;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Upload(IFormFile imageFile, string password)
    {
        var fileName = $"{Guid.NewGuid()}-{imageFile.FileName}";
        var fullImagePath = Path.Combine(_webHostEnvironment.WebRootPath, "images", fileName);

        using FileStream fs = new FileStream(fullImagePath, FileMode.Create);
        imageFile.CopyTo(fs);
        var repo = new ImageRepository(_connectionString);
        var img = new Image { ImageLocation = fileName };
        img.Password = password;
        repo.AddImage(img);

        var vm = new UploadViewModel();
        vm.Password = password;
        vm.ImageId = img.Id;

        return View(vm);
    }

    public IActionResult ViewImage(int id, string password)
    {
        var myImages = HttpContext.Session.Get<Dictionary<int, int>>("myImages");
        var vm = new ViewImageViewModel();
        vm.Id = id;
        if (myImages != null)
        {
            if (myImages.ContainsKey(id))
            {
                vm.Contains = true;
                myImages[id] += 1;
                vm.Views = myImages[id];
            }
        }


        HttpContext.Session.Set<Dictionary<int, int>>("myImages", myImages);
        var repo = new ImageRepository(_connectionString);

        vm.ImageLocation = repo.GetImage(id).ImageLocation;
        return View(vm);
    }

    [HttpPost]
    public IActionResult ViewImage(string password, int id)
    {
        var repo = new ImageRepository(_connectionString);
        var vm = new ViewImageViewModel();
        vm.Id = id;

        if (password != repo.GetImage(id).Password)
        {
            vm.PasswordIncorrect = true;
            return View(vm);
        }

        var myImages = HttpContext.Session.Get<Dictionary<int, int>>("myImages");
        if (myImages == null)
        {
            myImages = new Dictionary<int, int>();
        }

        if (!myImages.ContainsKey(id))
        {
            myImages.Add(id, 0);
        }

        HttpContext.Session.Set<Dictionary<int, int>>("myImages", myImages);

        return Redirect($"/home/viewimage?id={id}");
    }

}

public static class SessionExtensions
{
    public static void Set<T>(this ISession session, string key, T value)
    {
        session.SetString(key, JsonSerializer.Serialize(value));
    }

    public static T Get<T>(this ISession session, string key)
    {
        string value = session.GetString(key);

        return value == null ? default(T) :
            JsonSerializer.Deserialize<T>(value);
    }
}
