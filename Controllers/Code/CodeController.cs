using System;
using System.Linq;
using IoT_Engineering_Dashboard.Data;
using IoT_Engineering_Dashboard.Models.Molding;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IoT_Engineering_Dashboard.Controllers
{
    public class CodeController : Controller
    {
        private readonly MoldingDbContextParameters _context;

        public CodeController(MoldingDbContextParameters context)
        {
            _context = context;
        }

        // =========================================
        // INDEX
        // =========================================

        public IActionResult Index(string search)
        {
            ViewBag.Search = search ?? "";

            var query = _context.CodeStorage
                .AsNoTracking()
                .AsQueryable();

            // SEARCH
            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower();

                query = query.Where(x =>
                    x.fldTitle.ToLower().Contains(search) ||
                    x.fldCategory.ToLower().Contains(search) ||
                    x.fldLanguage.ToLower().Contains(search));
            }

            var data = query
                .OrderByDescending(x => x.fldUploadedDate)
                .ToList();

            return View("~/Views/Code/Index.cshtml", data);
        }

        // =========================================
        // SAVE CODE
        // =========================================

        [HttpPost]
        public IActionResult Save(CodeStorage model)
        {
            if (string.IsNullOrEmpty(model.fldTitle) ||
                string.IsNullOrEmpty(model.fldCodeContent))
            {
                TempData["Error"] = "Title and Code are required.";
                return RedirectToAction("Index");
            }

            model.fldUploadedDate = DateTime.Now;

            if (string.IsNullOrEmpty(model.fldUploadedBy))
            {
                model.fldUploadedBy = "Admin";
            }

            _context.CodeStorage.Add(model);

            _context.SaveChanges();

            TempData["Success"] = "Code saved successfully.";

            return RedirectToAction("Index");
        }

        // =========================================
        // DELETE
        // =========================================

        public IActionResult Delete(int id)
        {
            var data = _context.CodeStorage
                .FirstOrDefault(x => x.fldID == id);

            if (data != null)
            {
                _context.CodeStorage.Remove(data);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}