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
    public class ColorationController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public ColorationController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            List<Coloration> objList = _unitOfWork.Coloration.GetAll().ToList();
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
                return View(new Coloration());
            }
            else
            {
                Coloration coloration = _unitOfWork.Coloration.Get(u => u.ColorId == id);
                return View(coloration);
            }
        }

        [HttpPost]
        public IActionResult Upsert(Coloration obj)
        {
            if (obj.ColorId == 0)
            {
                _unitOfWork.Coloration.Add(obj);
                TempData["success"] = @Postcards.Utility.Resources.Resource.TableCardCol33 + " " + @Postcards.Utility.Resources.Resource.UpsertAddedSuccess;
            }
            else
            {
                _unitOfWork.Coloration.Update(obj);
                TempData["success"] = @Postcards.Utility.Resources.Resource.TableCardCol33 + " " + @Postcards.Utility.Resources.Resource.UpsertEditedSuccess;
            }
            _unitOfWork.Save();
            return RedirectToAction("Index", "Coloration");
        }

        [Authorize(Roles = SD.Role_SuperAdmin)]
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            Coloration objFromDb = _unitOfWork.Coloration.Get(u => u.ColorId == id);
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
            Coloration objFromDb = _unitOfWork.Coloration.Get(u => u.ColorId == id);
            if (id == null || id == 0)
            {
                return NotFound();
            }
            _unitOfWork.Coloration.Remove(objFromDb);
            _unitOfWork.Save();
            TempData["success"] = @Postcards.Utility.Resources.Resource.TableCardCol33 + " " + @Postcards.Utility.Resources.Resource.DeletedSuccess;
            return RedirectToAction("Index", "Coloration");
        }



        #region API CALLS

        [HttpGet]
        public IActionResult DataShw()
        {
            List<Coloration> objList = _unitOfWork.Coloration.GetAll().ToList();
            return Json(new { data = objList });
        }

        #endregion
    }
}