using BelanjaYuk.WebClient.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Net;

namespace BelanjaYuk.WebClient.Controllers
{
    public class AccountController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _apiBaseUrl;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AccountController(IHttpClientFactory httpClientFactory,
                                 IConfiguration configuration,
                                 IHttpContextAccessor httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory;
            _apiBaseUrl = configuration.GetValue<string>("ApiBaseUrl")
                          ?? "https://localhost:7001";
            _httpContextAccessor = httpContextAccessor;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (!string.IsNullOrEmpty(_httpContextAccessor.HttpContext?.Session.GetString("UserId")))
            {
                return RedirectToAction("Index", "Home");
            }

            if (TempData["SuccessMessage"] != null)
            {
                ViewData["SuccessMessage"] = TempData["SuccessMessage"];
            }
            return View(new LoginViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var client = _httpClientFactory.CreateClient();
            var response = await client.PostAsJsonAsync($"{_apiBaseUrl}/api/Auth/login", model);

            if (response.IsSuccessStatusCode)
            {
                var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponseViewModel>();

                if (loginResponse?.User != null && !string.IsNullOrEmpty(loginResponse.Token))
                {
                    var session = _httpContextAccessor.HttpContext?.Session;
                    session?.SetString("AuthToken", loginResponse.Token);
                    session?.SetString("UserId", loginResponse.User.IdUser);
                    session?.SetString("UserName", loginResponse.User.UserName);
                    session?.SetString("Email", loginResponse.User.Email);

                    if (loginResponse.SellerInfo != null)
                    {
                        session?.SetString("SellerName", loginResponse.SellerInfo.StoreName);
                        session?.SetString("IdUserSeller", loginResponse.SellerInfo.IdUserSeller);
                    }

                    return RedirectToAction("Index", "Home");
                }

                ViewData["ErrorMessage"] = "Gagal memproses data login.";
                return View(model);
            }
            else
            {
                string errorMessage = "Login gagal. Silakan coba lagi.";
                if (response.StatusCode == HttpStatusCode.Unauthorized || response.StatusCode == HttpStatusCode.BadRequest)
                {
                    try
                    {
                        var errorJson = await response.Content.ReadAsStringAsync();
                        var errorDoc = JsonDocument.Parse(errorJson);
                        if (errorDoc.RootElement.TryGetProperty("message", out var messageElement))
                        {
                            errorMessage = messageElement.GetString() ?? errorMessage;
                        }
                    }
                    catch { Exception e; }
                }

                ViewData["ErrorMessage"] = errorMessage;
                return View(model);
            }
        }

        [HttpGet]
        public IActionResult Logout()
        {
            _httpContextAccessor.HttpContext?.Session.Clear();

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (!string.IsNullOrEmpty(_httpContextAccessor.HttpContext?.Session.GetString("UserId")))
            {
                return RedirectToAction("Index", "Home");
            }

            return View(new RegisterViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var client = _httpClientFactory.CreateClient();

            var apiModel = new
            {
                FullName = (model.Firstname + " " + model.LastName).Trim(),
                model.Username,
                model.Email,
                model.PhoneNumber,
                model.Password,
                model.ConfirmPassword,
                model.DOB,
                model.IdGender,
                FullAddress = model.AlamatLengkap,
                Province = model.Provinsi,
                City = model.Kota,
                District = model.Kecamatan,
                PostalCode = model.KodePos
            };

            var response = await client.PostAsJsonAsync($"{_apiBaseUrl}/api/Auth/register", apiModel);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Registrasi berhasil! Silakan masuk.";
                return RedirectToAction("Login");
            }
            else
            {
                string errorMessage = "Registrasi gagal. Silakan coba lagi.";
                var errorContent = await response.Content.ReadAsStringAsync();

                try
                {
                    var errorDoc = JsonDocument.Parse(errorContent);
                    if (errorDoc.RootElement.TryGetProperty("errors", out var errorsElement))
                    {
                        var errorMessages = new List<string>();
                        foreach (var property in errorsElement.EnumerateObject())
                        {
                            foreach (var error in property.Value.EnumerateArray())
                            {
                                errorMessages.Add(error.GetString() ?? "");
                            }
                        }
                        errorMessage = string.Join(" ", errorMessages);
                    }
                    else if (errorDoc.RootElement.TryGetProperty("message", out var messageElement))
                    {
                        errorMessage = messageElement.GetString() ?? errorMessage;
                    }
                }
                catch
                {
                    if (!string.IsNullOrEmpty(errorContent))
                    {
                        errorMessage = errorContent;
                    }
                }

                ViewData["ErrorMessage"] = errorMessage;
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var userId = _httpContextAccessor.HttpContext?.Session.GetString("UserId");

            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login");
            }

            var client = _httpClientFactory.CreateClient();
            UserProfileViewModel? profile = null;

            try
            {
                var response = await client.GetAsync($"{_apiBaseUrl}/api/Users/{userId}");

                if (response.IsSuccessStatusCode)
                {
                    profile = await response.Content.ReadFromJsonAsync<UserProfileViewModel>();
                }
                else
                {
                    ViewBag.ErrorMessage = "Gagal memuat profil.";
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

            return View(profile ?? new UserProfileViewModel());
        }

        [HttpGet]
        public IActionResult Settings()
        {
            var userId = _httpContextAccessor.HttpContext?.Session.GetString("UserId");

            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login");
            }

            return View();
        }
    }
}