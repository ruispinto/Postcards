using Postcards.DataAccess.Data;
using Postcards.DataAccess.Repository.IRepository;
using Postcards.Models;
using Postcards.Models.ViewModels;
using Postcards.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.IdentityModel.Tokens;

namespace Postcards.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_SuperAdmin + "," + SD.Role_Admin)]
    public class SerieController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public SerieController(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment)
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            List<Serie> objList = _unitOfWork.Serie.GetAll(includeProperties: "Card").ToList();
            return View(objList);
        }

        public IActionResult Upsert(int? id, int? details, bool? copyData)
        {
            SerieVM serieVM = new()
            {
                CardList = _unitOfWork.Card.GetAll().Where(u => u.IsSeries == true).Select(u => new SelectListItem
                {
                    Text = u.CardNumber,// + " > " + u.NamePt,
                    Value = u.CardId.ToString()
                }),
                ColorationList = _unitOfWork.Coloration.GetAll().Select(u => new SelectListItem
                {
                    Text = u.Name,
                    Value = u.ColorId.ToString()
                }),
                CountryList = _unitOfWork.Country.GetAll().OrderBy(u => u.NamePt).Select(u => new SelectListItem
                {
                    Text = u.NamePt,
                    Value = u.CountryId.ToString()
                }),
                OrientationList = _unitOfWork.Orientation.GetAll().Select(u => new SelectListItem
                {
                    Text = u.Name,
                    Value = u.OrientId.ToString()
                }),
                Serie = new Serie()
            };

            if (id == null || id == 0)
            {
                serieVM.Serie.IsScan = true;
                serieVM.Serie.IsIdentical = false;
                serieVM.Serie.IsMultiview = false;
                serieVM.Serie.HasFrame = false;
                serieVM.Serie.ShwFrtImg = true;
                serieVM.Serie.ShwBckImg = true;
                serieVM.Serie.SerieDesc = "-";
                return View(serieVM);
            }
            else
            {
                serieVM.Serie = _unitOfWork.Serie.Get(u => u.SerieId == id);

                // check if it is a copy of the selected postcard
                if (copyData == true)
                {
                    // get the selected postcard data
                    var lastSerie = _unitOfWork.Serie.Get(c => c.SerieId == id);
                    if (lastSerie != null)
                    {
                        serieVM.Serie.SerieId = 0;
                        serieVM.Serie.SerieCardId = lastSerie.SerieCardId;
                        serieVM.Serie.SerieNumber = lastSerie.SerieNumber + "A";
                        serieVM.Serie.NameOrig = lastSerie.NameOrig;
                        serieVM.Serie.NamePt = lastSerie.NamePt;
                        serieVM.Serie.NameEn = lastSerie.NameEn;
                        serieVM.Serie.PrintYear = lastSerie.PrintYear;
                        serieVM.Serie.PhotoYear = lastSerie.PhotoYear;
                        serieVM.Serie.TotalPhotos = lastSerie.TotalPhotos;
                        serieVM.Serie.Barcode = lastSerie.Barcode;
                        serieVM.Serie.IsScan = lastSerie.IsScan;
                        serieVM.Serie.IsIdentical = lastSerie.IsIdentical;
                        serieVM.Serie.IsMultiview = lastSerie.IsMultiview;
                        serieVM.Serie.HasFrame = lastSerie.HasFrame;
                        serieVM.Serie.SerieDesc = lastSerie.SerieDesc;
                        serieVM.Serie.FrontText = lastSerie.FrontText;
                        serieVM.Serie.FrontColor = lastSerie.FrontColor;
                        serieVM.Serie.BackText = lastSerie.BackText;
                        serieVM.Serie.BackColor = lastSerie.BackColor;
                        serieVM.Serie.WebPage = lastSerie.WebPage;
                        serieVM.Serie.SerieTags = lastSerie.SerieTags;
                        serieVM.Serie.OriginCountryId = lastSerie.OriginCountryId;
                        serieVM.Serie.SerieColorId = lastSerie.SerieColorId;
                        serieVM.Serie.FrontOrientId = lastSerie.FrontOrientId;
                        serieVM.Serie.BackOrientId = lastSerie.BackOrientId;
                        serieVM.Serie.BackImg = "https://common.ruipinto.net/images/cards/" + serieVM.Serie.Card.CardNumber + serieVM.Serie.SerieNumber.ToString().Trim() + "b.webp";
                        serieVM.Serie.FrontImg = "https://common.ruipinto.net/images/cards/" + serieVM.Serie.Card.CardNumber + serieVM.Serie.SerieNumber.ToString().Trim() + "f.webp";
                    }
                }
                return View(serieVM);
            }
        }

        [HttpPost]
        public IActionResult Upsert(SerieVM obj, IFormFile? fileFront, IFormFile? fileBack)
        {
            string wwwRootPath = _webHostEnvironment.WebRootPath;
            string cardPath = Path.Combine(wwwRootPath, @"images");
            var oldImagePath = "";
            if (fileFront != null)
            {
                string fileNameFront = Path.GetFileName(fileFront.FileName);
                string newFileFront = "https://common.ruipinto.net/images/cards/" + obj.Serie.Card.CardNumber.Trim() + obj.Serie.SerieNumber.Trim() + "f" + Path.GetExtension(fileNameFront);

                if (!string.IsNullOrEmpty(obj.Serie.FrontImg))
                {
                    oldImagePath = Path.Combine(wwwRootPath, obj.Serie.FrontImg.TrimStart('\\'));

                    if (System.IO.File.Exists(oldImagePath))
                    {
                        System.IO.File.Delete(oldImagePath);
                    }
                }

                using (var fileStreamFront = new FileStream(Path.Combine(cardPath, fileNameFront), FileMode.Create))
                {
                    fileFront.CopyTo(fileStreamFront);
                }
                try
                {
                    System.IO.File.Move(Path.Combine(cardPath, fileNameFront), Path.Combine(cardPath, newFileFront));
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex);
                    throw;
                }
                obj.Serie.FrontImg = @"https://common.ruipinto.net/images/cards/" + newFileFront;
            }
            if (fileBack != null)
            {
                string fileNameBack = Path.GetFileName(fileBack.FileName);
                string newFileBack = "https://common.ruipinto.net/images/cards/" + obj.Serie.Card.CardNumber.Trim() + obj.Serie.SerieNumber.Trim() + "b" + Path.GetExtension(fileNameBack);

                if (!string.IsNullOrEmpty(obj.Serie.BackImg))
                {
                    oldImagePath = Path.Combine(wwwRootPath, obj.Serie.BackImg.TrimStart('\\'));

                    if (System.IO.File.Exists(oldImagePath))
                    {
                        System.IO.File.Delete(oldImagePath);
                    }
                }

                using (var fileStreamBack = new FileStream(Path.Combine(cardPath, fileNameBack), FileMode.Create))
                {
                    fileBack.CopyTo(fileStreamBack);
                }
                try
                {
                    System.IO.File.Move(Path.Combine(cardPath, fileNameBack), Path.Combine(cardPath, newFileBack));
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex);
                    throw;
                }
                obj.Serie.FrontImg = @"https://common.ruipinto.net/images/cards/" + fileNameBack;
            }

            obj.Serie.FrontImg = "https://common.ruipinto.net/images/cards/" + obj.Serie.Card.CardNumber.Trim() + obj.Serie.SerieNumber.Trim() + "f.webp";
            obj.Serie.BackImg = "https://common.ruipinto.net/images/cards/" + obj.Serie.Card.CardNumber.Trim() + obj.Serie.SerieNumber.Trim() + "b.webp";
            if (string.IsNullOrEmpty(obj.Serie.SerieDesc)) obj.Serie.SerieDesc = " ";
            if (string.IsNullOrEmpty(obj.Serie.SerieTags)) obj.Serie.SerieTags = " ";

            if (obj.Serie.SerieId == 0)
            {
                _unitOfWork.Serie.Add(obj.Serie);
                TempData["success"] = @Postcards.Utility.Resources.Resource.TableCardCol13 + " " + @Postcards.Utility.Resources.Resource.UpsertAddedSuccess;
            }
            else
            {
                _unitOfWork.Serie.Update(obj.Serie);
                TempData["success"] = @Postcards.Utility.Resources.Resource.TableCardCol13 + " " + @Postcards.Utility.Resources.Resource.UpsertEditedSuccess;
            }
            _unitOfWork.Save();
            return RedirectToAction("Index", "Serie");
        }

        [Authorize(Roles = SD.Role_SuperAdmin)]
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            Serie objFromDb = _unitOfWork.Serie.Get(u => u.SerieId == id);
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
            Serie objFromDb = _unitOfWork.Serie.Get(u => u.SerieId == id);
            if (id == null || id == 0)
            {
                return NotFound();
            }
            _unitOfWork.Serie.Remove(objFromDb);
            _unitOfWork.Save();
            TempData["success"] = @Postcards.Utility.Resources.Resource.TableCardCol13 + " " + @Postcards.Utility.Resources.Resource.DeletedSuccess;
            return RedirectToAction("Index", "Serie");
        }

        [Authorize(Roles = SD.Role_SuperAdmin)]
        public IActionResult DeleteImage(int? id)
        {
            if (id == null || id == 0)
            {
                return RedirectToAction("Upsert", "Serie", id);
            }
            Serie objFromDb = _unitOfWork.Serie.Get(u => u.SerieId == id);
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
            Serie objFromDb = _unitOfWork.Serie.Get(u => u.SerieId == id);
            if (id == null || id == 0)
            {
                return NotFound();
            }
            string wwwRootPath = _webHostEnvironment.WebRootPath;
            var oldImagePath = "";
            // Erase image file for the front
            if (!string.IsNullOrEmpty(objFromDb.FrontImg))
            {
                oldImagePath = Path.Combine(_webHostEnvironment.WebRootPath, objFromDb.FrontImg.TrimStart('\\'));

                if (System.IO.File.Exists(oldImagePath))
                {
                    System.IO.File.Delete(oldImagePath);
                }
            }
            // Erase image file for the back
            if (!string.IsNullOrEmpty(objFromDb.BackImg))
            {
                oldImagePath = Path.Combine(_webHostEnvironment.WebRootPath, objFromDb.BackImg.TrimStart('\\'));

                if (System.IO.File.Exists(oldImagePath))
                {
                    System.IO.File.Delete(oldImagePath);
                }
            }
            // Change image fields to empty
            objFromDb.FrontImg = "";
            objFromDb.BackImg = "";
            _unitOfWork.Serie.Update(objFromDb);
            _unitOfWork.Save();
            return RedirectToAction("Index", "Serie", id);
        }


        #region API CALLS

        [HttpGet]
        public IActionResult DataShw()
        {
            List<Serie> objList = _unitOfWork.Serie.GetAll(includeProperties: "Card").ToList();
            return Json(new { data = objList });
        }

        #endregion
    }
}
