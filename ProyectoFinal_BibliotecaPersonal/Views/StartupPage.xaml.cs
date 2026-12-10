using ProyectoFinal_BibliotecaPersonal.Services;
using ProyectoFinal_BibliotecaPersonal.ViewModels;

namespace ProyectoFinal_BibliotecaPersonal.Views;

public partial class StartupPage : ContentPage
{
    private readonly DatabaseService databaseService;

    private bool initializationInProgress;
    private bool initializationCompleted;
    private readonly StatisticsViewModel statisticsViewModel;
    private readonly SearchViewModel searchviewmodel;

    public StartupPage(
        DatabaseService databaseService,
        StatisticsViewModel statisticsViewModel,
        SearchViewModel searchviewmodel)
    {
        InitializeComponent();

        this.databaseService = databaseService;
        this.statisticsViewModel = statisticsViewModel;
        this.searchviewmodel = searchviewmodel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await InitializeDatabaseAsync();
    }

    private async Task InitializeDatabaseAsync()
    {
        if (initializationInProgress || initializationCompleted)
            return;

        initializationInProgress = true;

        LoadingIndicator.IsVisible = true;
        LoadingIndicator.IsRunning = true;
        RetryButton.IsVisible = false;

        StatusLabel.Text = "Preparando tu biblioteca...";

        try
        {
            //await Task.Delay(2000); // Solo para probar la pantalla

            await databaseService.InitializeAsync();

            initializationCompleted = true;
        }
        catch (Exception ex)
        {
            StatusLabel.Text =
                $"No se pudo inicializar la base de datos.\n{ex.Message}";

            RetryButton.IsVisible = true;
        }
        finally
        {
            LoadingIndicator.IsRunning = false;
            LoadingIndicator.IsVisible = false;

            initializationInProgress = false;
        }

        if (initializationCompleted && Window is not null)
        {
            Window.Page = new AppShell(
                databaseService,
                statisticsViewModel,
                searchviewmodel);
        }
    }

    private async void OnRetryClicked(object sender, EventArgs e)
    {
        await InitializeDatabaseAsync();
    }
}
