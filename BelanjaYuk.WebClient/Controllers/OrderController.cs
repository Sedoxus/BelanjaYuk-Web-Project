using Microsoft.AspNetCore.Mvc;
using BelanjaYuk.WebClient.Models;

namespace BelanjaYuk.WebClient.Controllers
{
    public class OrderController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _apiBaseUrl;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<OrderController> _logger;

        public OrderController(IHttpClientFactory httpClientFactory, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, ILogger<OrderController> logger)
        {
            _httpClientFactory = httpClientFactory;
            _apiBaseUrl = configuration.GetValue<string>("ApiBaseUrl") ?? "https://localhost:7001";
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate)
        {
            var userId = _httpContextAccessor.HttpContext?.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }
            if (!startDate.HasValue)
            {
                startDate = DateTime.Today;
            }
            if (!endDate.HasValue)
            {
                endDate = DateTime.Today;
            }

            ViewBag.StartDate = startDate.Value.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate.Value.ToString("yyyy-MM-dd");

            var client = _httpClientFactory.CreateClient();
            var orders = new List<OrderViewModel>();

            try
            {
                var requestUrl = $"{_apiBaseUrl}/api/Transactions/user/{userId}?startDate={startDate.Value:yyyy-MM-dd}&endDate={endDate.Value:yyyy-MM-dd}";
                var response = await client.GetAsync(requestUrl);

                if (response.IsSuccessStatusCode)
                {
                    orders = await response.Content.ReadFromJsonAsync<List<OrderViewModel>>() ?? new();
                    if (orders.Any())
                    {
                        var sortedOrders = orders.OrderBy(o => o.TransactionDate);
                        var groups = sortedOrders.GroupBy(o => o.TransactionDate.Date);

                        foreach (var group in groups)
                        {
                            int index = 1;
                            foreach (var order in group)
                            {
                                order.InvoiceNumber = $"INV-{order.TransactionDate:yyyyMMdd}-{index:D3}";
                                index++;
                            }
                        }
                    }
                }
                else
                {
                    ViewBag.ErrorMessage = "Gagal memuat riwayat pesanan.";
                    _logger.LogError("API call to get orders failed: {StatusCode}", response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Tidak dapat terhubung ke API: {ex.Message}";
                _logger.LogError(ex, "Error getting order history for user {UserId}", userId);
            }

            return View(orders);
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> SubmitReview([FromBody] SubmitReviewRequest request)
        {
            var userId = _httpContextAccessor.HttpContext?.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return Json(new { success = false, message = "Sesi Anda telah habis. Silakan login kembali." });
            }

            if (request.Rating < 1 || request.Rating > 5)
            {
                return Json(new { success = false, message = "Rating harus antara 1 sampai 5." });
            }

            if (string.IsNullOrWhiteSpace(request.RatingComment))
            {
                return Json(new { success = false, message = "Ulasan tidak boleh kosong." });
            }

            var payload = new
            {
                IdBuyerTransactionDetail = request.IdBuyerTransactionDetail,
                Rating = request.Rating,
                RatingComment = request.RatingComment,
                IdProduct = request.IdProduct
            };

            var client = _httpClientFactory.CreateClient();
            try
            {
                var response = await client.PutAsJsonAsync($"{_apiBaseUrl}/api/Transactions/UpdateRating", payload);

                if (response.IsSuccessStatusCode)
                {
                    return Json(new { success = true, message = "Ulasan berhasil dikirim." });
                }
                else
                {
                    var apiError = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Gagal memperbarui rating di API: {StatusCode} - {Error}", response.StatusCode, apiError);
                    return Json(new { success = false, message = $"Gagal di API: {apiError}" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kesalahan saat submit ulasan untuk {TransactionDetailId}", request.IdBuyerTransactionDetail);
                return Json(new { success = false, message = $"Terjadi kesalahan server: {ex.Message}" });
            }
        }
    }

    public class SubmitReviewRequest
    {
        public string IdBuyerTransactionDetail { get; set; } = string.Empty;
        public string IdProduct { get; set; } = string.Empty;
        public int Rating { get; set; }
        public string RatingComment { get; set; } = string.Empty;
    }
}