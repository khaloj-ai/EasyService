using EasyService.Web.Data;
using EasyService.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EasyService.Web.Controllers;

[Authorize(Roles = "Admin,CompanyManager")]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<AppUser> _userManager;

    public DashboardController(ApplicationDbContext db, UserManager<AppUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        var companyId = user?.CompanyId;

        var query = _db.RepairOrders.AsQueryable();
        if (companyId.HasValue)
            query = query.Where(o => o.CompanyId == companyId.Value);

        ViewBag.Total = await query.CountAsync();
        ViewBag.InProgress = await query.CountAsync(o => o.Status == RepairOrderStatus.InProgress);
        ViewBag.Completed = await query.CountAsync(o => o.Status == RepairOrderStatus.Completed);
        ViewBag.New = await query.CountAsync(o => o.Status == RepairOrderStatus.New);

        var recent = await query
            .Include(o => o.Client)
            .OrderByDescending(o => o.CreatedAt)
            .Take(10)
            .ToListAsync();

        return View(recent);
    }
}
