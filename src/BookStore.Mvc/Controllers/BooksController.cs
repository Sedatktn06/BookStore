using BookStore.Mvc.Models.ApiResponses;
using BookStore.Mvc.Models.BookViewModels;
using BookStore.Mvc.Services.HttpServices;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Mvc.Controllers
{
    public sealed class BooksController : Controller
    {
        private readonly IApiClientService _apiClientService;

        public BooksController(IApiClientService apiClientService)
        {
            _apiClientService = apiClientService;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var result = await _apiClientService.GetAsync<ApiDataResponse<List<BookViewModel>>>("api/books", cancellationToken);

            return View(result?.Data ?? []);
        }

        public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
        {
            var result = await _apiClientService.GetAsync<ApiDataResponse<BookViewModel>>($"api/books/{id}", cancellationToken);
            if (result?.Data is null)
            {
                return NotFound();
            }
            return View(result.Data);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateBookViewModel bookViewModel, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(bookViewModel);
            }
            var result = await _apiClientService.PostAsync<CreateBookViewModel, ApiDataResponse<BookViewModel>>("api/books", bookViewModel, cancellationToken);

            if (result is null || !result.Success)
            {
                ModelState.AddModelError(string.Empty, result?.Message ?? "Kitap eklenirken bir hata oluştu.");
                return View(bookViewModel);
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var result = await _apiClientService.GetAsync<ApiDataResponse<BookViewModel>>($"api/books/{id}", cancellationToken);
            if (result?.Data is null)
            {
                return NotFound();
            }

            var model = new UpdateBookViewModel
            {
                Id = result.Data.Id,
                Title = result.Data.Title,
                AuthorName = result.Data.AuthorName,
                Description = result.Data.Description,
                Isbn = result.Data.Isbn,
                PageCount = result.Data.PageCount,
                Price = result.Data.Price,
                PublishedDate = result.Data.PublishedDate
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateBookViewModel bookViewModel, CancellationToken cancellationToken)
        {
            if (id != bookViewModel.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(bookViewModel);
            }
            var result = await _apiClientService.PutAsync<UpdateBookViewModel, ApiDataResponse<BookViewModel>>($"api/books/{bookViewModel.Id}", bookViewModel, cancellationToken);
            if (result is null || !result.Success)
            {
                ModelState.AddModelError(string.Empty, result?.Message ?? "Kitap güncellenirken bir hata oluştu.");
                return View(bookViewModel);
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await _apiClientService.DeleteAsync<ApiResponse>($"api/books/{id}", cancellationToken);
            if (result is null || !result.Success)
            {
                TempData["ErrorMessage"] =
                result?.Message ?? "Kitap silinirken bir hata oluştu.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
