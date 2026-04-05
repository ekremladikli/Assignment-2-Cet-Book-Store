using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CetStudentBook.Data;
using CetStudentBook.Models;
using System.Security.Claims;

namespace CetStudentBook.Controllers;

[Authorize] // Sadece giriş yapanlar erişebilir
public class CartController : Controller
{
    private readonly ApplicationDbContext _context;

    public CartController(ApplicationDbContext context)
    {
        _context = context;
    }

    
    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var cartItems = await _context.CartItems
            .Include(c => c.Book)
            .Where(c => c.UserId == userId)
            .ToListAsync();
        return View(cartItems);
    }
    public async Task<IActionResult> AddToCart(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null) return NotFound();

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
    
        var cartItem = new CartItem
        {
            BookId = book.Id,
            UserId = userId,
            Quantity = 1,
            Price = book.Price 
        };

        _context.CartItems.Add(cartItem);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
    
    public async Task<IActionResult> Purchase()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var cartItems = await _context.CartItems.Where(c => c.UserId == userId).ToListAsync();

        if (cartItems.Any())
        {
            foreach (var item in cartItems)
            {
                var order = new Order
                {
                    UserId = userId,
                    BookId = item.BookId,
                    Quantity = item.Quantity,
                    Price = item.Price,
                    OrderDate = DateTime.Now
                };
                _context.Orders.Add(order);
                
            }
            _context.CartItems.RemoveRange(cartItems);
            await _context.SaveChangesAsync(); 
        }

        return RedirectToAction("Index", "Orders");
    }

        
}