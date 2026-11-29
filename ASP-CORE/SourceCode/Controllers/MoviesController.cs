using _31241024731_MaTuanKiet.Extension;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using _31241024731_MaTuanKiet.Data;
using _31241024731_MaTuanKiet.Models;

namespace _31241024731_MaTuanKiet.Controllers
{
    public class MoviesController : Controller
    {
        private const string ShoppingCartKey = "ShoppingCart";

        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public MoviesController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        private async Task<string> SaveImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return null;
            }

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" }.Contains(extension))
            {
                return null;
            }

            var folder = Path.Combine(_env.WebRootPath, "images");
            Directory.CreateDirectory(folder);

            var fileName = Guid.NewGuid().ToString("N") + extension;
            using var stream = System.IO.File.Create(Path.Combine(folder, fileName));
            await file.CopyToAsync(stream);

            return "/images/" + fileName;
        }

        // GET: Movies
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Movies.Include(m => m.GenreObj);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Movies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // GET: Movies/Create
        public IActionResult Create()
        {
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name");
            return View();
        }

        // POST: Movies/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Title,Summary,ReleaseDate,Genre,GenreID,Price,Rated,PictureUpload")] Movie movie)
        {
            if (ModelState.IsValid)
            {
                movie.PicturePath = await SaveImageAsync(movie.PictureUpload)
                    ?? "/images/no-image.jpg";

                _context.Add(movie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
            return View(movie);
        }

        // GET: Movies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies.FindAsync(id);
            if (movie == null)
            {
                return NotFound();
            }

            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
            return View(movie);
        }

        // POST: Movies/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("ID,Title,Summary,ReleaseDate,Genre,GenreID,Price,Rated,PictureUpload")] Movie movie)
        {
            if (id != movie.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var existingMovie = await _context.Movies.FindAsync(id);
                if (existingMovie == null)
                {
                    return NotFound();
                }

                var newPicturePath = await SaveImageAsync(movie.PictureUpload);
                var existingPicturePath = string.IsNullOrWhiteSpace(existingMovie.PicturePath)
                    ? "/images/no-image.jpg"
                    : existingMovie.PicturePath;

                movie.PicturePath = newPicturePath ?? existingPicturePath;
                _context.Entry(existingMovie).CurrentValues.SetValues(movie);

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovieExists(id))
                    {
                        return NotFound();
                    }

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
            return View(movie);
        }

        // GET: Movies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // POST: Movies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie != null)
            {
                _context.Movies.Remove(movie);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Movies/AddToCart
        [HttpGet]
        public IActionResult AddToCart()
        {
            var cart = HttpContext.Session.Get<HoaDon>(ShoppingCartKey);
            return View(cart);
        }

        // POST: Movies/AddToCart/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie == null)
            {
                return NotFound();
            }

            var cart = HttpContext.Session.Get<HoaDon>(ShoppingCartKey);
            var line = cart.ChiTietHoaDons.FirstOrDefault(item => item.MaMovie == id);

            if (line == null)
            {
                cart.ChiTietHoaDons.Add(new ChiTietHoaDon
                {
                    MaMovie = movie.ID,
                    MovieObj = movie,
                    SoLuong = 1
                });
            }
            else
            {
                line.SoLuong++;
            }

            cart.TongTien = cart.ChiTietHoaDons.Sum(
                item => item.MovieObj.Price * item.SoLuong);

            HttpContext.Session.Set(ShoppingCartKey, cart);
            return RedirectToAction(nameof(AddToCart));
        }

        // POST: Movies/RemoveFromCart/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveFromCart(int id)
        {
            var cart = HttpContext.Session.Get<HoaDon>(ShoppingCartKey);
            var line = cart.ChiTietHoaDons.FirstOrDefault(item => item.MaMovie == id);

            if (line != null)
            {
                cart.ChiTietHoaDons.Remove(line);
            }

            cart.TongTien = cart.ChiTietHoaDons.Sum(
                item => item.MovieObj.Price * item.SoLuong);

            HttpContext.Session.Set(ShoppingCartKey, cart);
            return RedirectToAction(nameof(AddToCart));
        }

        // GET: Movies/Checkout
        [HttpGet]
        public IActionResult Checkout()
        {
            var cart = HttpContext.Session.Get<HoaDon>(ShoppingCartKey);

            if (cart.ChiTietHoaDons.Count == 0)
            {
                return RedirectToAction(nameof(AddToCart));
            }

            return View(new ShippingDetail());
        }

        // POST: Movies/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(
            [Bind("FullName,Email,Phone,Address")] ShippingDetail shippingDetail,
            [FromServices] IConfiguration configuration,
            [FromServices] ILogger<MoviesController> logger)
        {
            var cart = HttpContext.Session.Get<HoaDon>(ShoppingCartKey);

            if (cart.ChiTietHoaDons.Count == 0)
            {
                return RedirectToAction(nameof(AddToCart));
            }

            if (!ModelState.IsValid)
            {
                return View(shippingDetail);
            }

            var movieIds = cart.ChiTietHoaDons
                .Select(item => item.MaMovie)
                .Distinct()
                .ToList();

            var prices = await _context.Movies
                .Where(movie => movieIds.Contains(movie.ID))
                .ToDictionaryAsync(movie => movie.ID, movie => movie.Price);

            if (prices.Count != movieIds.Count)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Một phim trong giỏ không còn bán. Hãy quay lại giỏ và xóa phim đó.");
                return View(shippingDetail);
            }

            var order = new HoaDon
            {
                NgayLap = DateTime.Now,
                TongTien = cart.ChiTietHoaDons.Sum(
                    item => prices[item.MaMovie] * item.SoLuong)
            };

            foreach (var item in cart.ChiTietHoaDons)
            {
                order.ChiTietHoaDons.Add(new ChiTietHoaDon
                {
                    MaMovie = item.MaMovie,
                    SoLuong = item.SoLuong
                });
            }

            shippingDetail.HoaDonObj = order;
            _context.ShippingDetails.Add(shippingDetail);
            await _context.SaveChangesAsync();

            HttpContext.Session.Remove(ShoppingCartKey);
            TempData["MaHoaDon"] = order.MaHoaDon;

            await SendOrderEmailAsync(shippingDetail, order, configuration, logger);

            return RedirectToAction(nameof(CheckoutCompleted));
        }

        // GET: Movies/CheckoutCompleted
        [HttpGet]
        public IActionResult CheckoutCompleted()
        {
            if (TempData["MaHoaDon"] is not int maHoaDon)
            {
                return RedirectToAction(nameof(Index));
            }

            return View(maHoaDon);
        }

        private static async Task SendOrderEmailAsync(
            ShippingDetail shippingDetail,
            HoaDon order,
            IConfiguration configuration,
            ILogger<MoviesController> logger)
        {
            var senderEmail = configuration["Smtp:Email"];
            var appPassword = configuration["Smtp:AppPassword"];

            if (!MailAddress.TryCreate(senderEmail, out var sender) ||
                string.IsNullOrWhiteSpace(appPassword))
            {
                logger.LogWarning(
                    "Thiếu cấu hình Gmail SMTP cho đơn {MaHoaDon}.", order.MaHoaDon);
                return;
            }

            if (!MailAddress.TryCreate(shippingDetail.Email, out var recipient))
            {
                logger.LogWarning(
                    "Email nhận vé không hợp lệ cho đơn {MaHoaDon}.", order.MaHoaDon);
                return;
            }

            using var message = new MailMessage(sender, recipient)
            {
                Subject = $"Xác nhận đặt vé #{order.MaHoaDon}",
                Body = $"Đơn đặt vé #{order.MaHoaDon} đã được ghi nhận.\n"
                     + $"Tổng tiền: {order.TongTien:N0} đ.\n"
                     + "Cảm ơn bạn đã đặt vé!"
            };

            using var smtp = new SmtpClient("smtp.gmail.com", 587)
            {
                EnableSsl = true,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(senderEmail, appPassword)
            };

            try
            {
                await smtp.SendMailAsync(message);
                logger.LogInformation(
                    "Gmail SMTP đã nhận email xác nhận cho đơn {MaHoaDon}.",
                    order.MaHoaDon);
            }
            catch (SmtpException ex)
            {
                logger.LogWarning(
                    "Gửi email cho đơn {MaHoaDon} thất bại. Mã SMTP {StatusCode}.",
                    order.MaHoaDon,
                    ex.StatusCode);
            }
        }

        private bool MovieExists(int id)
        {
            return _context.Movies.Any(e => e.ID == id);
        }
    }
}