using Postcards.DataAccess.Data;
using Postcards.DataAccess.Repository.IRepository;
using Postcards.Models;
using Postcards.Models.ViewModels;
using Postcards.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.IdentityModel.Tokens;
using System;

namespace Postcards.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_SuperAdmin + "," + SD.Role_Admin)]
    public class BrandController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public BrandController(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment)
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            List<Brand> objList = _unitOfWork.Brand.GetAll(includeProperties: "Country").ToList();
            return View(objList);
        }

        public IActionResult Upsert(int? id)
        {
            BrandVM brandVM = new()
            {
                CountryList = _unitOfWork.Country.GetAll().OrderBy(u => u.NamePt).Select(u => new SelectListItem
                {
                    Text = u.NamePt,
                    Value = u.CountryId.ToString()
                }),
                Brand = new Brand()
            };
            if (id == null || id == 0)
            {
                return View(brandVM);
            }
            else
            {
                brandVM.Brand = _unitOfWork.Brand.Get(u => u.BrandId == id);
                return View(brandVM);
            }
        }

        [HttpPost]
        public IActionResult Upsert(BrandVM obj, IFormFile? file)
        {
            if (ModelState.IsValid)
            {
                string wwwRootPath = _webHostEnvironment.WebRootPath;
                if (file != null)
                {
                    string fileName = Path.GetFileName(file.FileName);
                    string brandPath = Path.Combine(wwwRootPath, @"images\brands");

                    if (!string.IsNullOrEmpty(obj.Brand.BrandImage))
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, obj.Brand.BrandImage.TrimStart('\\'));

                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using (var fileStream = new FileStream(Path.Combine(brandPath, fileName), FileMode.Create))
                    {
                        file.CopyTo(fileStream);
                    }
                    obj.Brand.BrandImage = @"\images\brands\" + fileName;
                }

                if (obj.Brand.BrandId == 0)
                {
                    _unitOfWork.Brand.Add(obj.Brand);
                    TempData["success"] = @Postcards.Utility.Resources.Resource.TableCardCol32 + " " + @Postcards.Utility.Resources.Resource.UpsertAddedSuccess;
                }
                else
                {
                    _unitOfWork.Brand.Update(obj.Brand);
                    TempData["success"] = @Postcards.Utility.Resources.Resource.TableCardCol32 + " " + @Postcards.Utility.Resources.Resource.UpsertAddedSuccess;
                }
                _unitOfWork.Save();
                return RedirectToAction("Index", "Brand");
            }
            else
            {
                obj.CountryList = _unitOfWork.Country.GetAll().OrderBy(u => u.NamePt).Select(u => new SelectListItem
                {
                    Text = u.NamePt,
                    Value = u.CountryId.ToString()
                });
                return View(obj);
            }
        }

        [Authorize(Roles = SD.Role_SuperAdmin)]
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            BrandVM brandVM = new()
            {
                CountryList = _unitOfWork.Country.GetAll().OrderBy(u => u.NamePt).Select(u => new SelectListItem
                {
                    Text = u.NamePt,
                    Value = u.CountryId.ToString()
                }),
                Brand = new Brand()
            };
            brandVM.Brand = _unitOfWork.Brand.Get(u => u.BrandId == id);
            return View(brandVM);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = SD.Role_SuperAdmin)]
        public IActionResult DeletePOST(int? id)
        {
            Brand objFromDb = _unitOfWork.Brand.Get(u => u.BrandId == id);
            if (id == null || id == 0)
            {
                return NotFound();
            }
            if (!string.IsNullOrEmpty(objFromDb.BrandImage))
            {
                var oldImagePath = Path.Combine(_webHostEnvironment.WebRootPath, objFromDb.BrandImage.TrimStart('\\'));

                if (System.IO.File.Exists(oldImagePath))
                {
                    System.IO.File.Delete(oldImagePath);
                }
            }
            _unitOfWork.Brand.Remove(objFromDb);
            _unitOfWork.Save();
            TempData["success"] = @Postcards.Utility.Resources.Resource.TableCardCol32 + " " + @Postcards.Utility.Resources.Resource.UpsertAddedSuccess;
            return RedirectToAction("Index", "Brand");
        }

        [Authorize(Roles = SD.Role_SuperAdmin)]
        public IActionResult DeleteImage(int? id)
        {
            if (id == null || id == 0)
            {
                return RedirectToAction("Upsert", "Brand", id);
            }
            Brand objFromDb = _unitOfWork.Brand.Get(u => u.BrandId == id);
            if (objFromDb == null)
            {
                NotFound();
            }
            return View(objFromDb);
        }

        [HttpPost, ActionName("DeleteImage")]
        [Authorize(Roles = SD.Role_SuperAdmin)]
        public IActionResult DeleteImage2(int? id)
        {
            Brand objFromDb = _unitOfWork.Brand.Get(u => u.BrandId == id);
            if (id == null || id == 0)
            {
                return NotFound();
            }
            string wwwRootPath = _webHostEnvironment.WebRootPath;
            var oldImagePath = "";
            // Erase image file
            if (!string.IsNullOrEmpty(objFromDb.BrandImage))
            {
                oldImagePath = Path.Combine(_webHostEnvironment.WebRootPath, objFromDb.BrandImage.TrimStart('\\'));

                if (System.IO.File.Exists(oldImagePath))
                {
                    System.IO.File.Delete(oldImagePath);
                }
            }
            // Change image field to empty
            objFromDb.BrandImage = "";
            _unitOfWork.Brand.Update(objFromDb);
            _unitOfWork.Save();
            return RedirectToAction("Index", "Brand", id);
        }



        #region API CALLS

        [HttpGet]
        public IActionResult DataShw()
        {
            List<Brand> objList = _unitOfWork.Brand.GetAll(includeProperties: "Country").ToList();
            return Json(new { data = objList });
        }

        #endregion

    }
}