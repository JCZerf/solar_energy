using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SolarEnergy.Data;
using SolarEnergy.Models;
using SolarEnergy.ViewModels;

namespace SolarEnergy.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public HomeController(
            ILogger<HomeController> logger,
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context)
        {
            _logger = logger;
            _userManager = userManager;
            _context = context;
        }

        // Páginas públicas
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            await SetUserTypeInViewData();
            
            // Se o usuário está logado, redireciona para o dashboard apropriado
            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);

                if (user != null)
                {
                    return user.UserType switch
                    {
                        UserType.Company => RedirectToAction(nameof(CompanyRedirect)),
                        UserType.Administrator => RedirectToAction(nameof(AdminDashboard)),
                        UserType.Client => RedirectToAction(nameof(SearchCompanies)), // Cliente vai direto para buscar empresas
                        _ => RedirectToAction(nameof(SearchCompanies))
                    };
                }

                return RedirectToAction(nameof(SearchCompanies));
            }
            
            return View();
        }

        [AllowAnonymous]
        public async Task<IActionResult> About()
        {
            await SetUserTypeInViewData();
            return View();
        }

        [AllowAnonymous]
        public async Task<IActionResult> Contact()
        {
            await SetUserTypeInViewData();
            return View();
        }

        [AllowAnonymous]
        public async Task<IActionResult> Privacy()
        {
            await SetUserTypeInViewData();
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        [AllowAnonymous]
        public async Task<IActionResult> Error()
        {
            await SetUserTypeInViewData();
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        // Ações protegidas (exigem login)
        [Authorize]
        public async Task<IActionResult> Dashboard()
        {
            await SetUserTypeInViewData();
            return View();
        }

        [Authorize]
        public async Task<IActionResult> Leads()
        {
            await SetUserTypeInViewData();
            return View();
        }

        [Authorize]
        public async Task<IActionResult> AdminDashboard()
        {
            await SetUserTypeInViewData();
            return View();
        }

        [Authorize]
        public async Task<IActionResult> Simulation()
        {
            await SetUserTypeInViewData();
            return View();
        }

        [Authorize]
        public async Task<IActionResult> Evaluations()
        {
            await SetUserTypeInViewData();
            return View();
        }

        [Authorize]
        public async Task<IActionResult> Quotes()
        {
            await SetUserTypeInViewData();
            return View();
        }

        [Authorize]
        public async Task<IActionResult> CompanyPanel()
        {
            await SetUserTypeInViewData();
            return View();
        }

        [Authorize]
        public async Task<IActionResult> UserDashboard()
        {
            await SetUserTypeInViewData();
            return View();
        }

        [Authorize]
        public async Task<IActionResult> SearchCompanies(string? term)
        {
            var searchTerm = term?.Trim();

            var query = _context.Users
                .AsNoTracking()
                .Where(u => u.UserType == UserType.Company && u.IsActive);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(u =>
                    (u.CompanyTradeName != null && EF.Functions.Like(u.CompanyTradeName, $"%{searchTerm}%")) ||
                    (u.CompanyLegalName != null && EF.Functions.Like(u.CompanyLegalName, $"%{searchTerm}%")) ||
                    (u.Location != null && EF.Functions.Like(u.Location, $"%{searchTerm}%")));
            }

            var companies = await query
                .OrderBy(u => u.CompanyTradeName ?? u.CompanyLegalName ?? u.FullName)
                .Select(u => new CompanySummaryViewModel
                {
                    Id = u.Id,
                    Name = u.CompanyTradeName ?? u.CompanyLegalName ?? u.FullName,
                    LegalName = u.CompanyLegalName,
                    TradeName = u.CompanyTradeName,
                    Location = u.Location,
                    Phone = u.CompanyPhone ?? u.PhoneNumber,
                    Website = u.CompanyWebsite,
                    Description = u.CompanyDescription,
                    ServiceType = u.ServiceType,
                    // Calcular média de avaliações para cada empresa
                    AverageRating = _context.CompanyReviews
                        .Where(r => r.CompanyId == u.Id && r.Rating.HasValue)
                        .Average(r => (double?)r.Rating) ?? 0,
                    TotalReviews = _context.CompanyReviews
                        .Count(r => r.CompanyId == u.Id && r.Rating.HasValue)
                })
                .ToListAsync();

            var model = new CompanySearchViewModel
            {
                SearchTerm = searchTerm,
                Companies = companies
            };

            await SetUserTypeInViewData();
            return View(model);
        }

        [Authorize]
        public async Task<IActionResult> CompanyDetails(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var company = await _context.Users
                .AsNoTracking()
                .Where(u => u.Id == id && u.UserType == UserType.Company && u.IsActive)
                .FirstOrDefaultAsync();

            if (company == null)
            {
                return NotFound();
            }

            var currentUser = await _userManager.GetUserAsync(User);
            var currentUserId = currentUser?.Id;

            // Verificar se o usuário já tem orçamento com esta empresa
            Quote? existingQuote = null;
            if (currentUser != null && currentUser.UserType == UserType.Client)
            {
                existingQuote = await _context.Quotes
                    .AsNoTracking()
                    .FirstOrDefaultAsync(q => q.ClientId == currentUserId && q.CompanyId == id);
            }

            // Buscar avaliações da empresa
            var reviews = await _context.CompanyReviews
                .AsNoTracking()
                .Include(r => r.Reviewer)
                .Where(r => r.CompanyId == id)
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new CompanyReviewViewModel
                {
                    Id = r.Id,
                    ReviewerName = r.Reviewer.FullName,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt,
                    IsCurrentUserReview = r.ReviewerId == currentUserId
                })
                .ToListAsync();

            // Calcular média das avaliações
            var ratingsWithValues = reviews.Where(r => r.Rating.HasValue).ToList();
            var averageRating = ratingsWithValues.Any() ? ratingsWithValues.Average(r => r.Rating!.Value) : 0;

            // Verificar se o usuário atual pode avaliar
            var canUserReview = currentUser != null && 
                               currentUser.UserType == UserType.Client && 
                               currentUser.Id != id;

            // Verificar se o usuário já deu uma nota
            var hasUserAlreadyRated = reviews.Any(r => r.IsCurrentUserReview && r.Rating.HasValue);

            var model = new CompanyDetailsViewModel
            {
                Id = company.Id,
                Name = company.CompanyTradeName ?? company.CompanyLegalName ?? company.FullName,
                LegalName = company.CompanyLegalName,
                TradeName = company.CompanyTradeName,
                Location = company.Location,
                Phone = company.CompanyPhone ?? company.PhoneNumber,
                Website = company.CompanyWebsite,
                Description = company.CompanyDescription,
                ProfileImagePath = company.ProfileImagePath,
                AverageRating = averageRating,
                TotalReviews = ratingsWithValues.Count,
                Reviews = reviews,
                CanUserReview = canUserReview,
                HasUserAlreadyRated = hasUserAlreadyRated,
                HasExistingQuote = existingQuote != null,
                ExistingQuoteId = existingQuote?.QuoteId
            };

            await SetUserTypeInViewData();
            return View(model);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(AddReviewViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Por favor, corrija os erros no formulário.";
                return RedirectToAction(nameof(CompanyDetails), new { id = model.CompanyId });
            }

            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null || currentUser.UserType != UserType.Client)
            {
                TempData["ErrorMessage"] = "Apenas clientes podem avaliar empresas.";
                return RedirectToAction(nameof(CompanyDetails), new { id = model.CompanyId });
            }

            // Verificar se a empresa existe
            var companyExists = await _context.Users
                .AnyAsync(u => u.Id == model.CompanyId && u.UserType == UserType.Company && u.IsActive);

            if (!companyExists)
            {
                return NotFound();
            }

            // Verificar se já existe uma avaliação deste usuário para esta empresa
            var existingReview = await _context.CompanyReviews
                .FirstOrDefaultAsync(r => r.CompanyId == model.CompanyId && r.ReviewerId == currentUser.Id);

            if (existingReview != null)
            {
                // Atualizar avaliação existente
                existingReview.Comment = model.Comment;
                existingReview.UpdatedAt = DateTime.Now;
                
                // Só permite alterar a nota se ainda não tinha nota
                if (existingReview.Rating == null && model.Rating.HasValue)
                {
                    existingReview.Rating = model.Rating.Value;
                }

                _context.CompanyReviews.Update(existingReview);
                TempData["SuccessMessage"] = "Sua avaliação foi atualizada com sucesso!";
            }
            else
            {
                // Criar nova avaliação
                var review = new CompanyReview
                {
                    CompanyId = model.CompanyId,
                    ReviewerId = currentUser.Id,
                    Rating = model.Rating,
                    Comment = model.Comment,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                _context.CompanyReviews.Add(review);
                TempData["SuccessMessage"] = "Sua avaliação foi adicionada com sucesso!";
            }

            await _context.SaveChangesAsync();
            
            return RedirectToAction(nameof(CompanyDetails), new { id = model.CompanyId });
        }

        [Authorize]
        public async Task<IActionResult> CompanyRedirect()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction(nameof(Index));
            }

            if (user.UserType != UserType.Company)
            {
                return RedirectToAction(nameof(SearchCompanies));
            }

            ViewData["Title"] = "Central da Empresa";
            ViewBag.CompanyName = user.CompanyTradeName ?? user.CompanyLegalName ?? user.FullName;
            await SetUserTypeInViewData();
            return View();
        }

        private async Task SetUserTypeInViewData()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    ViewData["UserType"] = user.UserType;
                }
            }
        }
    }
}
