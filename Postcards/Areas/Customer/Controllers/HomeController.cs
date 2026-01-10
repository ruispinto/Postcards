using Humanizer.Localisation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis.Options;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using Newtonsoft.Json.Linq;
using Postcards.DataAccess.Repository.IRepository;
using Postcards.Models;
using Postcards.Models.ViewModels;
using Postcards.Utility.Services;
using System.Diagnostics;
using System.Drawing.Printing;
using System.Globalization;
using System.Security.Claims;
using static System.Net.Mime.MediaTypeNames;

namespace Postcards.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICultureService _cultureService;

        public HomeController(ILogger<HomeController> logger, IUnitOfWork unitOfWork, ICultureService cultureService)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _cultureService = cultureService;
        }

        public IActionResult ChangeLanguage(string lang)
        {
            var culture = _cultureService.GetCulture(lang);
            _cultureService.ApplyCulture(culture);

            Response.Cookies.Append("Language", culture.Name);
            var referer = Request.GetTypedHeaders().Referer?.ToString() ?? Url.Action("Index", "Home", new { area = "Customer" });
            return Redirect(referer);
        }

        public IActionResult Index()
        {
            // top 12
            List<Card> cards = _unitOfWork.Card.GetAll(includeProperties: "Brand").Where(u => u.IsFav == true).Take(12).OrderBy(u => u.CardNumber).ToList();

            HomeVM homeVM = new HomeVM();
            homeVM.Cards = cards;
            return View(homeVM);
        }

        public IActionResult Postais()
        {
            List<Card> objList = _unitOfWork.Card.GetAll(includeProperties: "Brand").ToList();

            return View(objList);
        }

        [HttpGet]
        public IActionResult Catalogo(string? searchItems, string? sortBy = "Number", string? sortDirection = "Asc", int pageSize = 100, int pageNumber = 1)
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

        [HttpGet]
        [Authorize]
        public IActionResult MeuCatalogo(string? searchItems, string? sortBy = "Number", string? sortDirection = "Asc", int pageSize = 100, int pageNumber = 1)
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

            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var userId = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier).Value;
            var cardList = _unitOfWork.Card.GetAllCatalog(searchItems, sortBy, sortDirection, pageNumber, pageSize).ToList();
            var userCollections = _unitOfWork.UserCollection.GetAll().Where(u => u.UserCollectorId == userId).ToList();
            var objList = cardList
                .Select(c =>
                {
                    var uc = userCollections.FirstOrDefault(x => x.UserCardId == c.CardId);

                    return new CardVM
                    {
                        Card = c,
                        UserCardId = c.CardId,
                        UserChoosing = uc?.UserChoosing,
                        ButtonText = GetText(uc?.UserChoosing ?? 2)     // handle null values gracefully
                    };
                })
                .ToList();
            return View(objList);
        }


        [HttpGet]
        public IActionResult SetUserType(int cardId, int value)
        {
            // handle update
            return RedirectToAction(nameof(MeuCatalogo));
        }

        public IActionResult Identicos()
        {
            // show a list of the identical cards available
            List<CardIdent> objList = _unitOfWork.CardIdent.GetAll().ToList();
            return View(objList);
        }

        public IActionResult Conjuntos(string? details, string? returnUrl)
        {
            ViewBag.Details = details;
            // check for return URL safety
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                ViewBag.ReturnUrl = returnUrl;
            }
            else
            {
                // Fallback if something is wrong
                ViewBag.ReturnUrl = Url.Action("Catalogo", "Home");
            }

            List<Serie> objList = _unitOfWork.Serie.GetAll(includeProperties: "Card").ToList();
            return View(objList);
        }

        public IActionResult MostrarSerie(int? id, string? returnUrl, int pageNumber = 1)
        {
            // check if return URL exists
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                ViewBag.ReturnUrl = returnUrl;
            }
            else
            {
                // Fallback if something is wrong
                ViewBag.ReturnUrl = Url.Action("Conjuntos", "Home");
            }
            List<Serie> objList = _unitOfWork.Serie
                .GetAll(includeProperties: "Card")
                .Where(u => u.SerieCardId == id && u.ShwFrtImg)
                .ToList();


            var sortBy = "SerieNumber";
            var sortDirection = "Asc";
            var pageSize = 25;
            var totalRecords = objList.Count;
            var totalPages = Math.Ceiling((decimal)totalRecords / pageSize);

            if (pageNumber > totalPages) pageNumber--;
            if (pageNumber < 1) pageNumber++;

            ViewBag.TotalPages = totalPages;
            ViewBag.SortBy = sortBy;
            ViewBag.SortDirection = sortDirection;
            ViewBag.PageSize = pageSize;
            ViewBag.PageNumber = pageNumber;
            ViewBag.TotalRecords = totalRecords;

            return View(objList);
        }

        public IActionResult MostraIdentico(int? id)
        {
            var cardIdent = _unitOfWork.CardIdent.Get(u => u.IdentId == id);

            if (cardIdent == null)
            {
                return NotFound();
            }

            var card1 = _unitOfWork.Card.Get(u => u.CardId == cardIdent.CardOrigId);
            var card2 = _unitOfWork.Card.Get(u => u.CardId == cardIdent.CardIdentId);

            // Create a different ViewModel
            CardIdentDetailsVM detailsVM = new()
            {
                CardIdent = cardIdent,
                Card1 = card1,
                Card2 = card2
            };

            return View(detailsVM);
        }

        public IActionResult DetalhesPostal(int? id, int? details)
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
                    Text = u.NamePt,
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

        public IActionResult Sobre()
        {
            var totalRecords = _unitOfWork.Card.CountAll(null);
            ViewBag.TotalRecords = totalRecords;

            return View();
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Erro()
        {
            //return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
            return View();
        }

        //public IActionResult ChangeLanguage(string lang)
        //{
        //    if (!string.IsNullOrEmpty(lang))
        //    {
        //        Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture(lang);
        //        Thread.CurrentThread.CurrentUICulture = new CultureInfo(lang);
        //    }
        //    else
        //    {
        //        Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture("pt");
        //        Thread.CurrentThread.CurrentUICulture = new CultureInfo("pt");
        //        lang = "pt";
        //    }
        //    Response.Cookies.Append("Language", lang);
        //    return Redirect(Request.GetTypedHeaders().Referer.ToString());
        //}

        public static readonly Dictionary<int, string> Options = new()
        {
            { 1, @Postcards.Utility.Resources.Resource.TableUserType1 },
            { 2, @Postcards.Utility.Resources.Resource.TableUserType2 },
            { 3, @Postcards.Utility.Resources.Resource.TableUserType3 },
            { 4, @Postcards.Utility.Resources.Resource.TableUserType4 },
            { 5, @Postcards.Utility.Resources.Resource.TableUserType5 },
            { 6, @Postcards.Utility.Resources.Resource.TableUserType6 }
        };

        public static string GetText(int value)
        {
            return Options.TryGetValue(value, out var text)
                ? text
                : @Postcards.Utility.Resources.Resource.TableUserType2;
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

        [HttpGet]
        public IActionResult DataShwSerie()
        {
            List<Serie> objList = _unitOfWork.Serie.GetAll(includeProperties: "Card").ToList();
            return Json(new { data = objList });
        }

        #endregion
    }
}
