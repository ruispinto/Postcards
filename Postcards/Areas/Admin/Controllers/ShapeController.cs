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
    public class ShapeController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public ShapeController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            List<Shape> objList = _unitOfWork.Shape.GetAll().ToList();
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
                return View(new Shape());
            }
            else
            {
                Shape shape = _unitOfWork.Shape.Get(u => u.ShapeId == id);
                return View(shape);
            }
        }

        [HttpPost]
        public IActionResult Upsert(Shape obj)
        {
            if (obj.ShapeId == 0)
            {
                _unitOfWork.Shape.Add(obj);
                TempData["success"] = @Postcards.Utility.Resources.Resource.TableCardCol35 + " " + @Postcards.Utility.Resources.Resource.UpsertAddedSuccess;
            }
            else
            {
                _unitOfWork.Shape.Update(obj);
                TempData["success"] = @Postcards.Utility.Resources.Resource.TableCardCol35 + " " + @Postcards.Utility.Resources.Resource.UpsertEditedSuccess;
            }
            _unitOfWork.Save();
            return RedirectToAction("Index", "Shape");
        }

        [Authorize(Roles = SD.Role_SuperAdmin)]
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            Shape objFromDb = _unitOfWork.Shape.Get(u => u.ShapeId == id);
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
            Shape objFromDb = _unitOfWork.Shape.Get(u => u.ShapeId == id);
            if (id == null || id == 0)
            {
                return NotFound();
            }
            _unitOfWork.Shape.Remove(objFromDb);
            _unitOfWork.Save();
            TempData["success"] = @Postcards.Utility.Resources.Resource.TableCardCol35 + " " + @Postcards.Utility.Resources.Resource.DeletedSuccess;
            return RedirectToAction("Index", "Shape");
        }



        #region API CALLS

        [HttpGet]
        public IActionResult DataShw()
        {
            List<Shape> objList = _unitOfWork.Shape.GetAll().ToList();
            return Json(new { data = objList });
        }

        #endregion
    }
}