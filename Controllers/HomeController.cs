using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using AzureSpookyLogic.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Net.Http;

namespace AzureSpookyLogic.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly BlobServiceClient _blobServiceClient;
        public HomeController(ILogger<HomeController> logger, IHttpClientFactory httpClientFactory, BlobServiceClient blobServiceClient)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
            _blobServiceClient = blobServiceClient;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(SpookyRequset spookyRequset, IFormFile file)
        {
            // http://localhost:7298/api/OnSalesUploadWriteToQueue
            spookyRequset.Id = Guid.NewGuid().ToString();
            using var client = _httpClientFactory.CreateClient();
            var json = JsonConvert.SerializeObject(spookyRequset);
            using (var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json"))
            {
                HttpResponseMessage response = await client.PostAsync("Logic_app_url", content);
                string returnValue = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    string error = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Logic App call failed: {error}");
                }
            }

            if (file != null)
            {
                var fileNmae = spookyRequset.Id + Path.GetExtension(file.FileName);
                BlobContainerClient blobContainerClient = _blobServiceClient.GetBlobContainerClient("logic-app-holder");
                BlobClient blobClient = blobContainerClient.GetBlobClient(fileNmae);

                var httpHeader = new BlobHttpHeaders()
                {
                    ContentType = file.ContentType,
                };

                await blobClient.UploadAsync(file.OpenReadStream(), httpHeader);
            }


            return RedirectToAction(nameof(Index));
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
