namespace OrderFlow.App;

public partial class App : Application
{
    readonly Artikelseite startseite;

    public App(Artikelseite startseite)
    {
        InitializeComponent();
        this.startseite = startseite;
    }

    protected override Window CreateWindow(IActivationState? zustand) =>
        new(new NavigationPage(startseite));
}
