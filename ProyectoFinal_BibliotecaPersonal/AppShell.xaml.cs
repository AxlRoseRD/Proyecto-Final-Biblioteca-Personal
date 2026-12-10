using ProyectoFinal_BibliotecaPersonal.Services;
using ProyectoFinal_BibliotecaPersonal.Views;
using ProyectoFinal_BibliotecaPersonal.ViewModels;

namespace ProyectoFinal_BibliotecaPersonal;

public partial class AppShell : Shell
{
    public AppShell(
        DatabaseService databaseService,
        StatisticsViewModel statisticsViewModel,
        SearchViewModel searchViewModel)
    {
        InitializeComponent();

        var searchContent =
            this.FindByName<ShellContent>("SearchShellContent");

        if (searchContent == null)
        {
            throw new InvalidOperationException(
                "No se encontró SearchShellContent.");
        }

        searchContent.ContentTemplate =
            new DataTemplate(() => new SearchPage(searchViewModel));

        // Configurar LibraryPage
        var libraryContent =
            this.FindByName<ShellContent>("LibraryShellContent");

        if (libraryContent == null)
            throw new InvalidOperationException(
                "No se encontró LibraryShellContent.");

        libraryContent.ContentTemplate =
            new DataTemplate(() => new LibraryPage(databaseService));

        // Configurar StatisticsPage
        var statisticsContent =
            this.FindByName<ShellContent>("StatisticsShellContent");

        if (statisticsContent == null)
            throw new InvalidOperationException(
                "No se encontró StatisticsShellContent.");

        statisticsContent.ContentTemplate =
            new DataTemplate(() => new StatisticsPage(statisticsViewModel));

        // Registrar rutas secundarias
        Routing.RegisterRoute("bookdetail", typeof(BookDetailPage));
        Routing.RegisterRoute("addbook", typeof(AddBookPage));
    }
}