using AdventureWorks.Context;
using AdventureWorks.Models;
using AdventureWorks.Web.Pages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace AdventureWorks.Web.Tests
{
    public class DetailsPageModelTests
    {
        [Fact]
        public async Task OnGetAsync_ReturnsNotFound_WhenModelIsMissing()
        {
            var page = new Details(new StubProductContext());

            IActionResult result = await page.OnGetAsync(Guid.NewGuid());

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task OnPostAsync_ReturnsPage_WhenProductSelectionCannotBeParsed()
        {
            Guid modelId = Guid.NewGuid();
            var page = new Details(new StubProductContext(CreateModel(modelId)))
            {
                SelectedProductId = "not-a-guid"
            };

            IActionResult result = await page.OnPostAsync(modelId);

            Assert.IsType<PageResult>(result);
            Assert.False(page.ModelState.IsValid);
            var entry = page.ModelState[nameof(Details.SelectedProductId)];
            Assert.NotNull(entry);
            Assert.Equal("Invalid product selection.", entry.Errors[0].ErrorMessage);
            Assert.NotNull(page.Model);
        }

        [Fact]
        public async Task OnPostAsync_RedirectsToCart_WhenSelectionIsValid()
        {
            Guid modelId = Guid.NewGuid();
            Guid productId = Guid.NewGuid();
            var page = new Details(new StubProductContext(CreateModel(modelId)))
            {
                SelectedProductId = productId.ToString()
            };

            IActionResult result = await page.OnPostAsync(modelId);

            var redirect = Assert.IsType<RedirectToPageResult>(result);
            Assert.Equal(nameof(Cart), redirect.PageName);
            Assert.Equal(productId, redirect.RouteValues["add"]);
        }

        private static Model CreateModel(Guid id)
        {
            return new Model
            {
                id = id,
                Name = "Model",
                Products = new List<Product>()
            };
        }

        private class StubProductContext : IAdventureWorksProductContext
        {
            private readonly Model _model;

            public StubProductContext(Model model = null)
            {
                _model = model;
            }

            public Task<Product> FindProductAsync(Guid id)
            {
                return Task.FromResult<Product>(null);
            }

            public Task<Model> FindModelAsync(Guid id)
            {
                return Task.FromResult(_model);
            }

            public Task<List<Model>> GetModelsAsync()
            {
                return Task.FromResult(new List<Model>());
            }
        }
    }
}
