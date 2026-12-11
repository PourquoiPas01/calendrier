using Avalonia.Controls;
using Avalonia.Threading;
using Calendrier_Ilhan.ViewModels;

namespace Calendrier_Ilhan;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _minuterie;

    public MainWindow()
    {
        InitializeComponent();

        // Vérifie régulièrement la date pour déverrouiller le nouveau jour
        // même si l'application reste ouverte toute la nuit.
        _minuterie = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(30)
        };
        _minuterie.Tick += (_, _) => RafraichirAcces();
        _minuterie.Start();

        // Cas d'un retour sur l'application après une mise en veille.
        Activated += (_, _) => RafraichirAcces();
        DataContextChanged += (_, _) => RafraichirAcces();
    }

    private void RafraichirAcces()
    {
        (DataContext as MainWindowViewModel)?.RafraichirAcces();
    }
}
