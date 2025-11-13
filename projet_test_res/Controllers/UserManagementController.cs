using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using projet_test_res.Models;
using System.Threading.Tasks;

[Authorize(Roles = "Admin")] // Autoriser uniquement les administrateurs
public class UserManagementController : Controller
{
    private readonly UserManager<User> _userManager;

    public UserManagementController(UserManager<User> userManager)
    {
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var users = _userManager.Users; // Récupérer tous les utilisateurs
        return View(users);
    }

    public async Task<IActionResult> Edit(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }
        return View(user);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(User user)
    {
        if (ModelState.IsValid)
        {
            var existingUser = await _userManager.FindByIdAsync(user.Id);
            if (existingUser == null)
            {
                return NotFound();
            }

            // Vérification de l'unicité de l'email
            var emailExists = await _userManager.Users.AnyAsync(u => u.Email == user.Email && u.Id != user.Id);
            if (emailExists)
            {
                ModelState.AddModelError("Email", "Cet email est déjà utilisé.");
                return View(user);
            }

            // Mettre à jour l'email et le nom d'utilisateur avec l'email
            existingUser.Email = user.Email;
            existingUser.UserName = user.Email;  // Stocker l'email dans UserName
            existingUser.Nom = user.Nom;
            existingUser.Prenom = user.Prenom;
            existingUser.Fonction = user.Fonction;

            await _userManager.UpdateAsync(existingUser);
            return RedirectToAction(nameof(Index));
        }
        return View(user);
    }



    public async Task<IActionResult> Delete(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }
        return View(user);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user != null)
        {
            await _userManager.DeleteAsync(user);
        }
        return RedirectToAction(nameof(Index));
    }
}
