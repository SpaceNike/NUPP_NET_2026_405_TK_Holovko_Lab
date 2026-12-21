using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ParcelPoint.Infrastructure.Data;
using ParcelPoint.Infrastructure.Models;

namespace ParcelPoint.MVC.Controllers
{
    public class PickupPointsController : Controller
    {
        private readonly ParcelPointContext _context;

        public PickupPointsController(ParcelPointContext context)
        {
            _context = context;
        }

        // GET: PickupPoints
        public async Task<IActionResult> Index()
        {
            return View(await _context.PickupPoints.ToListAsync());
        }

        // GET: PickupPoints/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pickupPointModel = await _context.PickupPoints
                .FirstOrDefaultAsync(m => m.Id == id);
            if (pickupPointModel == null)
            {
                return NotFound();
            }

            return View(pickupPointModel);
        }

        // GET: PickupPoints/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: PickupPoints/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Address,City,Capacity,OpenHour,CloseHour")] PickupPointModel pickupPointModel)
        {
            if (ModelState.IsValid)
            {
                pickupPointModel.Id = Guid.NewGuid();
                _context.Add(pickupPointModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(pickupPointModel);
        }

        // GET: PickupPoints/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pickupPointModel = await _context.PickupPoints.FindAsync(id);
            if (pickupPointModel == null)
            {
                return NotFound();
            }
            return View(pickupPointModel);
        }

        // POST: PickupPoints/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("Id,Address,City,Capacity,OpenHour,CloseHour")] PickupPointModel pickupPointModel)
        {
            if (id != pickupPointModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(pickupPointModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PickupPointModelExists(pickupPointModel.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(pickupPointModel);
        }

        // GET: PickupPoints/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pickupPointModel = await _context.PickupPoints
                .FirstOrDefaultAsync(m => m.Id == id);
            if (pickupPointModel == null)
            {
                return NotFound();
            }

            return View(pickupPointModel);
        }

        // POST: PickupPoints/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var pickupPointModel = await _context.PickupPoints.FindAsync(id);
            if (pickupPointModel != null)
            {
                _context.PickupPoints.Remove(pickupPointModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PickupPointModelExists(Guid id)
        {
            return _context.PickupPoints.Any(e => e.Id == id);
        }
    }
}
