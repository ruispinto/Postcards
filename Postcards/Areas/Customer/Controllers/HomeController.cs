using Postcards.DataAccess.Repository.IRepository;
using Postcards.Models;
using Postcards.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Diagnostics;

namespace Postcards.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IUnitOfWork _unitOfWork;

        public HomeController(ILogger<HomeController> logger, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            // top 12
            List<Card> cards = _unitOfWork.Card.GetAll(includeProperties: "Brand").Where(u => u.IsFav == true).Take(12).OrderBy(u => u.CardNumber).ToList();

            HomeVM homeVM = new HomeVM();
            homeVM.Cards = cards;
            return View(homeVM);
        }

        public IActionResult Postcards()
        {
            List<Card> objList = _unitOfWork.Card.GetAll(includeProperties: "Brand").ToList();

            return View(objList);
        }

        [HttpGet]
        public IActionResult Catalog(string? searchItems, string? sortBy = "Number", string? sortDirection = "Asc", int pageSize = 100, int pageNumber = 1)
        {
            var totalRecords = _unitOfWork.Card.CountAll(searchItems);
            var totalPages = Math.Ceiling((decimal)totalRecords / pageSize);

            if (pageNumber > totalPages) pageNumber--;
            if (pageNumber < 1) pageNumber++;

            ViewBag.TotalPages = totalPages;

            ViewBag.SearchItems = searchItems;
            ViewBag.SortBy = sortBy;
            ViewBag.SortDirection = sortDirection;
            ViewBag.PageSize = pageSize;
            ViewBag.PageNumber = pageNumber;
            ViewBag.TotalRecords = totalRecords;

            List<Card> objList = _unitOfWork.Card.GetAllCatalog(searchItems, sortBy, sortDirection, pageNumber, pageSize).ToList();

            return View(objList);
        }

        public IActionResult Identicals()
        {
            List<CardIdent> objList = _unitOfWork.CardIdent.GetAll().ToList();

            return View(objList);
        }


        public IActionResult ViewIdentical(int? id)
        {
            var cardIdent = _unitOfWork.CardIdent.Get(u => u.IdentId == id);

            if (cardIdent == null)
            {
                return NotFound();
            }

            var card1 = _unitOfWork.Card.Get(u => u.CardId == cardIdent.CardOrigId);
            var card2 = _unitOfWork.Card.Get(u => u.CardId == cardIdent.CardIdentId);

            // Create an anonymous object or a different ViewModel
            CardIdentDetailsVM detailsVM = new()
            {
                CardIdent = cardIdent,
                Card1 = card1,
                Card2 = card2
            };

            return View(detailsVM);
        }

        public IActionResult CardDetail(int? id, int? details)
        {
            ViewBag.Details = details;
            CardVM cardVM = new()
            {
                BorderList = _unitOfWork.Border.GetAll().Select(u => new SelectListItem
                {
                    Text = u.Name,
                    Value = u.BorderId.ToString()
                }),
                BrandList = _unitOfWork.Brand.GetAll().Select(u => new SelectListItem
                {
                    Text = u.Name,
                    Value = u.BrandId.ToString()
                }),
                ColorationList = _unitOfWork.Coloration.GetAll().Select(u => new SelectListItem
                {
                    Text = u.Name,
                    Value = u.ColorId.ToString()
                }),
                CountryList = _unitOfWork.Country.GetAll().Select(u => new SelectListItem
                {
                    Text = u.NameEn,
                    Value = u.CountryId.ToString()
                }),
                MaterialList = _unitOfWork.Material.GetAll().Select(u => new SelectListItem
                {
                    Text = u.Name,
                    Value = u.MatId.ToString()
                }),
                OrientationList = _unitOfWork.Orientation.GetAll().Select(u => new SelectListItem
                {
                    Text = u.Name,
                    Value = u.OrientId.ToString()
                }),
                ShapeList = _unitOfWork.Shape.GetAll().Select(u => new SelectListItem
                {
                    Text = u.Name,
                    Value = u.ShapeId.ToString()
                }),
                SizeList = _unitOfWork.Size.GetAll().Select(u => new SelectListItem
                {
                    Text = u.Name,
                    Value = u.SizeId.ToString()
                }),
                Card = _unitOfWork.Card.Get(u => u.CardId == id)
            };
            return View(cardVM);
        }

        public IActionResult About()
        {
            var totalRecords = _unitOfWork.Card.CountAll(null);
            ViewBag.TotalRecords = totalRecords;

            return View();
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }


        #region API CALLS

        [HttpGet]
        public IActionResult DataShw()
        {
            List<Card> objList = _unitOfWork.Card.GetAll(includeProperties: "Brand").ToList();
            return Json(new { data = objList });
        }

        [HttpGet]
        public IActionResult DataShwIdentical()
        {
            List<CardIdent> objList = _unitOfWork.CardIdent.GetAll(includeProperties: "Card1,Card2").ToList();
            return Json(new { data = objList });
        }

        #endregion
    }
}
