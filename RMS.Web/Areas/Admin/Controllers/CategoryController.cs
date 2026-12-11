using System;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RMS.BLL.DTOs;
using RMS.BLL.Services;
using RMS.Web.Helpers;

using RMS.Web.Security;

namespace RMS.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "ADMIN,Admin")]
    [RequirePermission("CATEGORY.MANAGE")]
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public IActionResult Index(string tab = "categories", int? categoryId = null, string search = null, int page = 1)
        {
            var allCategories = _categoryService.GetAllCategories(string.Equals(tab, "subcategories", StringComparison.OrdinalIgnoreCase) ? null : search);
            var allSubCategories = _categoryService.GetSubCategories(categoryId, string.Equals(tab, "subcategories", StringComparison.OrdinalIgnoreCase) ? search : null);

            ViewBag.Tab = tab;
            ViewBag.Search = search;
            ViewBag.SelectedCategoryId = categoryId;
            ViewBag.AllCategories = _categoryService.GetAllCategories();
            ViewBag.TotalCategories = allCategories.Count;
            ViewBag.TotalSubCategories = allSubCategories.Count;

            if (string.Equals(tab, "subcategories", StringComparison.OrdinalIgnoreCase))
            {
                var (pagedSubs, pagination) = PaginationHelper.Paginate(allSubCategories, page, 12, "indigo");
                ViewBag.SubCategories = pagedSubs;
                ViewBag.Pagination = pagination;
                return View(new System.Collections.Generic.List<CategoryItemDto>());
            }
            else
            {
                var (pagedCats, pagination) = PaginationHelper.Paginate(allCategories, page, 12, "indigo");
                ViewBag.SubCategories = new System.Collections.Generic.List<SubCategoryItemDto>();
                ViewBag.Pagination = pagination;
                return View(pagedCats);
            }
        }

        [HttpGet]
        public IActionResult Detail(int id)
        {
            var dto = _categoryService.GetById(id);
            if (dto == null)
            {
                TempData["Error"] = "Không tìm thấy danh mục việc làm.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.SubCategories = _categoryService.GetSubCategories(id);
            return View(dto);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new SaveCategoryDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(SaveCategoryDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var res = _categoryService.Create(dto);
            if (!res.Success)
            {
                TempData["Error"] = res.Message;
                return View(dto);
            }

            TempData["Success"] = res.Message;
            return RedirectToAction(nameof(Index), new { tab = "categories" });
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var dto = _categoryService.GetById(id);
            if (dto == null)
            {
                TempData["Error"] = "Không tìm thấy danh mục việc làm.";
                return RedirectToAction(nameof(Index), new { tab = "categories" });
            }

            return View("Create", dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(SaveCategoryDto dto, bool fromDetail = false)
        {
            if (!ModelState.IsValid)
            {
                if (fromDetail)
                {
                    TempData["Error"] = "Vui lòng nhập đầy đủ Tên danh mục hợp lệ.";
                    return RedirectToAction(nameof(Detail), new { id = dto.Id });
                }
                return View("Create", dto);
            }

            var res = _categoryService.Update(dto);
            if (!res.Success)
            {
                TempData["Error"] = res.Message;
                if (fromDetail) return RedirectToAction(nameof(Detail), new { id = dto.Id });
                return View("Create", dto);
            }

            TempData["Success"] = res.Message;
            if (fromDetail) return RedirectToAction(nameof(Detail), new { id = dto.Id });
            return RedirectToAction(nameof(Index), new { tab = "categories" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var res = _categoryService.Delete(id);
            if (res.Success) TempData["Success"] = res.Message;
            else TempData["Error"] = res.Message;

            return RedirectToAction(nameof(Index), new { tab = "categories" });
        }

        // ==========================================
        // SUB-CATEGORIES CRUD (Gộp chung trong Category)
        // ==========================================

        [HttpGet]
        public IActionResult CreateSub(int? categoryId = null)
        {
            ViewBag.Categories = _categoryService.GetAllCategories();
            return View(new SaveSubCategoryDto { CategoryId = categoryId ?? 0 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateSub(SaveSubCategoryDto dto, bool fromDetail = false)
        {
            if (!ModelState.IsValid)
            {
                if (fromDetail)
                {
                    TempData["Error"] = "Tên Sub-category không hợp lệ.";
                    return RedirectToAction(nameof(Detail), new { id = dto.CategoryId });
                }
                ViewBag.Categories = _categoryService.GetAllCategories();
                return View(dto);
            }

            var res = _categoryService.CreateSubCategory(dto);
            if (!res.Success)
            {
                TempData["Error"] = res.Message;
                if (fromDetail) return RedirectToAction(nameof(Detail), new { id = dto.CategoryId });
                ViewBag.Categories = _categoryService.GetAllCategories();
                return View(dto);
            }

            TempData["Success"] = res.Message;
            if (fromDetail) return RedirectToAction(nameof(Detail), new { id = dto.CategoryId });
            return RedirectToAction(nameof(Index), new { tab = "subcategories", categoryId = dto.CategoryId });
        }

        [HttpGet]
        public IActionResult EditSub(int id)
        {
            var dto = _categoryService.GetSubCategoryById(id);
            if (dto == null)
            {
                TempData["Error"] = "Không tìm thấy Sub-category.";
                return RedirectToAction(nameof(Index), new { tab = "subcategories" });
            }

            ViewBag.Categories = _categoryService.GetAllCategories();
            return View("CreateSub", dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditSub(SaveSubCategoryDto dto, bool fromDetail = false)
        {
            if (!ModelState.IsValid)
            {
                if (fromDetail)
                {
                    TempData["Error"] = "Thông tin Sub-category không hợp lệ.";
                    return RedirectToAction(nameof(Detail), new { id = dto.CategoryId });
                }
                ViewBag.Categories = _categoryService.GetAllCategories();
                return View("CreateSub", dto);
            }

            var res = _categoryService.UpdateSubCategory(dto);
            if (!res.Success)
            {
                TempData["Error"] = res.Message;
                if (fromDetail) return RedirectToAction(nameof(Detail), new { id = dto.CategoryId });
                ViewBag.Categories = _categoryService.GetAllCategories();
                return View("CreateSub", dto);
            }

            TempData["Success"] = res.Message;
            if (fromDetail) return RedirectToAction(nameof(Detail), new { id = dto.CategoryId });
            return RedirectToAction(nameof(Index), new { tab = "subcategories", categoryId = dto.CategoryId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteSub(int id, int? detailCategoryId = null)
        {
            var res = _categoryService.DeleteSubCategory(id);
            if (res.Success) TempData["Success"] = res.Message;
            else TempData["Error"] = res.Message;

            if (detailCategoryId.HasValue && detailCategoryId.Value > 0)
                return RedirectToAction(nameof(Detail), new { id = detailCategoryId.Value });

            return RedirectToAction(nameof(Index), new { tab = "subcategories" });
        }
    }
}
