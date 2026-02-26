using AdventureWorks.Context;
using AdventureWorks.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace AdventureWorks.Web.Pages
{
    public class Details : PageModel
    {
        private readonly IAdventureWorksProductContext _productContext;

        public Details(IAdventureWorksProductContext productContext)
        {
            _productContext = productContext;
        }

        [BindProperty(SupportsGet = true)]
        public Model Model { get; set; }

        [BindProperty, Required(ErrorMessage = "Please select a product.")]
        public string SelectedProductId { get; set; } = String.Empty;

        public async Task<IActionResult> OnGetAsync(Guid id)
        {
            Model = await _productContext.FindModelAsync(id);
            if (Model == null)
            {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(Guid id)
        {
            Model = await _productContext.FindModelAsync(id);
            if (Model == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (!Guid.TryParse(SelectedProductId, out Guid selectedProductId))
            {
                ModelState.AddModelError(nameof(SelectedProductId), "Invalid product selection.");
                return Page();
            }

            return RedirectToPage(nameof(Cart), new { add = selectedProductId });
        }
    }
}
