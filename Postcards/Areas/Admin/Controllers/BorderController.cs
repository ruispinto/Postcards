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
    public class BorderController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public BorderController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            List<Border> objList = _unitOfWork.Border.GetAll().ToList();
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
                return View(new Border());
            }
            else
            {
                Border border = _unitOfWork.Border.Get(u => u.BorderId == id);
                return View(border);
            }
        }

        [HttpPost]
        public IActionResult Upsert(Border obj)
        {
            if (obj.BorderId == 0)
            {
                _unitOfWork.Border.Add(obj);
                TempData["success"] = @Postcards.Utility.Resources.Resource.TableCardCol37 + " " + @Postcards.Utility.Resources.Resource.UpsertAddedSuccess;
            }
            else
            {
                _unitOfWork.Border.Update(obj);
                TempData["success"] = @Postcards.Utility.Resources.Resource.TableCardCol37 + " " + @Postcards.Utility.Resources.Resource.UpsertEditedSuccess;
            }
            _unitOfWork.Save();
            return RedirectToAction("Index", "Border");
        }

        [Authorize(Roles = SD.Role_SuperAdmin)]
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            Border objFromDb = _unitOfWork.Border.Get(u => u.BorderId == id);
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
            Border objFromDb = _unitOfWork.Border.Get(u => u.BorderId == id);
            if (id == null || id == 0)
            {
                return NotFound();
            }
            _unitOfWork.Border.Remove(objFromDb);
            _unitOfWork.Save();
            TempData["success"] = @Postcards.Utility.Resources.Resource.TableCardCol37 + " " + @Postcards.Utility.Resources.Resource.DeletedSuccess;
            return RedirectToAction("Index", "Border");
        }



        #region API CALLS

        [HttpGet]
        public IActionResult DataShw()
        {
            List<Border> objList = _unitOfWork.Border.GetAll().ToList();
            return Json(new { data = objList });
        }

        #endregion
    }
}