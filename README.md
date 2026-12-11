# 24 FACES B

Calendrier de l'avent musical en C# / .NET 8 avec **Avalonia UI**, en architecture **MVVM**.
L'application présente 24 pochettes qui se déverrouillent jour après jour, chacune associée
à un morceau, une ambiance, une description poétique et un petit rituel d'écoute.

## Arborescence

```text
Calendrier_Ilhan/
├── Calendrier_Ilhan.csproj        # Cible net8.0 + paquets NuGet
├── Calendrier_Ilhan.slnx         # Solution Rider / .NET
├── app.manifest                  # Manifeste Windows
├── Program.cs                    # Point d'entrée Avalonia
├── App.axaml                     # Palette, polices, styles globaux
├── App.axaml.cs                  # Création de la fenêtre + DataContext
├── MainWindow.axaml              # Écran calendrier + overlay pochette
├── MainWindow.axaml.cs
├── Models/
│   └── Pochette.cs               # Modèle immuable (Jour, Ambiance, Titre…)
├── Data/
│   └── PochetteData.cs           # Les 24 entrées, en liste statique
├── ViewModels/
│   ├── MainWindowViewModel.cs    # 24 cartes, sélection, ouverture/fermeture
│   └── PochetteViewModel.cs      # Carte + détail, couleurs, motifs, YouTube
├── Controls/
│   ├── DisqueVinyle.axaml        # Disque dessiné en XAML (réutilisable)
│   ├── DisqueVinyle.axaml.cs
│   ├── Cadenas.axaml             # Cadenas des jours verrouillés
│   └── Cadenas.axaml.cs
└── Services/
    ├── CalendrierAcces.cs        # Règle de déverrouillage selon la date
    └── Navigateur.cs             # Navigateur par défaut + repli xdg-open
```

## Lancement

Prérequis : SDK **.NET 8** (ou supérieur) et un environnement de bureau Linux.

```bash
# À la racine du projet
dotnet restore
dotnet build
dotnet run
```

Dans Rider : ouvrir `Calendrier_Ilhan.slnx` (ou le dossier), puis lancer la configuration
`Calendrier_Ilhan`.

> Si seule une runtime .NET plus récente que 8.0 est installée, on peut démarrer avec
> `DOTNET_ROLL_FORWARD=LatestMajor dotnet run`. Le projet reste bien ciblé sur `net8.0`.

## Paquets NuGet

| Paquet | Version | Rôle |
|---|---|---|
| `Avalonia` | 12.1.5 | Framework UI |
| `Avalonia.Desktop` | 12.1.5 | Backends Windows / Linux / macOS |
| `Avalonia.Themes.Fluent` | 12.1.5 | Thème de base |
| `Avalonia.Fonts.Inter` | 12.1.5 | Police sans-serif embarquée |
| `CommunityToolkit.Mvvm` | 8.3.2 | `ObservableObject`, `RelayCommand` |

Pour recréer ces références sur un projet neuf :

```bash
dotnet add package Avalonia --version 12.1.5
dotnet add package Avalonia.Desktop --version 12.1.5
dotnet add package Avalonia.Themes.Fluent --version 12.1.5
dotnet add package Avalonia.Fonts.Inter --version 12.1.5
dotnet add package CommunityToolkit.Mvvm --version 8.3.2
```

Création d'un projet Avalonia vierge, si nécessaire :

```bash
dotnet new install Avalonia.Templates
dotnet new avalonia.app -n Calendrier_Ilhan -f net8.0
```

## Fonctionnement

- **Écran calendrier** : en-tête, héro avec pochette orange inclinée et vinyle, grille
  `ItemsControl` + `UniformGrid` de 6 colonnes (24 cartes, donc 4 lignes), pied de page.
- **Overlay pochette** : s'ouvre au clic sur une carte ou sur « Ouvrir la première pochette ↗ ».
  `Échap` ou « Fermer × » referme l'overlay.
- **Déverrouillage quotidien** : la date locale est comparée au calendrier de décembre.
  - avant le 1er décembre : les 24 pochettes sont verrouillées ;
  - du 1er au 24 décembre : tous les jours écoulés et le jour courant sont ouverts ;
  - à partir du 24 décembre : les 24 pochettes restent ouvertes pour le mois.
  Hors décembre, le calendrier se réinitialise pour l'édition suivante.
- **Cartes verrouillées** : cadenas dessiné en XAML, carte légèrement atténuée,
  mention « OUVRE LE XX DÉC. » et clic désactivé.
- **Rafraîchissement** : `MainWindow` vérifie la date toutes les 30 secondes, à l'activation
  de la fenêtre et au chargement. Un jour peut donc s'ouvrir à minuit sans redémarrer.
- **Navigation** : « Pochette suivante → » avance uniquement parmi les jours déjà ouverts.
  S'il n'y a plus de pochette disponible après la courante, le bouton devient
  « Retour au calendrier » et referme l'overlay.
- **YouTube** : le bouton ouvre une recherche `titre + artiste` dans le navigateur par défaut
  (`Process.Start` avec `UseShellExecute`, repli `xdg-open` sous Linux).

## Règle de date et tests

Toute la logique de déverrouillage est isolée dans `Services/CalendrierAcces.cs`.
Pour prévisualiser une date précise, le ViewModel accepte une horloge injectable :

```csharp
// Aperçu de l'application au 5 décembre 2026
var vm = new MainWindowViewModel(() => new DateTime(2026, 12, 5));
```

Sans argument, `MainWindowViewModel` utilise simplement `DateTime.Today`.

## Personnalisation

- Les couleurs sont des `SolidColorBrush` nommés dans `App.axaml`
  (`Creme`, `VertFonce`, `Orange`, `Lilas`, `Jaune`, `VertSauge`, `RoseSaumon`…).
- Les polices sont définies par `PoliceSerif` (Georgia / DejaVu Serif / Liberation Serif)
  et `PoliceSans` (Inter embarquée, avec replis système).
- Les 24 morceaux et leurs textes se modifient dans `Data/PochetteData.cs`.
- Le disque vinyle et le cadenas sont des `UserControl` réutilisables, dessinés en XAML.
- La règle d'ouverture (dates, réinitialisation, statut) se modifie uniquement dans
  `Services/CalendrierAcces.cs`.
