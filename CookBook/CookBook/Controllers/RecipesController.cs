using CookBook.Data;
using CookBook.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace CookBook.Controllers
{
    [Authorize]
    public class RecipesController : Controller
    {
        private const string FavoritesSessionKey = "FavoriteRecipeIds";

        public IActionResult Index(RecipeCategory? category)
        {
            var recipes = StaticData.Recipes.AsEnumerable();
            if (category.HasValue)
                recipes = recipes.Where(r => r.Category == category.Value);

            ViewBag.SelectedCategory = category;
            ViewBag.FavoriteIds = GetFavoriteIds();
            return View(recipes.OrderBy(r => r.Title).ToList());
        }

        public IActionResult Details(int id)
        {
            var recipe = StaticData.Recipes.FirstOrDefault(r => r.Id == id);
            if (recipe == null) return NotFound();

            ViewBag.IsFavorite = GetFavoriteIds().Contains(id);
            return View(recipe);
        }

        public IActionResult Create() => View(new Recipe());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Recipe recipe)
        {
            if (!ModelState.IsValid)
                return View(recipe);

            recipe.CreatedBy = User.Identity?.Name ?? "unknown";
            StaticData.Add(recipe);
            TempData["Message"] = $"\"{recipe.Title}\" was added.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var recipe = StaticData.Recipes.FirstOrDefault(r => r.Id == id);
            if (recipe == null) return NotFound();
            return View(recipe);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Recipe recipe)
        {
            if (id != recipe.Id) return BadRequest();
            if (!ModelState.IsValid)
                return View(recipe);

            if (!StaticData.Update(recipe)) return NotFound();

            TempData["Message"] = $"\"{recipe.Title}\" was updated.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var recipe = StaticData.Recipes.FirstOrDefault(r => r.Id == id);
            if (recipe == null) return NotFound();
            return View(recipe);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            StaticData.Delete(id);
            TempData["Message"] = "Recipe deleted.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleFavorite(int id, string? returnUrl = null)
        {
            var ids = GetFavoriteIds();
            if (!ids.Remove(id))
                ids.Add(id);
            SaveFavoriteIds(ids);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Favorites()
        {
            var ids = GetFavoriteIds();
            var favoriteRecipes = StaticData.Recipes.Where(r => ids.Contains(r.Id)).ToList();
            ViewBag.FavoriteIds = ids;
            return View(favoriteRecipes);
        }

        private List<int> GetFavoriteIds()
        {
            var json = HttpContext.Session.GetString(FavoritesSessionKey);
            if (string.IsNullOrEmpty(json)) return new List<int>();
            return JsonSerializer.Deserialize<List<int>>(json) ?? new List<int>();
        }

        private void SaveFavoriteIds(List<int> ids)
        {
            HttpContext.Session.SetString(FavoritesSessionKey, JsonSerializer.Serialize(ids));
        }
    }
}
