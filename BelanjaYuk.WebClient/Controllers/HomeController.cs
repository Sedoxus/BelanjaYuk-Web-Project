using BelanjaYuk.WebClient.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace BelanjaYuk.WebClient.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _apiBaseUrl;

        public HomeController(ILogger<HomeController> logger,
                              IHttpClientFactory httpClientFactory,
                              IConfiguration configuration)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;

            _apiBaseUrl = configuration.GetValue<string>("ApiBaseUrl")
                          ?? "https://localhost:7041";
        }

        public async Task<IActionResult> Index(string? search, string? category)
        {
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"];
            }
            if (TempData["ErrorMessage"] != null)
            {
                ViewBag.ErrorMessage = TempData["ErrorMessage"];
            }

            ViewBag.SearchQuery = search;
            ViewBag.SelectedCategory = category;

            var client = _httpClientFactory.CreateClient();
            List<ProductHomeViewModel> products = new();

            try
            {
                var response = await client.GetAsync($"{_apiBaseUrl}/api/Products");

                if (response.IsSuccessStatusCode)
                {
                    products = await response.Content.ReadFromJsonAsync<List<ProductHomeViewModel>>() ?? new();

                    if (!string.IsNullOrWhiteSpace(category))
                    {
                        products = products
                            .Where(p => p.Category?.CategoryName != null &&
                                       p.Category.CategoryName.Equals(category, System.StringComparison.OrdinalIgnoreCase))
                            .ToList();
                    }

                    if (!string.IsNullOrWhiteSpace(search))
                    {
                        if (search.Any(c => "<>/{}\\'\"".Contains(c)))
                        {
                            ViewBag.ErrorMessage = "Pencarian tidak boleh mengandung karakter khusus.";
                            return View(new List<ProductHomeViewModel>());
                        }

                        var searchLower = search.Trim().ToLower();

                        products = products
                            .Where(p =>
                                (p.ProductName != null && p.ProductName.ToLower().Contains(searchLower)) ||
                                (p.Category?.CategoryName != null && p.Category.CategoryName.ToLower().Contains(searchLower))
                            )
                            .ToList();
                    }
                }
                else
                {
                    _logger.LogWarning("API returned non-success code: {StatusCode}", response.StatusCode);
                    ViewBag.ErrorMessage = "Gagal memuat produk. Coba lagi nanti.";
                }
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Error connecting to API");
                ViewBag.ErrorMessage = "Tidak dapat terhubung ke server API. Pastikan API project sedang berjalan.";
            }

            ViewBag.ApiBaseUrl = _apiBaseUrl;
            ViewBag.SelectedCategory = category;
            return View(products);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new Models.ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}