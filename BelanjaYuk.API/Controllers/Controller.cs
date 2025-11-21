using BelanjaYuk.API.Data;
using BelanjaYuk.API.DTOs; // <--- DITAMBAHKAN (PENTING)
using BelanjaYuk.API.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;


namespace BelanjaYuk.API.Controllers
{

    //CATEGORY CONTROLLER
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly BelanjaYukContext _context;

        public CategoriesController(BelanjaYukContext context)
        {
            _context = context;
        }

        // GET: api/Categories
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LtCategory>>> GetCategories()
        {
            return await _context.LtCategories
                .ToListAsync();
        }

        // GET: api/Categories/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<LtCategory>> GetCategory(string id)
        {
            var category = await _context.LtCategories.FindAsync(id);

            return category;
        }

        // POST: api/Categories
        [HttpPost]
        public async Task<ActionResult<LtCategory>> PostCategory(LtCategory category)
        {
            category.IdCategory = Guid.NewGuid().ToString();
            category.DateIn = DateTime.Now;
            category.IsActive = true;

            _context.LtCategories.Add(category);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCategory), new { id = category.IdCategory }, category);
        }

        // PUT: api/Categories/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCategory(string id, LtCategory category)
        {
            if (id != category.IdCategory)
            {
                return BadRequest();
            }

            category.DateUp = DateTime.Now;
            _context.Entry(category).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CategoryExists(id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        // DELETE: api/Categories/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(string id)
        {
            var category = await _context.LtCategories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            category.IsActive = false;
            category.DateUp = DateTime.Now;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CategoryExists(string id)
        {
            return _context.LtCategories.Any(e => e.IdCategory == id);
        }
    }


    //PRODUCTS CONTROLLER
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly BelanjaYukContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductsController(BelanjaYukContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpPost]
        public async Task<IActionResult> PostProduct([FromForm] ProductCreateDto productDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var seller = await _context.MsUserSellers.FindAsync(productDto.IdUserSeller);
                    if (seller == null)
                    {
                        return NotFound(new { message = "Seller tidak ditemukan." });
                    }

                    decimal nominalDiscount = 0;
                    if (productDto.DiscountPercentage > 0)
                    {
                        nominalDiscount = productDto.Price * (productDto.DiscountPercentage / 100m);
                    }

                    var newProduct = new MsProduct
                    {
                        IdProduct = Guid.NewGuid().ToString(),
                        IdUserSeller = productDto.IdUserSeller,
                        ProductName = productDto.ProductName,
                        ProductDesc = productDto.ProductDesc,
                        Price = productDto.Price,
                        Discount = nominalDiscount,
                        IdCategory = productDto.IdCategory,
                        Stock = productDto.Stock,
                        DateIn = DateTime.Now,
                        IsActive = true,
                        UserIn = seller.IdUser
                    };
                   
                    Console.WriteLine($"File count: {Request.Form.Files.Count}");
                    if (Request.Form.Files.Any())
                    {
                        var webRoot = Path.Combine(_webHostEnvironment.ContentRootPath, "..\\BelanjaYuk.WebClient\\wwwroot");
                        //Console.WriteLine("FGYVAHFAHGSDVASGVHASVDHBGDVHABSDGYVHABSGDVAHBDGH");
                        //Console.WriteLine(_webHostEnvironment.WebRootPath);
                        string uploadPath = Path.Combine(webRoot, "upload");
                        Console.WriteLine(uploadPath);
                        if (!Directory.Exists(uploadPath))
                        {
                            Directory.CreateDirectory(uploadPath);
                        }

                        foreach (var file in Request.Form.Files)
                        {
                            if (file.Length > 0)
                            {
                                string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                                string filePath = Path.Combine(uploadPath, uniqueFileName);

                                using (var stream = new FileStream(filePath, FileMode.Create))
                                {
                                    await file.CopyToAsync(stream);
                                }

                                var relativePath = "/upload/" + uniqueFileName;

                                var newImage = new TrProductImages
                                {
                                    IdProductImages = Guid.NewGuid().ToString(),
                                    IdProduct = newProduct.IdProduct,
                                    ProductImage = relativePath,
                                    DateIn = DateTime.Now,
                                    IsActive = true,
                                    UserIn = seller.IdUser
                                };
                                newProduct.ProductImages.Add(newImage);
                            }
                        }
                    }
                    _context.MsProducts.Add(newProduct);
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return CreatedAtAction(nameof(GetProduct), new { id = newProduct.IdProduct }, newProduct);
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    _context.ChangeTracker.Clear();
                    return StatusCode(500, new { message = "Gagal menyimpan ke database." + ex, error = ex.InnerException?.Message ?? ex.Message });
                }
            }
        }

        // GET: api/Products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MsProduct>>> GetProducts()
        {
            return await _context.MsProducts
                .Include(p => p.Category)
                .Include(p => p.UserSeller)
                .Include(p => p.ProductImages)
                .Where(p => p.IsActive == true)
                .ToListAsync();
        }

        // GET: api/Products/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<MsProduct>> GetProduct(string id)
        {
            var product = await _context.MsProducts
                .Include(p => p.Category)
                .Include(p => p.UserSeller)
                .Include(p => p.ProductImages)
                .FirstOrDefaultAsync(p => p.IdProduct == id);

            if (product == null || product.IsActive != true)
            {
                return NotFound();
            }

            return product;
        }

        // GET: api/Products/category/{categoryId}
        [HttpGet("category/{categoryId}")]
        public async Task<ActionResult<IEnumerable<MsProduct>>> GetProductsByCategory(string categoryId)
        {
            return await _context.MsProducts
                .Include(p => p.Category)
                .Include(p => p.UserSeller)
                .Include(p => p.ProductImages)
                .Where(p => p.IdCategory == categoryId && p.IsActive == true)
                .ToListAsync();
        }

        // GET: api/Products/seller/{sellerId}
        [HttpGet("seller/{sellerId}")]
        public async Task<ActionResult<IEnumerable<MsProduct>>> GetProductsBySeller(string sellerId)
        {
            return await _context.MsProducts
                .Include(p => p.Category)
                .Include(p => p.UserSeller)
                .Include(p => p.ProductImages)
                .Where(p => p.IdUserSeller == sellerId && p.IsActive == true)
                .ToListAsync();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutProduct(string id, [FromForm] ProductCreateDto productDto)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var productToUpdate = await _context.MsProducts
                .Include(p => p.ProductImages)
                .FirstOrDefaultAsync(p => p.IdProduct == id);

            if (productToUpdate == null)
            {
                return NotFound(new { message = "Produk tidak ditemukan." });
            }

            var imagesToDeleteJson = Request.Form["ImagesToDelete"].FirstOrDefault();
            var imagesToDelete = string.IsNullOrEmpty(imagesToDeleteJson)
                ? new List<string>()
                : JsonSerializer.Deserialize<List<string>>(imagesToDeleteJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    
                    productToUpdate.ProductName = productDto.ProductName;
                    productToUpdate.ProductDesc = productDto.ProductDesc;
                    productToUpdate.Price = productDto.Price;
                    productToUpdate.Stock = productDto.Stock;
                    productToUpdate.IdCategory = productDto.IdCategory;

                    productToUpdate.Discount = productDto.Price * (productDto.DiscountPercentage / 100m);
                    productToUpdate.DateUp = DateTime.Now;
                    productToUpdate.UserUp = productToUpdate.UserIn; 

                    if (imagesToDelete != null && imagesToDelete.Any())
                    {
                        foreach (var imageId in imagesToDelete)
                        {
                            var imageToRemove = productToUpdate.ProductImages
                                .FirstOrDefault(img => img.IdProductImages == imageId);

                            if (imageToRemove != null)
                            {
                                _context.TrProductImages.Remove(imageToRemove);

                                var imagePath = Path.Combine(_webHostEnvironment.WebRootPath, imageToRemove.ProductImage.TrimStart('/'));
                                if (System.IO.File.Exists(imagePath))
                                {
                                    System.IO.File.Delete(imagePath);
                                }
                            }
                        }
                    }
                    if (Request.Form.Files.Any())
                    {
                        string uploadPath = Path.Combine(_webHostEnvironment.WebRootPath, "upload");
                        if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);
                        foreach (var file in Request.Form.Files)
                        {
                            string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                            string filePath = Path.Combine(uploadPath, uniqueFileName);
                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }
                            var relativePath = "/upload/" + uniqueFileName;
                            var newImage = new TrProductImages
                            {
                                IdProductImages = Guid.NewGuid().ToString(),
                                IdProduct = productToUpdate.IdProduct,
                                ProductImage = relativePath,
                                DateIn = DateTime.Now,
                                IsActive = true,
                                UserIn = productToUpdate.UserIn
                            };
                            _context.TrProductImages.Add(newImage);
                        }
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return Ok(new { message = "Produk berhasil diperbarui" });
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    _context.ChangeTracker.Clear();
                    return StatusCode(500, new { message = "Gagal menyimpan ke database.", error = ex.InnerException?.Message ?? ex.Message });
                }
            }
        }

        // DELETE: api/Products/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(string id)
        {
            var product = await _context.MsProducts.FindAsync(id);
            if (product == null)
            {
                return NotFound(new { message = "Produk tidak ditemukan." });
            }

            product.IsActive = false;
            product.DateUp = DateTime.Now; 
            foreach (var image in product.ProductImages)
            {
                image.IsActive = false;
                image.DateUp = DateTime.Now;
            }


            try
            {
                await _context.SaveChangesAsync();
                return Ok(new { message = "Produk berhasil dihapus (soft delete)." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Gagal menghapus produk.", error = ex.Message });
            }
        }

        private bool ProductExists(string id)
        {
            return _context.MsProducts.Any(e => e.IdProduct == id);
        }
    }

    //USERS CONTROLLER
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly BelanjaYukContext _context;

        public UsersController(BelanjaYukContext context)
        {
            _context = context;
        }

        // GET: api/Users
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MsUser>>> GetUsers()
        {
            return await _context.MsUsers
                .Include(u => u.Gender)
                .Where(u => u.IsActive == true)
                .ToListAsync();
        }

        // GET: api/Users/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<MsUser>> GetUser(string id)
        {
            var user = await _context.MsUsers
                .Include(u => u.Gender)
                .Include(u => u.UserSeller)
                .Include(u => u.HomeAddresses)
                .FirstOrDefaultAsync(u => u.IdUser == id);

            if (user == null || user.IsActive != true)
            {
                return NotFound();
            }

            return user;
        }

        // POST: api/Users
        [HttpPost]
        public async Task<ActionResult<MsUser>> PostUser(MsUser user)
        {
            user.IdUser = Guid.NewGuid().ToString();
            user.DateIn = DateTime.Now;
            user.IsActive = true;

            _context.MsUsers.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUser), new { id = user.IdUser }, user);
        }

        // PUT: api/Users/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUser(string id, MsUser user)
        {
            if (id != user.IdUser)
            {
                return BadRequest();
            }

            user.DateUp = DateTime.Now;
            _context.Entry(user).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UserExists(id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        // DELETE: api/Users/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _context.MsUsers.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            user.IsActive = false;
            user.DateUp = DateTime.Now;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool UserExists(string id)
        {
            return _context.MsUsers.Any(e => e.IdUser == id);
        }
    }

    //CART CONTROLLER
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly BelanjaYukContext _context;

        public CartController(BelanjaYukContext context)
        {
            _context = context;
        }

        // GET: api/Cart/user/{userId}
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<TrBuyerCart>>> GetUserCart(string userId)
        {
            return await _context.TrBuyerCarts
                .Where(c => c.IdUser == userId && c.IsActive == true)
                .Include(c => c.Product)
                    .ThenInclude(p => p.Category)
                .Include(c => c.Product)
                    .ThenInclude(p => p.ProductImages)
                .Include(c => c.Product)
                    .ThenInclude(p => p.UserSeller)
                .ToListAsync();
        }
        // POST: api/Cart
        [HttpPost]
        public async Task<ActionResult<TrBuyerCart>> AddToCart(CartDto cartDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingCart = await _context.TrBuyerCarts
                .FirstOrDefaultAsync(c => c.IdUser == cartDto.IdUser
                    && c.IdProduct == cartDto.IdProduct
                    && c.IsActive == true);

            if (existingCart != null)
            {
                existingCart.Qty += cartDto.Qty;
                existingCart.DateUp = DateTime.Now;
                await _context.SaveChangesAsync();
                return Ok(existingCart);
            }

            var newCartItem = new TrBuyerCart
            {
                IdBuyerCart = Guid.NewGuid().ToString(),
                IdUser = cartDto.IdUser,
                IdProduct = cartDto.IdProduct,
                Qty = cartDto.Qty,
                DateIn = DateTime.Now,
                IsActive = true
            };

            _context.TrBuyerCarts.Add(newCartItem);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUserCart), new { userId = newCartItem.IdUser }, newCartItem);
        }

        // PUT: api/Cart/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCart(string id, TrBuyerCart cart)
        {
            if (id != cart.IdBuyerCart)
            {
                return BadRequest();
            }

            var cartToUpdate = await _context.TrBuyerCarts.FindAsync(id);
            if (cartToUpdate == null)
            {
                return NotFound();
            }

            cartToUpdate.Qty = cart.Qty;
            cartToUpdate.IsActive = cart.IsActive;
            cartToUpdate.DateUp = DateTime.Now;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return NotFound();
            }

            return NoContent();
        }

        // DELETE: api/Cart/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveFromCart(string id)
        {
            var cart = await _context.TrBuyerCarts.FindAsync(id);
            if (cart == null)
            {
                return NotFound();
            }

            cart.IsActive = false;
            cart.DateUp = DateTime.Now;
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }

    //TRANSACTIONS CONTROLLER
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionsController : ControllerBase
    {
        private readonly BelanjaYukContext _context;
        private readonly ILogger<TransactionsController> _logger;

        public TransactionsController(BelanjaYukContext context, ILogger<TransactionsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/Transactions/user/{userId}
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<TrBuyerTransaction>>> GetUserTransactions(
            string userId,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate)
        {
            var sDate = startDate ?? DateTime.Today;
            var eDate = endDate ?? DateTime.Today;
            eDate = eDate.Date.AddDays(1).AddTicks(-1);

            return await _context.TrBuyerTransactions
                .Include(t => t.Payment)
                .Include(t => t.TransactionDetails)
                    .ThenInclude(td => td.Product)
                        .ThenInclude(p => p.ProductImages)
                .Where(t => t.IdUser == userId &&
                            t.IsActive == true &&
                            t.DateIn >= sDate &&
                            t.DateIn <= eDate)
                .OrderByDescending(t => t.DateIn)
                .ToListAsync();
        }

        // GET: api/Transactions/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<TrBuyerTransaction>> GetTransaction(string id)
        {
            var transaction = await _context.TrBuyerTransactions
                .Include(t => t.Payment)
                .Include(t => t.User)
                .Include(t => t.TransactionDetails)
                    .ThenInclude(td => td.Product)
                        .ThenInclude(p => p.ProductImages)
                .FirstOrDefaultAsync(t => t.IdBuyerTransaction == id);

            if (transaction == null || transaction.IsActive != true)
            {
                return NotFound();
            }

            return transaction;
        }

        // POST: api/Transactions
        [HttpPost]
        public async Task<ActionResult<TrBuyerTransaction>> CreateTransaction(TrBuyerTransaction transaction)
        {
            using (var dbTransaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    transaction.IdBuyerTransaction = Guid.NewGuid().ToString();
                    transaction.DateIn = DateTime.Now;
                    transaction.IsActive = true;

                    foreach (var detail in transaction.TransactionDetails)
                    {
                        detail.IdBuyerTransactionDetail = Guid.NewGuid().ToString();
                        detail.IdBuyerTransaction = transaction.IdBuyerTransaction;
                        detail.DateIn = DateTime.Now;
                        detail.IsActive = true;

                        var product = await _context.MsProducts.FindAsync(detail.IdProduct);
                        if (product == null)
                        {
                            await dbTransaction.RollbackAsync();
                            return NotFound(new { message = $"Produk dengan ID {detail.IdProduct} tidak ditemukan." });
                        }

                        if (product.Stock < detail.Qty)
                        {
                            await dbTransaction.RollbackAsync();
                            return BadRequest(new { message = $"Stok {product.ProductName} tidak mencukupi (sisa {product.Stock}, Anda membeli {detail.Qty})." });
                        }

                        product.Stock -= detail.Qty;
                    }

                    _context.TrBuyerTransactions.Add(transaction);
                    await _context.SaveChangesAsync();

                    await dbTransaction.CommitAsync();

                    return CreatedAtAction(nameof(GetTransaction), new { id = transaction.IdBuyerTransaction }, transaction);
                }
                catch (Exception ex)
                {
                    await dbTransaction.RollbackAsync();
                    _logger.LogError(ex, "Gagal membuat transaksi, stok digulirkan kembali.");
                    return BadRequest(new { message = ex.Message });
                }
            }
        }

        // PUT: api/Transactions/UpdateRating
        [HttpPut("UpdateRating")]
        public async Task<IActionResult> UpdateTransactionDetailRating([FromBody] RatingDto ratingDto)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(new { success = false, message = "Data tidak valid.", errors = ModelState });
            }

            if (!string.IsNullOrEmpty(ratingDto.RatingComment) &&
                (ratingDto.RatingComment.Length < 5 || ratingDto.RatingComment.Length > 1000))
            {
                return BadRequest(new { success = false, message = "Ulasan harus antara 5 dan 1000 karakter jika diisi." });
            }

            var transactionDetail = await _context.TrBuyerTransactionDetails.FindAsync(ratingDto.IdBuyerTransactionDetail);
            if (transactionDetail == null)
            {
                _logger.LogWarning("UpdateRating: TransactionDetail with ID {Id} not found.", ratingDto.IdBuyerTransactionDetail);
                return NotFound(new { success = false, message = "Detail transaksi tidak ditemukan." });
            }

            transactionDetail.Rating = ratingDto.Rating;

            transactionDetail.RatingComment = string.IsNullOrWhiteSpace(ratingDto.RatingComment) ? null : ratingDto.RatingComment.Trim();
            transactionDetail.DateUp = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Ulasan berhasil diperbarui." });
        }
    }

    //SELLER CONTROLLER
    [Route("api/[controller]")]
    [ApiController]
    public class SellerController : ControllerBase
    {
        private readonly BelanjaYukContext _context;
        private readonly ILogger<SellerController> _logger;

        public SellerController(BelanjaYukContext context, ILogger<SellerController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // POST: api/Seller/Register
        [HttpPost("Register")]
        public async Task<IActionResult> RegisterSeller([FromBody] SellerRegisterDto sellerDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { success = false, message = "Data tidak valid.", errors = ModelState });
            }

            var existingSeller = await _context.MsUserSellers
                .FirstOrDefaultAsync(s => s.IdUser == sellerDto.IdUser);

            if (existingSeller != null)
            {
                return Conflict(new { success = false, message = "Anda sudah terdaftar sebagai penjual." });
            }

            var user = await _context.MsUsers.FindAsync(sellerDto.IdUser);
            if (user == null)
            {
                return NotFound(new { success = false, message = "User tidak ditemukan." });
            }

            var newSeller = new MsUserSeller
            {
                IdUserSeller = Guid.NewGuid().ToString(),
                IdUser = sellerDto.IdUser,
                StoreName = sellerDto.StoreName,
                SellerDesc = sellerDto.SellerDesc,
                Address = sellerDto.Address,
                PhoneNumber = sellerDto.PhoneNumber,
                Email = user.Email,
                DateIn = DateTime.Now,
                IsActive = true,
                UserIn = sellerDto.IdUser
            };

            _context.MsUserSellers.Add(newSeller);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Seller baru berhasil dibuat untuk User {UserId}", sellerDto.IdUser);

            return Ok(new { success = true, message = "Toko berhasil dibuat!", seller = newSeller });
        }
    }
    public class CartDto
    {
        [Required]
        public string? IdUser { get; set; }
        [Required]
        public string? IdProduct { get; set; }
        [Required]
        public int? Qty { get; set; }
    }
    public class RatingDto
    {
        [Required]
        public string IdBuyerTransactionDetail { get; set; }
        [Required]
        public string IdProduct { get; set; }
        [Required]
        [Range(1, 5)]
        public int Rating { get; set; }
        public string? RatingComment { get; set; }
    }

    public class SellerRegisterDto
    {
        [Required]
        public string IdUser { get; set; }
        [Required]
        [StringLength(40, MinimumLength = 3)]
        public string StoreName { get; set; }
        [StringLength(13)]
        public string? PhoneNumber { get; set; }
        [Required]
        [StringLength(1000, MinimumLength = 30)]
        public string SellerDesc { get; set; }
        [Required]
        [StringLength(500, MinimumLength = 10)]
        public string Address { get; set; }
    }
    public class ProductCreateDto
    {
        [Required]
        public string IdUserSeller { get; set; }

        [Required]
        [StringLength(100)]
        public string ProductName { get; set; }

        [Required]
        public string IdCategory { get; set; }

        [Required]
        [StringLength(2000)]
        public string ProductDesc { get; set; }

        [Required]
        [Range(1, (double)decimal.MaxValue)]
        public decimal Price { get; set; }

        [Range(0, 99)]
        public decimal DiscountPercentage { get; set; } = 0;

        [Required]
        [Range(0, int.MaxValue)]
        public int Stock { get; set; }
    }

    public class ProductUpdateDto
    {
        [Required]
        public string IdProduct { get; set; }

        [StringLength(100)]
        public string? ProductName { get; set; }

        public string? IdCategory { get; set; }

        [StringLength(2000)]
        public string? ProductDesc { get; set; }

        [Range(1, (double)decimal.MaxValue)]
        public decimal? Price { get; set; } 

        [Range(0, 99)]
        public decimal? DiscountPercentage { get; set; }

        [Range(0, int.MaxValue)]
        public int? Stock { get; set; }

        public List<IFormFile>? NewProductImages { get; set; }

        public List<string>? ImageIdsToDelete { get; set; }
    }
}

