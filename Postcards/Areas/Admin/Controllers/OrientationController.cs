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
    public class OrientationController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrientationController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            List<Orientation> objList = _unitOfWork.Orientation.GetAll().ToList();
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
                return View(new Orientation());
            }
            else
            {
                Orientation orientation = _unitOfWork.Orientation.Get(u => u.OrientId == id);
                return View(orientation);
            }
        }

        [HttpPost]
        public IActionResult Upsert(Orientation obj)
        {
            if (obj.OrientId == 0)
            {
                _unitOfWork.Orientation.Add(obj);
                TempData["success"] = @Postcards.Utility.Resources.Resource.ManageOrientMenu + " " + @Postcards.Utility.Resources.Resource.UpsertAddedSuccess;
            }
            else
            {
                _unitOfWork.Orientation.Update(obj);
                TempData["success"] = @Postcards.Utility.Resources.Resource.ManageOrientMenu + " " + @Postcards.Utility.Resources.Resource.UpsertEditedSuccess;
            }
            _unitOfWork.Save();
            return RedirectToAction("Index", "Orientation");
        }

        [Authorize(Roles = SD.Role_SuperAdmin)]
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            Orientation objFromDb = _unitOfWork.Orientation.Get(u => u.OrientId == id);
            if (objFromDb == null)
            {
                NotFound();
            }
            return View(objFromDb);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = SD.Role_SuperAdmin)]
        public IActionResult DeletePOST(int? id)
        {
            Orientation objFromDb = _unitOfWork.Orientation.Get(u => u.OrientId == id);
            if (id == null || id == 0)
            {
                return NotFound();
            }
            _unitOfWork.Orientation.Remove(objFromDb);
            _unitOfWork.Save();
            TempData["success"] = @Postcards.Utility.Resources.Resource.ManageOrientMenu + " " + @Postcards.Utility.Resources.Resource.DeletedSuccess;
            return RedirectToAction("Index", "Orientation");
        }



        #region API CALLS

        [HttpGet]
        public IActionResult DataShw()
        {
            List<Orientation> objList = _unitOfWork.Orientation.GetAll().ToList();
            return Json(new { data = objList });
        }

        #endregion
    }
}