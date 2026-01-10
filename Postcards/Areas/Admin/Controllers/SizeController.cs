using Postcards.DataAccess.Data;
using Postcards.DataAccess.Repository.IRepository;
using Postcards.Models;
using Postcards.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Postcards.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_SuperAdmin + "," + SD.Role_Admin)]
    public class SizeController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public SizeController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            List<Size> objList = _unitOfWork.Size.GetAll().ToList();
            if (objList.IsNullOrEmpty())
            {
                return NotFound();
            }
            return View(objList);
        }

        public IActionResult Upsert(int? id)
        {

            if (id == null || id == 0)
            {
                return View(new Size());
            }
            else
            {
                Size size = _unitOfWork.Size.Get(u => u.SizeId == id);
                return View(size);
            }
        }

        [HttpPost]
        public IActionResult Upsert(Size obj)
        {
            if (obj.SizeId == 0)
            {
                _unitOfWork.Size.Add(obj);
                TempData["success"] = @Postcards.Utility.Resources.Resource.TableCardCol34 + " " + @Postcards.Utility.Resources.Resource.UpsertAddedSuccess;
            }
            else
            {
                _unitOfWork.Size.Update(obj);
                TempData["success"] = @Postcards.Utility.Resources.Resource.TableCardCol34 + " " + @Postcards.Utility.Resources.Resource.UpsertEditedSuccess;
            }
            _unitOfWork.Save();
            return RedirectToAction("Index", "Size");
        }

        [Authorize(Roles = SD.Role_Admin)]
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            Size objFromDb = _unitOfWork.Size.Get(u => u.SizeId == id);
            if (objFromDb == null)
            {
                NotFound();
            }
            return View(objFromDb);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = SD.Role_Admin)]
        public IActionResult DeletePOST(int? id)
        {
            Size objFromDb = _unitOfWork.Size.Get(u => u.SizeId == id);
            if (id == null || id == 0)
            {
                return NotFound();
            }
            _unitOfWork.Size.Remove(objFromDb);
            _unitOfWork.Save();
            TempData["success"] = @Postcards.Utility.Resources.Resource.TableCardCol34 + " " + @Postcards.Utility.Resources.Resource.DeletedSuccess;
            return RedirectToAction("Index", "Size");
        }



        #region API CALLS

        [HttpGet]
        public IActionResult DataShw()
        {
            List<Size> objList = _unitOfWork.Size.GetAll().ToList();
            return Json(new { data = objList });
        }

        #endregion
    }
}