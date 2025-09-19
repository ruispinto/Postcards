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
    public class CardController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public CardController(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment)
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            List<Card> objList = _unitOfWork.Card.GetAll(includeProperties: "Brand").ToList();
            return View(objList);
        }

        public IActionResult Upsert(int? id, int? details, bool? copyData)
        {
            ViewBag.Details = details;
            CardVM cardVM = new()
            {
                BorderList = _unitOfWork.Border.GetAll().Select(u => new SelectListItem
                {
                    Text = u.NameEn,
                    Value = u.BorderId.ToString()
                }),
                BrandList = _unitOfWork.Brand.GetAll().OrderBy(u => u.Name).Select(u => new SelectListItem
                {
                    Text = u.NameEn,
                    Value = u.BrandId.ToString()
                }),
                ColorationList = _unitOfWork.Coloration.GetAll().Select(u => new SelectListItem
                {
                    Text = u.NameEn,
                    Value = u.ColorId.ToString()
                }),
                CountryList = _unitOfWork.Country.GetAll().OrderBy(u => u.NameEn).Select(u => new SelectListItem
                {
                    Text = u.NameEn,
                    Value = u.CountryId.ToString()
                }),
                MaterialList = _unitOfWork.Material.GetAll().Select(u => new SelectListItem
                {
                    Text = u.NameEn,
                    Value = u.MatId.ToString()
                }),
                OrientationList = _unitOfWork.Orientation.GetAll().Select(u => new SelectListItem
                {
                    Text = u.NameEn,
                    Value = u.OrientId.ToString()
                }),
                ShapeList = _unitOfWork.Shape.GetAll().Select(u => new SelectListItem
                {
                    Text = u.NameEn,
                    Value = u.ShapeId.ToString()
                }),
                SizeList = _unitOfWork.Size.GetAll().OrderBy(u => u.Name).Select(u => new SelectListItem
                {
                    Text = u.NameEn,
                    Value = u.SizeId.ToString()
                }),
                Card = new Card()
            };

            if (cardVM.Card.NameEn == null) cardVM.Card.NameEn = "--";

            if (id == null || id == 0)
            {
                cardVM.Card.IsActive = true;
                cardVM.Card.IsVisible = true;
                cardVM.Card.IsFav = false;
                cardVM.Card.IsScan = true;
                cardVM.Card.IsIdentical = false;
                cardVM.Card.IsMultiview = false;
                cardVM.Card.IsSeries = false;
                cardVM.Card.IsPuzzle = false;
                cardVM.Card.HasFrame = false;
                cardVM.Card.ShwFrtImg = true;
                cardVM.Card.ShwBckImg = true;
                cardVM.Card.CardDesc = "";
                cardVM.Card.NeedReplace = false;
                return View(cardVM);
            }
            else
            {
                cardVM.Card = _unitOfWork.Card.Get(u => u.CardId == id);

                // check if it is a copy of the selected postcard
                if (copyData == true)
                {
                    // get the selected postcard data
                    var lastCard = _unitOfWork.Card.Get(c => c.CardId == id);
                    if (lastCard != null)
                    {
                        cardVM.Card.CardId = 0;
                        cardVM.Card.CardNumber = lastCard.CardNumber + "A";
                        cardVM.Card.NameOrig = lastCard.NameOrig;
                        cardVM.Card.NamePt = lastCard.NamePt;
                        cardVM.Card.NameEn = lastCard.NameEn;
                        cardVM.Card.PrintYear = lastCard.PrintYear;
                        cardVM.Card.PhotoYear = lastCard.PhotoYear;
                        cardVM.Card.TotalPhotos = lastCard.TotalPhotos;
                        cardVM.Card.Barcode = lastCard.Barcode;
                        cardVM.Card.IsActive = lastCard.IsActive;
                        cardVM.Card.IsVisible = lastCard.IsVisible;
                        cardVM.Card.IsFav = lastCard.IsFav;
                        cardVM.Card.IsScan = lastCard.IsScan;
                        cardVM.Card.IsIdentical = lastCard.IsIdentical;
                        cardVM.Card.IsMultiview = lastCard.IsMultiview;
                        cardVM.Card.HasFrame = lastCard.HasFrame;
                        cardVM.Card.CardDesc = lastCard.CardDesc;
                        cardVM.Card.Dimensions = lastCard.Dimensions;
                        cardVM.Card.FrontText = lastCard.FrontText;
                        cardVM.Card.FrontColor = lastCard.FrontColor;
                        cardVM.Card.BackText = lastCard.BackText;
                        cardVM.Card.BackColor = lastCard.BackColor;
                        cardVM.Card.WebPage = lastCard.WebPage;
                        cardVM.Card.CardTags = lastCard.CardTags;
                        cardVM.Card.OriginCountryId = lastCard.OriginCountryId;
                        cardVM.Card.PrintedCountryId = lastCard.PrintedCountryId;
                        cardVM.Card.CardBrandId = lastCard.CardBrandId;
                        cardVM.Card.CardColorId = lastCard.CardColorId;
                        cardVM.Card.CardSizeId = lastCard.CardSizeId;
                        cardVM.Card.CardShapeId = lastCard.CardShapeId;
                        cardVM.Card.CardMatId = lastCard.CardMatId;
                        cardVM.Card.CardBorderId = lastCard.CardBorderId;
                        cardVM.Card.FrontOrientId = lastCard.FrontOrientId;
                        cardVM.Card.BackOrientId = lastCard.BackOrientId;
                        cardVM.Card.BackImg = "https://postcards.ruipinto.net/images/cards/" + cardVM.Card.CardNumber.ToString().Trim() + "b.png";
                        cardVM.Card.FrontImg = "https://postcards.ruipinto.net/images/cards/" + cardVM.Card.CardNumber.ToString().Trim() + "f.png";
                        cardVM.Card.NeedReplace = lastCard.NeedReplace;
                        cardVM.Card.Number = lastCard.Number;
                        if (cardVM.Card.IsPuzzle)
                        {
                            cardVM.Card.PuzzleFrtImg = "https://postcards.ruipinto.net/images/cards/" + cardVM.Card.CardNumber.ToString().Trim() + "Af.png";
                        }
                        else
                        {
                            cardVM.Card.PuzzleFrtImg = "-";
                        }
                    }
                }
                return View(cardVM);
            }
        }

        [HttpPost]
        public IActionResult Upsert(CardVM obj, IFormFile? fileFront, IFormFile? fileBack)
        {
            string wwwRootPath = _webHostEnvironment.WebRootPath;
            string cardPath = Path.Combine(wwwRootPath, @"images");
            var oldImagePath = "";
            if (fileFront != null)
            {
                string fileNameFront = Path.GetFileName(fileFront.FileName);
                string newFileFront = "https://postcards.ruipinto.net/images/cards/" + obj.Card.CardNumber.Trim() + "f" + Path.GetExtension(fileNameFront);

                if (!string.IsNullOrEmpty(obj.Card.FrontImg))
                {
                    oldImagePath = Path.Combine(wwwRootPath, obj.Card.FrontImg.TrimStart('\\'));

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
                obj.Card.FrontImg = @"https://postcards.ruipinto.net/images/cards/" + newFileFront;
            }
            if (fileBack != null)
            {
                string fileNameBack = Path.GetFileName(fileBack.FileName);
                string newFileBack = "https://postcards.ruipinto.net/images/cards/" + obj.Card.CardNumber.Trim() + "b" + Path.GetExtension(fileNameBack);

                if (!string.IsNullOrEmpty(obj.Card.BackImg))
                {
                    oldImagePath = Path.Combine(wwwRootPath, obj.Card.BackImg.TrimStart('\\'));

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
                obj.Card.FrontImg = @"https://postcards.ruipinto.net/images/cards/" + fileNameBack;
            }

            obj.Card.FrontImg = "https://postcards.ruipinto.net/images/cards/" + obj.Card.CardNumber.Trim() + "f.png";
            obj.Card.BackImg = "https://postcards.ruipinto.net/images/cards/" + obj.Card.CardNumber.Trim() + "b.png";
            if (obj.Card.IsPuzzle)
            {
                obj.Card.PuzzleFrtImg = "https://postcards.ruipinto.net/images/cards/" + obj.Card.CardNumber.ToString().Trim() + "Af.png";
            }
            else
            {
                obj.Card.PuzzleFrtImg = "-";
            }
            if (string.IsNullOrEmpty(obj.Card.CardDesc)) obj.Card.CardDesc = " ";
            if (string.IsNullOrEmpty(obj.Card.CardTags)) obj.Card.CardTags = " ";

            if (obj.Card.CardId == 0)
            {
                _unitOfWork.Card.Add(obj.Card);
                TempData["success"] = "Postcard created successfully";
            }
            else
            {
                _unitOfWork.Card.Update(obj.Card);
                TempData["success"] = "Postcard updated successfully";
            }
            _unitOfWork.Save();
            return RedirectToAction("Index", "Card");
        }

        [Authorize(Roles = SD.Role_SuperAdmin)]
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            Card objFromDb = _unitOfWork.Card.Get(u => u.CardId == id);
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
            Card objFromDb = _unitOfWork.Card.Get(u => u.CardId == id);
            if (id == null || id == 0)
            {
                return NotFound();
            }
            _unitOfWork.Card.Remove(objFromDb);
            _unitOfWork.Save();
            TempData["success"] = "Postcard deleted successfully";
            return RedirectToAction("Index", "Card");
        }

        [Authorize(Roles = SD.Role_SuperAdmin)]
        public IActionResult DeleteImage(int? id)
        {
            if (id == null || id == 0)
            {
                return RedirectToAction("Upsert", "Card", id);
            }
            Card objFromDb = _unitOfWork.Card.Get(u => u.CardId == id);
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
            Card objFromDb = _unitOfWork.Card.Get(u => u.CardId == id);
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
            objFromDb.PuzzleFrtImg = "";
            _unitOfWork.Card.Update(objFromDb);
            _unitOfWork.Save();
            return RedirectToAction("Upsert", "Card", id);
        }


        #region API CALLS

        [HttpGet]
        public IActionResult DataShw()
        {
            List<Card> objList = _unitOfWork.Card.GetAll(includeProperties: "Brand").ToList();
            return Json(new { data = objList });
        }

        #endregion
    }
}
