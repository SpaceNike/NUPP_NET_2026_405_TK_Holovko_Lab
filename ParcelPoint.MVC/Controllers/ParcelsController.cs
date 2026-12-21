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
    public class ParcelsController : Controller
    {
        private readonly ParcelPointContext _context;

        public ParcelsController(ParcelPointContext context)
        {
            _context = context;
        }

        // GET: Parcels
        public async Task<IActionResult> Index()
        {
            var parcelPointContext = _context.Parcels.Include(p => p.Courier).Include(p => p.Customer).Include(p => p.PickupPoint);
            return View(await parcelPointContext.ToListAsync());
        }

        // GET: Parcels/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var parcelModel = await _context.Parcels
                .Include(p => p.Courier)
                .Include(p => p.Customer)
                .Include(p => p.PickupPoint)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (parcelModel == null)
            {
                return NotFound();
            }

            return View(parcelModel);
        }

        // GET: Parcels/Create
        public IActionResult Create()
        {
            ViewData["CourierId"] = new SelectList(_context.Couriers, "Id", "FullName");
            ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "FullName");
            ViewData["PickupPointId"] = new SelectList(_context.PickupPoints, "Id", "Address");
            return View();
        }

        // POST: Parcels/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,TrackingNumber,WeightKg,DeclaredValue,Status,CreatedAt,CustomerId,PickupPointId,CourierId")] ParcelModel parcelModel)
        {
            if (ModelState.IsValid)
            {
                parcelModel.Id = Guid.NewGuid();
                _context.Add(parcelModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CourierId"] = new SelectList(_context.Couriers, "Id", "FullName", parcelModel.CourierId);
            ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "FullName", parcelModel.CustomerId);
            ViewData["PickupPointId"] = new SelectList(_context.PickupPoints, "Id", "Address", parcelModel.PickupPointId);
            return View(parcelModel);
        }

        // GET: Parcels/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var parcelModel = await _context.Parcels.FindAsync(id);
            if (parcelModel == null)
            {
                return NotFound();
            }
            ViewData["CourierId"] = new SelectList(_context.Couriers, "Id", "FullName", parcelModel.CourierId);
            ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "FullName", parcelModel.CustomerId);
            ViewData["PickupPointId"] = new SelectList(_context.PickupPoints, "Id", "Address", parcelModel.PickupPointId);
            return View(parcelModel);
        }

        // POST: Parcels/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("Id,TrackingNumber,WeightKg,DeclaredValue,Status,CreatedAt,CustomerId,PickupPointId,CourierId")] ParcelModel parcelModel)
        {
            if (id != parcelModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(parcelModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ParcelModelExists(parcelModel.Id))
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
            ViewData["CourierId"] = new SelectList(_context.Couriers, "Id", "FullName", parcelModel.CourierId);
            ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "FullName", parcelModel.CustomerId);
            ViewData["PickupPointId"] = new SelectList(_context.PickupPoints, "Id", "Address", parcelModel.PickupPointId);
            return View(parcelModel);
        }

        // GET: Parcels/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var parcelModel = await _context.Parcels
                .Include(p => p.Courier)
                .Include(p => p.Customer)
                .Include(p => p.PickupPoint)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (parcelModel == null)
            {
                return NotFound();
            }

            return View(parcelModel);
        }

        // POST: Parcels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var parcelModel = await _context.Parcels.FindAsync(id);
            if (parcelModel != null)
            {
                _context.Parcels.Remove(parcelModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ParcelModelExists(Guid id)
        {
            return _context.Parcels.Any(e => e.Id == id);
        }
    }
}
