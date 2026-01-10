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
    public class CardPuzzleController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public CardPuzzleController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            List<CardPuzzle> objList = _unitOfWork.CardPuzzle.GetAll(includeProperties: "Card").ToList();
            return View(objList);
        }

        public IActionResult Upsert(int? id, int? details)
        {
            ViewBag.Details = details;
            CardPuzzleVM puzzleVM = new()
            {
                CardList = _unitOfWork.Card.GetAll().OrderBy(u => u.CardNumber).Select(u => new SelectListItem
                {
                    Text = u.CardNumber,
                    Value = u.CardId.ToString()
                }),
                CardPuzzle = new CardPuzzle()
            };
            if (id == null || id == 0)
            {
                return View(puzzleVM);
            }
            else
            {
                puzzleVM.CardPuzzle = _unitOfWork.CardPuzzle.Get(u => u.PuzzleId == id);
                return View(puzzleVM);
            }
        }

        [HttpPost]
        public IActionResult Upsert(CardPuzzleVM obj)
        {
            if (ModelState.IsValid)
            {
                if (obj.CardPuzzle.PuzzleId == 0)
                {
                    _unitOfWork.CardPuzzle.Add(obj.CardPuzzle);
                    Card card = _unitOfWork.Card.Get(u => u.CardId == obj.CardPuzzle.PuzzleCardId);
                    if (card.IsIdentical != true) card.IsIdentical = true;
                    TempData["success"] = @Postcards.Utility.Resources.Resource.UpsertRegistry + " " + @Postcards.Utility.Resources.Resource.UpsertAddedSuccess;
                }
                else
                {
                    _unitOfWork.CardPuzzle.Update(obj.CardPuzzle);
                    Card card = _unitOfWork.Card.Get(u => u.CardId == obj.CardPuzzle.PuzzleCardId);
                    if (card.IsIdentical != true) card.IsIdentical = true;
                    TempData["success"] = @Postcards.Utility.Resources.Resource.UpsertRegistry + " " + @Postcards.Utility.Resources.Resource.UpsertEditedSuccess;
                }
                _unitOfWork.Save();
                return RedirectToAction("Index", "CardPuzzle");
            }
            else
            {
                obj.CardList = _unitOfWork.Card.GetAll().OrderBy(u => u.CardNumber).Select(u => new SelectListItem
                {
                    Text = u.CardNumber,
                    Value = u.CardId.ToString()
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
            CardPuzzleVM puzzleVM = new()
            {
                CardList = _unitOfWork.Card.GetAll().OrderBy(u => u.CardNumber).Select(u => new SelectListItem
                {
                    Text = u.CardNumber,
                    Value = u.CardId.ToString()
                }),
                CardPuzzle = new CardPuzzle()
            };
            puzzleVM.CardPuzzle = _unitOfWork.CardPuzzle.Get(u => u.PuzzleId == id);
            return View(puzzleVM);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = SD.Role_SuperAdmin)]
        public IActionResult DeletePOST(int? id)
        {
            CardPuzzle objFromDb = _unitOfWork.CardPuzzle.Get(u => u.PuzzleId == id);
            if (id == null || id == 0)
            {
                return NotFound();
            }
            _unitOfWork.CardPuzzle.Remove(objFromDb);
            _unitOfWork.Save();
            TempData["success"] = @Postcards.Utility.Resources.Resource.UpsertRegistry + " " + @Postcards.Utility.Resources.Resource.DeletedSuccess;
            return RedirectToAction("Index", "CardPuzzle");
        }



        #region API CALLS

        [HttpGet]
        public IActionResult DataShw()
        {
            List<CardPuzzle> objList = _unitOfWork.CardPuzzle.GetAll(includeProperties: "Card").ToList();
            return Json(new { data = objList });
        }

        #endregion

    }
}