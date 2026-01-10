using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Postcards.Models.ViewModels
{
    public class CardIdentVM
    {
        public CardIdent CardIdent { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> CardList { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> CountryList { get; set; }
    }
}
