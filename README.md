# TP4 — Architecture en couches, Repository générique et Identity

**Frameworks de développement (ASP.NET Core MVC)** — Fatma Jallouli — GL3, groupe 1 — INSAT

Application de location de films : catalogue (films, genres), locations (clients, abonnements),
avis (MongoDB) et comptes utilisateurs (ASP.NET Core Identity).

> Les TP1, TP2 et TP3 (validés en classe) sont dans un dépôt séparé :
> https://github.com/fatmajallouli-design/TP1-TP2-TP3-Framework

Le compte rendu (réponses Q1 → Q11) est dans le dossier [`CompteRendu/`](CompteRendu/).

## Prérequis

- Visual Studio 2026 (charge de travail « Développement web et ASP.NET ») ou le SDK .NET 10
- SQL Server LocalDB (installé avec Visual Studio)
- MongoDB en local sur `mongodb://localhost:27017`

## Lancer le projet

1. Cloner le dépôt et ouvrir **`ASPCoreFirstApp.slnx`** (pas le dossier).
2. **Compte administrateur (User Secrets)** — le mot de passe n'est pas dans le code.
   Dans un terminal, dans le dossier du projet :
   ```
   dotnet user-secrets set "Admin:Email" "admin@example.com"
   dotnet user-secrets set "Admin:Password" "Admin123"
   ```
   (ou clic droit sur le projet → *Gérer les secrets utilisateur*).
   Sans ces deux valeurs, l'application s'arrête au démarrage avec un message explicite.
3. Créer les trois bases SQL Server (Console du Gestionnaire de package) :
   ```
   Update-Database -Context ApplicationDbContext
   Update-Database -Context RentalDbContext
   Update-Database -Context AppIdentityDbContext
   ```
4. Démarrer MongoDB (la base `CinemaReviews` est créée au premier avis).
5. Choisir le profil **https** et lancer (F5). Les rôles **Admin** et **Customer** et le compte
   administrateur sont créés automatiquement au premier démarrage.

## Bases de données

| DbContext | Base | Contenu |
|-----------|------|---------|
| `ApplicationDbContext` (= CatalogDbContext du TP) | CinemaDb | Movies, Genres |
| `RentalDbContext` | CinemaRentalDb (schéma `rental`) | Customers, Rentals, MembershipTypes |
| `AppIdentityDbContext` | CinemaIdentityDb | tables `AspNet*` (ApplicationUser avec City et CustomerId) |
| MongoDB | CinemaReviews | collection `reviews` |

## Architecture

Règle de dépendance : **Controller → Service → Repository → DbContext** (aucun contrôleur ne référence un DbContext).

```
Controllers/   MovieController, GenreController, CustomerController, RentalController,
               ReviewController, UserManagementController
Services/      IMovieService, IGenreService, ICustomerService, IRentalService,
               ReviewService, RegistrationService
Repositories/  IGenericRepository<T>, GenericRepository<T>, IMovieRepository, IReviewRepository
Data/          les trois DbContext, Seed/genres.json, Seed/IdentitySeeder.cs
Migrations/    Catalog/, Rental/, Identity/ (une migration par contexte)
Areas/Identity Register (avec Ville), Login, Logout
```

## Autorisations

| Ressource | Règle |
|-----------|-------|
| Liste et détails des films | anonyme |
| Création, édition, suppression de Genre et Movie | rôle Admin |
| Louer un film, Mes locations | utilisateur connecté |
| Liste des utilisateurs (e-mail, ville) | rôle Admin |
