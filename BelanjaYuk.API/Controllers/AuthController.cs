using BelanjaYuk.API.Data;
using BelanjaYuk.API.Models;
using BelanjaYuk.API.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace BelanjaYuk.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly BelanjaYukContext _context;

        public AuthController(BelanjaYukContext context)
        {
            _context = context;
        }

        // REGISTER
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (await _context.MsUsers.AnyAsync(u => u.Email == model.Email))
                return Conflict(new { message = "Email sudah terdaftar." });

            if (await _context.MsUsers.AnyAsync(u => u.PhoneNumber == model.PhoneNumber))
                return Conflict(new { message = "Nomor HP sudah terdaftar." });

            if (await _context.MsUsers.AnyAsync(u => u.UserName == model.UserName))
                return Conflict(new { message = "Username sudah terdaftar." });

            string firstName = model.FullName?.Trim() ?? "";
            string lastName = "";

            if (!string.IsNullOrEmpty(model.FullName))
            {
                var parts = model.FullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length == 1)
                {
                    firstName = parts[0];
                }
                else
                {
                    firstName = parts[0];
                    lastName = parts[^1];
                }
            }

            var nextUserId = await GenerateNextUserId();

            var newUser = new MsUser
            {
                IdUser = nextUserId,
                UserName = model.UserName,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                FirstName = firstName,
                LastName = lastName,
                DOB = model.DOB,
                IdGender = model.IdGender,
                DateIn = DateTime.Now,
                IsActive = true
            };

            var hashedPassword = ComputeSha256Hash(model.Password);

            var userPassword = new MsUserPassword
            {
                IdUserPassword = Guid.NewGuid().ToString(),
                IdUser = newUser.IdUser,
                PasswordHashed = hashedPassword,
                DateIn = DateTime.Now,
                IsActive = true
            };

            if (!string.IsNullOrEmpty(model.FullAddress))
            {
                var address = new TrHomeAddress
                {
                    IdHomeAddress = Guid.NewGuid().ToString(),
                    IdUser = newUser.IdUser,
                    Provinsi = model.Province,
                    KotaKabupaten = model.City,
                    Kecamatan = model.District,
                    KodePos = model.PostalCode,
                    HomeAddressDesc = model.FullAddress,
                    IsPrimaryAddress = true,
                    DateIn = DateTime.Now,
                    IsActive = true
                };
                await _context.TrHomeAddresses.AddAsync(address);
            }

            await _context.MsUsers.AddAsync(newUser);
            await _context.MsUserPasswords.AddAsync(userPassword);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Registrasi berhasil.",
                user = new
                {
                    newUser.IdUser,
                    newUser.UserName,
                    newUser.Email,
                    newUser.PhoneNumber
                }
            });
        }

        // LOGIN
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _context.MsUsers
                .Include(u => u.UserPassword)
                .Include(u => u.UserSeller)
                .FirstOrDefaultAsync(u =>
                    u.Email == model.EmailOrPhone ||
                    u.PhoneNumber == model.EmailOrPhone);

            if (user == null)
                return Unauthorized(new { message = "Email atau nomor HP tidak terdaftar." });

            if (user.UserPassword == null)
                return Unauthorized(new { message = "Kata sandi salah." });

            var hashedInput = ComputeSha256Hash(model.Password);

            if (hashedInput != user.UserPassword.PasswordHashed)
                return Unauthorized(new { message = "Kata sandi salah." });

            var token = Guid.NewGuid().ToString();

            object? sellerInfo = null;
            if (user.UserSeller != null && user.UserSeller.IsActive == true)
            {
                sellerInfo = new
                {
                    IdUserSeller = user.UserSeller.IdUserSeller,
                    StoreName = user.UserSeller.StoreName
                };
            }
            return Ok(new
            {
                message = "Login sukses",
                token,
                user = new
                {
                    user.IdUser,
                    user.Email,
                    user.PhoneNumber,
                    user.UserName
                },
                sellerInfo 
            });
        }
        private string ComputeSha256Hash(string input)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
            var builder = new StringBuilder();
            foreach (var b in bytes)
                builder.Append(b.ToString("x2"));
            return builder.ToString();
        }

        private async Task<string> GenerateNextUserId()
        {
         
            var lastUserId = await _context.MsUsers
                .Where(u => u.IdUser.StartsWith("USR"))
                .OrderByDescending(u => u.IdUser)
                .Select(u => u.IdUser)
                .FirstOrDefaultAsync();

            int nextNumber = 1;

            if (!string.IsNullOrEmpty(lastUserId) && lastUserId.Length >= 6)
            {
                var numberPart = lastUserId.Substring(3);

                if (int.TryParse(numberPart, out int lastNumber))
                {
                    nextNumber = lastNumber + 1;
                }
            }

            return $"USR{nextNumber:D3}";
        }
    }
}
