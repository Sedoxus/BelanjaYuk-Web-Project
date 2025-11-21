using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BelanjaYuk.WebClient.Models;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BelanjaYuk.WebClient.Controllers
{
    public class SellerController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _apiBaseUrl;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<SellerController> _logger;

        public SellerController(IHttpClientFactory httpClientFactory, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, ILogger<SellerController> logger)
        {
            _httpClientFactory = httpClientFactory;

            _apiBaseUrl = configuration.GetValue<string>("ApiBaseUrl") ?? "https://localhost:7041";

            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        // GET: /Seller/RegisterSeller
        [HttpGet]
        public IActionResult RegisterSeller()
        {
            var userId = _httpContextAccessor.HttpContext?.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        // POST: /Seller/RegisterSeller
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterSeller(SellerViewModel model)
        {
            var userId = _httpContextAccessor.HttpContext?.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.ErrorMessage = "Data yang Anda masukkan tidak valid. Silakan periksa kembali.";
                return View(model);
            }

            var payload = new
            {
                IdUser = userId,
                StoreName = model.StoreName,
                PhoneNumber = model.PhoneNumber,
                SellerDesc = model.SellerDesc,
                Address = model.Address
            };

            var client = _httpClientFactory.CreateClient();
            try
            {
                var response = await client.PostAsJsonAsync($"{_apiBaseUrl}/api/Seller/Register", payload);

                if (response.IsSuccessStatusCode)
                {
                    using var jsonDoc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                    var sellerElement = jsonDoc.RootElement.GetProperty("seller");
                    var storeName = sellerElement.GetProperty("storeName").GetString();
                    var idUserSeller = sellerElement.GetProperty("idUserSeller").GetString();

                    _httpContextAccessor.HttpContext.Session.SetString("SellerName", storeName ?? "Toko Saya");
                    _httpContextAccessor.HttpContext.Session.SetString("IdUserSeller", idUserSeller ?? "");

                    TempData["SuccessMessage"] = "Toko Anda berhasil dibuat!";
                    return RedirectToAction("Dashboard");
                }
                else
                {
                    var errorJson = await response.Content.ReadAsStringAsync();
                    using var errorDoc = JsonDocument.Parse(errorJson);
                    var errorMessage = errorDoc.RootElement.TryGetProperty("message", out var msg) ? msg.GetString() : "Terjadi kesalahan saat mendaftar.";

                    _logger.LogWarning("Gagal mendaftar seller: {StatusCode} - {Error}", response.StatusCode, errorMessage);
                    ViewBag.ErrorMessage = errorMessage;
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saat memanggil API RegisterSeller");
                ViewBag.ErrorMessage = "Tidak dapat terhubung ke server. Pastikan API berjalan di port 7041.";
                return View(model);
            }
        }

        // GET: /Seller/Dashboard
        [HttpGet]
        public IActionResult Dashboard()
        {
            var userId = _httpContextAccessor.HttpContext?.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.StoreName = _httpContextAccessor.HttpContext?.Session.GetString("SellerName") ?? "Toko Maju Jaya";
            return View();
        }


        // GET: /Seller/Products
        [HttpGet]
        public async Task<IActionResult> Products()
        {
            var idUserSeller = _httpContextAccessor.HttpContext?.Session.GetString("IdUserSeller");
            if (string.IsNullOrEmpty(idUserSeller))
            {
                _logger.LogWarning("User mencoba akses Seller/Products tanpa IdUserSeller di session.");
                TempData["ErrorMessage"] = "Anda harus mendaftar sebagai seller untuk mengakses halaman ini.";
                return RedirectToAction("RegisterSeller");
            }

            ViewBag.StoreName = _httpContextAccessor.HttpContext?.Session.GetString("SellerName") ?? "Toko Saya";
            var products = new List<SellerProductViewModel>();
            var client = _httpClientFactory.CreateClient();

            try
            {
                var response = await client.GetAsync($"{_apiBaseUrl}/api/Products/seller/{idUserSeller}");

                if (response.IsSuccessStatusCode)
                {
                    products = await response.Content.ReadFromJsonAsync<List<SellerProductViewModel>>() ?? new List<SellerProductViewModel>();
                }
                else
                {
                    ViewBag.ErrorMessage = "Gagal memuat data produk dari API.";
                    _logger.LogError("API call /api/Products/seller/{IdUserSeller} failed: {StatusCode}", idUserSeller, response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Tidak dapat terhubung ke server API produk.";
                _logger.LogError(ex, "Error saat memanggil API /api/Products/seller/{IdUserSeller}", idUserSeller);
            }

            ViewBag.StoreName = _httpContextAccessor.HttpContext?.Session.GetString("SellerName") ?? "Toko Saya";
            ViewBag.ApiBaseUrl = _apiBaseUrl;

            return View(products);
        }

        // GET: /Seller/AddProduct
        [HttpGet]
        public async Task<IActionResult> AddProduct()
        {
            var idUserSeller = _httpContextAccessor.HttpContext?.Session.GetString("IdUserSeller");
            if (string.IsNullOrEmpty(idUserSeller))
            {
                _logger.LogWarning("User mencoba akses Seller/AddProduct without IdUserSeller di session.");
                TempData["ErrorMessage"] = "Anda harus mdaftar sebagai seller untuk mengakses halaman ini.";
                return RedirectToAction("RegisterSeller");
            }

            ViewBag.StoreName = _httpContextAccessor.HttpContext?.Session.GetString("SellerName") ?? "Toko Saya";

            var viewModel = new ProductAddViewModel();

            await RepopulateCategoryOptions(viewModel);

            return View(viewModel);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddProduct(ProductAddViewModel model)
        {
            var idUserSeller = _httpContextAccessor.HttpContext?.Session.GetString("IdUserSeller");
            if (string.IsNullOrEmpty(idUserSeller))
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("ModelState tidak valid saat AddProduct.");
                ViewBag.ErrorMessage = "Data yang Anda masukkan tidak valid. Silakan periksa kembali.";
                await RepopulateCategoryOptions(model);
                return View(model);
            }

            var client = _httpClientFactory.CreateClient();
            using var content = new MultipartFormDataContent();

            content.Add(new StringContent(idUserSeller), "IdUserSeller");
            content.Add(new StringContent(model.ProductName), "ProductName");
            content.Add(new StringContent(model.IdCategory), "IdCategory");
            content.Add(new StringContent(model.ProductDesc), "ProductDesc");
            content.Add(new StringContent(model.Price.ToString()), "Price");
            content.Add(new StringContent(model.DiscountPercentage.ToString()), "DiscountPercentage"); 
            content.Add(new StringContent(model.Qty.ToString()), "Stock"); 

            if (model.Images != null && model.Images.Count > 0)
            {
                foreach (var image in model.Images)
                {
                    var streamContent = new StreamContent(image.OpenReadStream());
                    streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(image.ContentType);
                    content.Add(streamContent, "files", image.FileName);
                    //Console.WriteLine(image.FileName);
                }
            }

            try
            {
                var response = await client.PostAsync($"{_apiBaseUrl}/api/Products", content);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Produk baru berhasil ditambahkan!";
                    return RedirectToAction("Products");
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogWarning("API call /api/Products (multipart) failed: {StatusCode} - {Error}", response.StatusCode, errorContent);

                    try
                    {
                        using var errorDoc = JsonDocument.Parse(errorContent);
                        var errorMessage = errorDoc.RootElement.TryGetProperty("message", out var msg)
                                           ? msg.GetString()
                                           : "Gagal menyimpan produk.";
                        ViewBag.ErrorMessage = errorMessage;
                    }
                    catch (JsonException)
                    {
                        ViewBag.ErrorMessage = "Terjadi error internal pada server API.";
                    }

                    await RepopulateCategoryOptions(model);
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saat memanggil API AddProduct (multipart)");
                ViewBag.ErrorMessage = "Tidak dapat terhubung ke server. Pastikan API berjalan di port 7041.";
                await RepopulateCategoryOptions(model);
                return View(model);
            }
        }


        private async Task RepopulateCategoryOptions(ProductAddViewModel viewModel)
        {
            var client = _httpClientFactory.CreateClient();
            try
            {
                var categories = await client.GetFromJsonAsync<List<CategoryViewModel>>($"{_apiBaseUrl}/api/Categories") ?? new List<CategoryViewModel>();

                viewModel.CategoryOptions = categories.Select(c => new SelectListItem
                {
                    Value = c.IdCategory,
                    Text = c.CategoryName
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to repopulate categories for AddProduct view.");
                ViewBag.ErrorMessage = "Gagal memuat data kategori. Harap segarkan halaman.";
                viewModel.CategoryOptions = new List<SelectListItem>();
            }
        }
    }
}