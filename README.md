# 🎓 Takara - Système de Gestion Scolaire pour le Niger

Application SaaS de gestion scolaire conçue pour les établissements du Niger (Collèges et Lycées).

## 📁 Structure du Projet

```
Takara/
├── backend/                          # API .NET 8 (Clean Architecture)
│   ├── Takara.sln                   # Solution Visual Studio
│   └── src/
│       ├── Takara.Domain/           # 🏛️ Couche Domaine (Entités métier)
│       │   ├── Common/
│       │   │   └── BaseEntity.cs    # Classe de base avec SchoolId (Multi-tenancy)
│       │   └── Entities/
│       │       ├── School.cs        # École (Tenant principal)
│       │       ├── Student.cs       # Élève
│       │       ├── Classroom.cs     # Classe (6ème A, Terminale D, etc.)
│       │       ├── Subject.cs       # Matière (Maths, Français, etc.)
│       │       ├── Course.cs        # Liaison Classe-Matière + Coefficient
│       │       ├── Grade.cs         # Note
│       │       └── Period.cs        # Période (Trimestre/Semestre)
│       │
│       ├── Takara.Application/      # 📋 Couche Application (Logique métier)
│       │   ├── Interfaces/
│       │   │   ├── ITenantService.cs
│       │   │   └── IGradeCalculationService.cs
│       │   ├── Services/
│       │   │   └── GradeCalculationService.cs  # Calcul des moyennes
│       │   └── DependencyInjection.cs
│       │
│       ├── Takara.Infrastructure/   # 🔧 Couche Infrastructure (EF Core, DB)
│       │   ├── Data/
│       │   │   └── ApplicationDbContext.cs  # Context avec Global Query Filters
│       │   ├── Services/
│       │   │   └── TenantService.cs         # Service Multi-tenancy
│       │   └── DependencyInjection.cs
│       │
│       └── Takara.API/              # 🌐 Couche API (Controllers)
│           ├── Controllers/
│           │   ├── StudentsController.cs
│           │   └── GradesController.cs
│           ├── Program.cs
│           └── appsettings.json
│
└── frontend/                         # Vue.js 3 + Tailwind CSS
    ├── package.json
    ├── vite.config.js
    ├── tailwind.config.js
    ├── index.html
    └── src/
        ├── main.js
        ├── App.vue
        ├── style.css
        └── components/
            └── StudentList.vue       # Liste des élèves (Responsive)
```

## 🏗️ Architecture

### Multi-Tenancy par SchoolId
Chaque école est isolée grâce à un `SchoolId` présent dans toutes les entités. Les données sont automatiquement filtrées via les **Global Query Filters** d'EF Core.

### Calcul des Moyennes (Système Nigérien)
```
Moyenne Générale = Σ(Moyenne_Matière × Coefficient) / Σ(Coefficients)
```

Les coefficients varient selon la classe et la série (ex: Maths coef 5 en Terminale D, coef 2 en Terminale A).

## 🚀 Démarrage

### Backend (.NET 8)

```bash
# Naviguer vers le dossier backend
cd backend

# Restaurer les packages
dotnet restore

# Configurer la base de données PostgreSQL dans appsettings.Development.json
# "ConnectionStrings": {
#   "DefaultConnection": "Host=localhost;Port=5432;Database=takara_dev;Username=postgres;Password=postgres"
# }

# Appliquer les migrations (à créer)
dotnet ef migrations add InitialCreate --project src/Takara.Infrastructure --startup-project src/Takara.API
dotnet ef database update --project src/Takara.Infrastructure --startup-project src/Takara.API

# Lancer l'API
dotnet run --project src/Takara.API
```

L'API sera disponible sur `https://localhost:7001` avec Swagger.

### Frontend (Vue.js 3)

```bash
# Naviguer vers le dossier frontend
cd frontend

# Installer les dépendances
npm install

# Lancer le serveur de développement
npm run dev
```

L'application sera disponible sur `http://localhost:5173`.

## 📱 Design Responsive

Le composant `StudentList.vue` s'adapte automatiquement :

| Écran | Affichage |
|-------|-----------|
| **Desktop** (≥768px) | Tableau classique avec colonnes |
| **Mobile** (<768px) | Cartes verticales avec photo, nom et bouton d'action |

Classes Tailwind utilisées :
- `hidden md:block` - Affiche le tableau uniquement sur desktop
- `md:hidden` - Affiche les cartes uniquement sur mobile

## 🎨 Palette de Couleurs

Inspirée du drapeau du Niger :
- **Orange** (`#E05206`) - Couleur principale
- **Vert** (`#0DB02B`) - Couleur secondaire
- **Blanc** - Arrière-plans

## 📊 Endpoints API

| Méthode | Endpoint | Description |
|---------|----------|-------------|
| GET | `/api/students` | Liste des élèves (paginée, filtrable) |
| GET | `/api/students/{id}` | Détails d'un élève |
| GET | `/api/grades/report-card/{studentId}/{periodId}` | Bulletin de notes |
| GET | `/api/grades/ranking/{classroomId}/{periodId}` | Classement de la classe |

## 🇳🇪 Contexte Niger

- **Niveaux** : 6ème → 3ème (Collège) + Seconde → Terminale (Lycée)
- **Séries** : A (Littéraire), C (Scientifique Maths), D (Scientifique SVT)
- **Périodes** : Trimestriel (3 trimestres/an)
- **Évaluations** : Interrogations, Devoirs, Compositions (60% du poids)
- **Régions** : Niamey, Dosso, Maradi, Tahoua, Zinder, Agadez, Diffa, Tillabéri

## 📝 Licence

MIT
