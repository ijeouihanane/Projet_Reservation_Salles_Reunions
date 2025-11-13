using Microsoft.AspNetCore.Identity;

namespace projet_test_res.Models
{
    public class User : IdentityUser
    {
        public string? Nom { get; set; }  // Nullable
        public string? Prenom { get; set; }  // Nullable
        public string? Fonction { get; set; }  // Nullable
    }
}
