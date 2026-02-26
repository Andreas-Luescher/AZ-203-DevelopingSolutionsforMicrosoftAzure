using AdventureWorks.Context;
using AdventureWorks.Models;
using AdventureWorks.Web.Configuration;
using AdventureWorks.Web.Pages;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace AdventureWorks.Web.Tests
{
    public class CartPageModelTests
    {
        [Fact]
        public async Task OnGetAsync_DoesNotAddProducts_WhenLookupReturnsNull()
        {
            var checkout = new RecordingCheckoutContext();
            var page = CreatePage(cartAvailable: true, checkoutContext: checkout);

            await page.OnGetAsync(Guid.NewGuid());

            Assert.Empty(checkout.AddedProducts);
            Assert.Single(checkout.RequestedCartIds);
        }

        [Fact]
        public async Task OnGetAsync_PopulatesProducts_FromCheckout()
        {
            var expectedProducts = new List<Product>
            {
                new Product { id = Guid.NewGuid(), Name = "Test" }
            };
            var checkout = new RecordingCheckoutContext
            {
                ProductsToReturn = expectedProducts
            };
            var page = CreatePage(cartAvailable: true, checkoutContext: checkout);

            await page.OnGetAsync(null);

            Assert.Same(expectedProducts, page.Products);
        }

        [Fact]
        public async Task OnGetAsync_ExitsEarly_WhenCartDisabled()
        {
            var checkout = new RecordingCheckoutContext();
            var page = CreatePage(cartAvailable: false, checkoutContext: checkout);

            await page.OnGetAsync(Guid.NewGuid());

            Assert.Empty(checkout.AddedProducts);
            Assert.Empty(checkout.RequestedCartIds);
            Assert.Empty(page.Products);
        }

        private static Cart CreatePage(bool cartAvailable, RecordingCheckoutContext checkoutContext)
        {
            var options = Options.Create(new Settings
            {
                CartAvailable = cartAvailable,
                UniqueIdentifier = "cart-id"
            });

            return new Cart(options, new StubProductContext(), checkoutContext);
        }

        private class StubProductContext : IAdventureWorksProductContext
        {
            public Task<Product> FindProductAsync(Guid id)
            {
                return Task.FromResult<Product>(null);
            }

            public Task<Model> FindModelAsync(Guid id)
            {
                return Task.FromResult<Model>(null);
            }

            public Task<List<Model>> GetModelsAsync()
            {
                return Task.FromResult(new List<Model>());
            }
        }

        private class RecordingCheckoutContext : IAdventureWorksCheckoutContext
        {
            public List<(string CartId, Product Product)> AddedProducts { get; } = new List<(string CartId, Product Product)>();

            public List<string> RequestedCartIds { get; } = new List<string>();

            public List<Product> ProductsToReturn { get; set; } = new List<Product>();

            public Task AddProductToCartAsync(string uniqueIdentifier, Product product)
            {
                AddedProducts.Add((uniqueIdentifier, product));
                return Task.CompletedTask;
            }

            public Task ClearCart(string uniqueIdentifier)
            {
                return Task.CompletedTask;
            }

            public Task<List<Product>> GetProductsInCartAsync(string uniqueIdentifier)
            {
                RequestedCartIds.Add(uniqueIdentifier);
                return Task.FromResult(ProductsToReturn);
            }
        }
    }
}
