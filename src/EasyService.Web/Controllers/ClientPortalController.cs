using EasyService.Web.Data;
using EasyService.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EasyService.Web.Controllers;

/// <summary>
/// Личный кабинет заказчика — только его заказы.
/// </summary>
[Authorize(Roles = "Client")]
public class ClientPortalController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<AppUser> _userManager;

    public ClientPortalController(ApplicationDbContext db, UserManager<AppUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    // GET /ClientPortal
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user?.ClientId is null) return Forbid();

        var orders = await _db.RepairOrders
            .Where(o => o.ClientId == user.ClientId)
            .Include(o => o.Stages.OrderBy(s => s.SortOrder))
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return View(orders);
    }

    // GET /ClientPortal/Order/5
    public async Task<IActionResult> Order(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user?.ClientId is null) return Forbid();

        var order = await _db.RepairOrders
            .Include(o => o.Stages.OrderBy(s => s.SortOrder))
            .Include(o => o.Company)
            .FirstOrDefaultAsync(o => o.Id == id && o.ClientId == user.ClientId);

        if (order is null) return NotFound();
        return View(order);
    }
}
