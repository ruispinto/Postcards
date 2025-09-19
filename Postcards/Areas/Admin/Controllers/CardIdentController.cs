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
    public class CardIdentController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public CardIdentController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            List<CardIdent> objList = _unitOfWork.CardIdent.GetAll(includeProperties: "Card1,Card2").ToList();
            return View(objList);
        }

        public IActionResult Upsert(int? id, int? details)
        {
            ViewBag.Details = details;
            CardIdentVM identVM = new()
            {
                CardList = _unitOfWork.Card.GetAll().OrderBy(u => u.CardNumber).Select(u => new SelectListItem
                {
                    Text = u.CardNumber,
                    Value = u.CardId.ToString()
                }),
                CardIdent = new CardIdent()
            };
            if (id == null || id == 0)
            {
                if (identVM.CardIdent.DescFrtIdentEn == null) identVM.CardIdent.DescFrtIdentEn = "-";
                if (identVM.CardIdent.DescBckIdentEn == null) identVM.CardIdent.DescBckIdentEn = "-";
                return View(identVM);
            }
            else
            {
                identVM.CardIdent = _unitOfWork.CardIdent.Get(u => u.IdentId == id);
                if (identVM.CardIdent.DescFrtIdentEn == null) identVM.CardIdent.DescFrtIdentEn = "-";
                if (identVM.CardIdent.DescBckIdentEn == null) identVM.CardIdent.DescBckIdentEn = "-";
                return View(identVM);
            }
        }

        [HttpPost]
        public IActionResult Upsert(CardIdentVM obj)
        {
            if (ModelState.IsValid)
            {
                if (obj.CardIdent.IdentId == 0)
                {
                    _unitOfWork.CardIdent.Add(obj.CardIdent);
                    Card card = _unitOfWork.Card.Get(u => u.CardId == obj.CardIdent.CardOrigId);
                    if (card.IsIdentical != true) card.IsIdentical = true;
                    TempData["success"] = "Postais idênticos adicionados";
                }
                else
                {
                    _unitOfWork.CardIdent.Update(obj.CardIdent);
                    Card card = _unitOfWork.Card.Get(u => u.CardId == obj.CardIdent.CardOrigId);
                    if (card.IsIdentical != true) card.IsIdentical = true;
                    TempData["success"] = "Postais idênticos editados";
                }
                _unitOfWork.Save();
                return RedirectToAction("Index", "CardIdent");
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
            CardIdentVM identVM = new()
            {
                CardList = _unitOfWork.Card.GetAll().OrderBy(u => u.CardNumber).Select(u => new SelectListItem
                {
                    Text = u.CardNumber,
                    Value = u.CardId.ToString()
                }),
                CardIdent = new CardIdent()
            };
            identVM.CardIdent = _unitOfWork.CardIdent.Get(u => u.IdentId == id);
            return View(identVM);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = SD.Role_SuperAdmin)]
        public IActionResult DeletePOST(int? id)
        {
            CardIdent objFromDb = _unitOfWork.CardIdent.Get(u => u.IdentId == id);
            if (id == null || id == 0)
            {
                return NotFound();
            }
            _unitOfWork.CardIdent.Remove(objFromDb);
            _unitOfWork.Save();
            TempData["success"] = "Postais idênticos apagados";
            return RedirectToAction("Index", "Identical");
        }



        #region API CALLS

        [HttpGet]
        public IActionResult DataShw()
        {
            List<CardIdent> objList = _unitOfWork.CardIdent.GetAll(includeProperties: "Card1,Card2").ToList();
            return Json(new { data = objList });
        }

        #endregion

    }
}