using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace Web.Pages
{
    public class IndexModel : PageModel
    {
        private HttpClient _httpClient;
        private Options _options;

        public List<string> ThumbnailImageList { get; private set; }

        public List<string> FullImageList { get; private set; }

        public IndexModel(HttpClient httpClient, Options options)
        {
            _httpClient = httpClient;
            _options = options;
        }

        public async Task OnGetAsync()
        {
            this.FullImageList = new List<string>();
            this.ThumbnailImageList = new List<string>();

            if (_options == null || string.IsNullOrWhiteSpace(_options.ApiUrl))
            {
                return;
            }

            var imagesUrl = _options.ApiUrl.TrimEnd('/');
            var thumbsUrl = Flurl.Url.Combine(imagesUrl, "/thumbs/");

            try
            {
                Task<string> getFullImages = _httpClient.GetStringAsync(imagesUrl);
                Task<string> getThumbnailImages = _httpClient.GetStringAsync(thumbsUrl);

                await Task.WhenAll(getFullImages, getThumbnailImages);

                this.FullImageList = ParseImageResponse(getFullImages.Result);
                this.ThumbnailImageList = ParseImageResponse(getThumbnailImages.Result);
            }
            catch (HttpRequestException)
            {
                // Leave lists empty so the UI can display the empty state.
            }
            catch (JsonException)
            {
                // Leave lists empty if we cannot parse the payloads.
            }
            finally
            {
                this.FullImageList = (this.FullImageList ?? new List<string>()).OrderBy(url => url).ToList();
                this.ThumbnailImageList = (this.ThumbnailImageList ?? new List<string>()).OrderBy(url => url).ToList();
            }
        }


        [BindProperty]
        public IFormFile Upload { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Upload != null && Upload.Length > 0)
            {
                var imagesUrl = _options.ApiUrl;

                using (var image = new StreamContent(Upload.OpenReadStream()))
                {
                    image.Headers.ContentType = new MediaTypeHeaderValue(Upload.ContentType);
                    var response = await _httpClient.PostAsync(imagesUrl, image);
                }
            }
            return RedirectToPage("/Index");
        }

        private static List<string> ParseImageResponse(string payload)
        {
            if (string.IsNullOrWhiteSpace(payload))
            {
                return new List<string>();
            }

            IEnumerable<string> images = Enumerable.Empty<string>();

            try
            {
                images = JsonConvert.DeserializeObject<IEnumerable<string>>(payload) ?? Enumerable.Empty<string>();
            }
            catch (JsonException)
            {
                throw;
            }

            return images
                .Where(url => !string.IsNullOrWhiteSpace(url))
                .ToList();
        }
    }
}
