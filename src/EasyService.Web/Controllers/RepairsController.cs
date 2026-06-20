using EasyService.Web.Data;
using EasyService.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EasyService.Web.Controllers;

[Authorize(Roles = "Admin,CompanyManager")]
public class RepairsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<AppUser> _userManager;

    public RepairsController(ApplicationDbContext db, UserManager<AppUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    // GET /Repairs
    public async Task<IActionResult> Index(RepairOrderStatus? status, string? search)
    {
        var user = await _userManager.GetUserAsync(User);

        var query = _db.RepairOrders
            .Include(o => o.Client)
            .Include(o => o.AssignedUser)
            .AsQueryable();

        if (user?.CompanyId.HasValue == true)
            query = query.Where(o => o.CompanyId == user.CompanyId);

        if (status.HasValue)
            query = query.Where(o => o.Status == status);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(o =>
                o.OrderNumber.Contains(search) ||
                o.Description.Contains(search) ||
                o.Client.FullName.Contains(search));

        return View(await query.OrderByDescending(o => o.CreatedAt).ToListAsync());
    }

    // GET /Repairs/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var order = await _db.RepairOrders
            .Include(o => o.Client)
            .Include(o => o.AssignedUser)
            .Include(o => o.Stages.OrderBy(s => s.SortOrder))
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order is null) return NotFound();
        return View(order);
    }

    // GET /Repairs/Create
    public async Task<IActionResult> Create()
    {
        await PopulateDropdownsAsync();
        return View();
    }

    // POST /Repairs/Create
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RepairOrder model)
    {
        var user = await _userManager.GetUserAsync(User);
        model.CompanyId = user?.CompanyId ?? 0;
        model.OrderNumber = await GenerateOrderNumberAsync();
        model.CreatedAt = DateTime.UtcNow;

        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync();
            return View(model);
        }

        _db.RepairOrders.Add(model);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = model.Id });
    }

    // POST /Repairs/AddStage
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddStage(int repairOrderId, string title, string? notes)
    {
        var user = await _userManager.GetUserAsync(User);
        var maxSort = await _db.RepairStages
            .Where(s => s.RepairOrderId == repairOrderId)
            .Select(s => (int?)s.SortOrder)
            .MaxAsync() ?? 0;

        _db.RepairStages.Add(new RepairStage
        {
            RepairOrderId = repairOrderId,
            Title = title,
            Notes = notes,
            SortOrder = maxSort + 1,
            CreatedByUserId = user?.Id
        });
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = repairOrderId });
    }

    // POST /Repairs/CompleteStage
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CompleteStage(int stageId)
    {
        var stage = await _db.RepairStages.FindAsync(stageId);
        if (stage is not null)
        {
            stage.IsCompleted = true;
            stage.CompletedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id = stage.RepairOrderId });
        }
        return NotFound();
    }

    // POST /Repairs/ChangeStatus
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(int id, RepairOrderStatus status)
    {
        var order = await _db.RepairOrders.FindAsync(id);
        if (order is null) return NotFound();

        order.Status = status;
        if (status == RepairOrderStatus.InProgress) order.StartedAt ??= DateTime.UtcNow;
        if (status == RepairOrderStatus.Completed) order.CompletedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }

    // ------------------------------------------------------------------
    private async Task PopulateDropdownsAsync()
    {
        ViewBag.Clients = new SelectList(
            await _db.Clients.OrderBy(c => c.FullName).ToListAsync(), "Id", "FullName");
    }

    private async Task<string> GenerateOrderNumberAsync()
    {
        var count = await _db.RepairOrders.CountAsync();
        return $"RP-{DateTime.UtcNow:yyyyMMdd}-{count + 1:D4}";
    }
}
