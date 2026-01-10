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
    public class MaterialController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public MaterialController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            List<Material> objList = _unitOfWork.Material.GetAll().ToList();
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
                return View(new Material());
            }
            else
            {
                Material material = _unitOfWork.Material.Get(u => u.MatId == id);
                return View(material);
            }
        }

        [HttpPost]
        public IActionResult Upsert(Material obj)
        {
            if (obj.MatId == 0)
            {
                _unitOfWork.Material.Add(obj);
                TempData["success"] = @Postcards.Utility.Resources.Resource.TableCardCol36 + " " + @Postcards.Utility.Resources.Resource.UpsertAddedSuccess;
            }
            else
            {
                _unitOfWork.Material.Update(obj);
                TempData["success"] = @Postcards.Utility.Resources.Resource.TableCardCol36 + " " + @Postcards.Utility.Resources.Resource.UpsertEditedSuccess;
            }
            _unitOfWork.Save();
            return RedirectToAction("Index", "Material");
        }

        [Authorize(Roles = SD.Role_SuperAdmin)]
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            Material objFromDb = _unitOfWork.Material.Get(u => u.MatId == id);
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
            Material objFromDb = _unitOfWork.Material.Get(u => u.MatId == id);
            if (id == null || id == 0)
            {
                return NotFound();
            }
            _unitOfWork.Material.Remove(objFromDb);
            _unitOfWork.Save();
            TempData["success"] = @Postcards.Utility.Resources.Resource.TableCardCol36 + " " + @Postcards.Utility.Resources.Resource.DeletedSuccess;
            return RedirectToAction("Index", "Material");
        }



        #region API CALLS

        [HttpGet]
        public IActionResult DataShw()
        {
            List<Material> objList = _unitOfWork.Material.GetAll().ToList();
            return Json(new { data = objList });
        }

        #endregion
    }
}