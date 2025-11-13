# Réservation de Salles de Réunions

**Application web moderne de gestion de réservations des salles des réunions**  
Développée en **juillet 2024** avec **ASP.NET Core MVC 6**, **Entity Framework Core**, **SQL Server** et **Bootstrap 5**.

---

## Fonctionnalités

### Utilisateurs
- Réserver une salle par (date, heure)et par équipement
- Voir ses réservations en cours
- Supprimer une réservation


### Administrateurs
- Gestion complète des utilisateurs
- Gestion des réservations (ajout, modification, suppression)


## Technologies utilisées

| Technologie | Version |
|------------|--------|
| ASP.NET Core MVC | 6.0 |
| Entity Framework Core | 6.0 |
| SQL Server | 2019+ |
| Bootstrap | 5.3 |
| Visual Studio Code | 1.89+ |

---

## Prérequis

- [.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0)
- SQL Server 
- Visual Studio 2022

---



## Captures d’écran

<div align="center">

### Page de connexion
<img src="screenshots/LoginPage.png" alt="Page de connexion" width="800"/>

### Inscription
<img src="screenshots/SignUpPage.png" alt="Page d'inscription" width="800"/>

### Liste des utilisateurs
<img src="screenshots/ListOfUsersPage.png" alt="Liste des utilisateurs" width="800"/>

### Liste des réservations
<img src="screenshots/ListOfReservationPage.png" alt="Liste des réservations" width="800"/>

### Modifier un utilisateur
<img src="screenshots/UpdateUserForm.png" alt="Formulaire de modification utilisateur" width="800"/>

### Modifier une réservation
<img src="screenshots/UpdateReservationForm.png" alt="Formulaire de modification réservation" width="800"/>

</div>
## Installation & Lancement

```bash
# 1. Cloner le projet
git clone https://github.com/ijeouihanane/Projet_Reservation_Salles_Reunions.git
cd Projet_Reservation_Salles_Reunions

# 2. Restaurer les packages
dotnet restore

# 3. Appliquer les migrations (base de données)
dotnet ef database update

# 4. Lancer l'application
dotnet run
