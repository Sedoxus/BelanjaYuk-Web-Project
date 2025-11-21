using Microsoft.AspNetCore.Mvc;
using BelanjaYuk.WebClient.Models;
using System.Text.Json;


namespace BelanjaYuk.WebClient.Controllers
{
    public class CartController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _apiBaseUrl;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<CartController> _logger;

        public CartController(IHttpClientFactory httpClientFactory,
                                      IConfiguration configuration,
                                      IHttpContextAccessor httpContextAccessor,
                                      ILogger<CartController> logger)
        {
            _httpClientFactory = httpClientFactory;
            _apiBaseUrl = configuration.GetValue<string>("ApiBaseUrl")
                          ?? "https://localhost:7001";
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = _httpContextAccessor.HttpContext?.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var client = _httpClientFactory.CreateClient();
            var mappedCartItems = new List<CartItemViewModel>();

            try
            {
                var response = await client.GetAsync($"{_apiBaseUrl}/api/Cart/user/{userId}");

                if (response.IsSuccessStatusCode)
                {
                    var apiCartItems = await response.Content.ReadFromJsonAsync<List<ApiCartViewModel>>() ?? new();

                    mappedCartItems = apiCartItems.Select(item => new CartItemViewModel
                    {
                        IdCart = item.IdBuyerCart,
                        IdUser = item.IdUser,
                        IdProduct = item.IdProduct,
                        Qty = item.Qty, 
                        ProductName = item.Product?.ProductName ?? "Nama Produk Tidak Ada",
                        CategoryName = item.Product?.Category?.CategoryName ?? "N/A",
                        SellerName = item.Product?.UserSeller?.StoreName ?? "BelanjaYuk",
                        OriginalPrice = item.Product?.Price ?? 0,
                        Discount = item.Product?.Discount ?? 0,
                        FinalPrice = (item.Product?.Price ?? 0) - (item.Product?.Discount ?? 0),

                     
                        Stock = item.Product?.Stock ?? 0,

                        ProductImage = item.Product?.ProductImages?.FirstOrDefault()?.ProductImage
                    }).ToList();
                }
                else
                {
                    ViewBag.ErrorMessage = "Gagal memuat keranjang belanja.";
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Tidak dapat terhubung ke API: {ex.Message}";
            }

            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"];
            }
            if (TempData["ErrorMessage"] != null)
            {
                ViewBag.ErrorMessage = TempData["ErrorMessage"];
            }
            ViewBag.ApiBaseUrl = _apiBaseUrl;
            return View(mappedCartItems);
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(string idProduct)
        {
            var userId = _httpContextAccessor.HttpContext?.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var cartItem = new { IdUser = userId, IdProduct = idProduct, Qty = 1 };
            var client = _httpClientFactory.CreateClient();

            try
            {
                var response = await client.PostAsJsonAsync($"{_apiBaseUrl}/api/Cart", cartItem);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Barang ditambahkan ke keranjang.";
                }
                else
                {
                    string errorMessage = "Gagal menambahkan barang.";
                    var errorContent = await response.Content.ReadAsStringAsync();
                    try
                    {
                        var errorDoc = JsonDocument.Parse(errorContent);
                        if (errorDoc.RootElement.TryGetProperty("errors", out var errorsElement))
                        {
                            errorMessage = errorsElement.EnumerateObject().First().Value.EnumerateArray().First().GetString() ?? errorMessage;
                        }
                        else if (errorDoc.RootElement.TryGetProperty("message", out var messageElement))
                        {
                            errorMessage = messageElement.GetString() ?? errorMessage;
                        }
                    }
                    catch { if (!string.IsNullOrEmpty(errorContent)) errorMessage = errorContent; }
                    TempData["ErrorMessage"] = errorMessage;
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Tidak dapat terhubung ke API: {ex.Message}";
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateQty(string idCart, int newQty)
        {
            var userId = _httpContextAccessor.HttpContext?.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            if (newQty < 1)
            {
                return await Delete(idCart);
            }
            if (newQty > 99)
            {
                TempData["ErrorMessage"] = "Jumlah maksimal adalah 99.";
                return RedirectToAction("Index");
            }

            var client = _httpClientFactory.CreateClient();
            try
            {
                var updateData = new
                {
                    IdBuyerCart = idCart,
                    Qty = newQty,
                    IsActive = true
                };

                var response = await client.PutAsJsonAsync($"{_apiBaseUrl}/api/Cart/{idCart}", updateData);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Jumlah barang diperbarui.";
                }
                else
                {
                    string apiError = await response.Content.ReadAsStringAsync();
                    _logger.LogWarning("API call to update quantity failed: {StatusCode} - {Error}", response.StatusCode, apiError);
                    TempData["ErrorMessage"] = $"Gagal memperbarui: {apiError}";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Tidak dapat terhubung ke API: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(string idCart)
        {
            var userId = _httpContextAccessor.HttpContext?.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var client = _httpClientFactory.CreateClient();
            try
            {
                var response = await client.DeleteAsync($"{_apiBaseUrl}/api/Cart/{idCart}");

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Barang berhasil dihapus.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Gagal menghapus barang.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Tidak dapat terhubung ke API: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> Checkout([FromBody] CheckoutViewModel model)
        {
            var userId = _httpContextAccessor.HttpContext?.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return Json(new { success = false, message = "Sesi Anda telah habis. Silakan login kembali." });
            }

            var client = _httpClientFactory.CreateClient();

            try
            {
                var cartResponse = await client.GetAsync($"{_apiBaseUrl}/api/Cart/user/{userId}");
                if (!cartResponse.IsSuccessStatusCode)
                {
                    return Json(new { success = false, message = "Gagal memuat keranjang. Coba lagi." });
                }

                var allApiCartItems = await cartResponse.Content.ReadFromJsonAsync<List<ApiCartViewModel>>() ?? new();

                var selectedItems = allApiCartItems
                    .Where(item => model.SelectedCartIds.Contains(item.IdBuyerCart))
                    .ToList();

                if (!selectedItems.Any())
                {
                    return Json(new { success = false, message = "Tidak ada item yang dipilih." });
                }

                string paymentId = model.PaymentMethod == "transfer" ? "PAY001" : "PAY004";

                decimal finalPriceTotal = 0;
                var transactionDetails = new List<TransactionDetailPayload>();

                foreach (var item in selectedItems)
                {

                    var itemFinalPrice = (item.Product?.Price ?? 0) - (item.Product?.Discount ?? 0);

                    finalPriceTotal += (itemFinalPrice * item.Qty);

                    transactionDetails.Add(new TransactionDetailPayload
                    {
                        IdBuyerTransactionDetail = Guid.NewGuid().ToString(),
                        IdProduct = item.IdProduct,
                        Qty = item.Qty,
                        PriceOfProduct = item.Product?.Price ?? 0,
                        DiscountProduct = item.Product?.Discount ?? 0
                    });
                }

                var transactionPayload = new TransactionPayload
                {
                    IdBuyerTransaction = Guid.NewGuid().ToString(),
                    IdUser = userId,
                    IdPayment = paymentId,
                    FinalPrice = finalPriceTotal,
                    TransactionDetails = transactionDetails
                };

                var transactionResponse = await client.PostAsJsonAsync($"{_apiBaseUrl}/api/Transactions", transactionPayload);

                if (!transactionResponse.IsSuccessStatusCode)
                {
                    var apiError = await transactionResponse.Content.ReadAsStringAsync();
                    _logger.LogError("Gagal membuat transaksi API: {error}", apiError);
                    if (apiError.Contains("validation errors"))
                    {
                        return Json(new { success = false, message = $"Gagal checkout: Validasi backend gagal." });
                    }
                    return Json(new { success = false, message = $"Gagal checkout: {apiError}" });
                }

                foreach (var item in selectedItems)
                {
                    _ = client.DeleteAsync($"{_apiBaseUrl}/api/Cart/{item.IdBuyerCart}");
                }

                return Json(new { success = true, redirectUrl = Url.Action("Index", "Order") });

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kesalahan saat proses checkout");
                return Json(new { success = false, message = $"Terjadi kesalahan server: {ex.Message}" });
            }
        }
    }
}
