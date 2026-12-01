using Microsoft.UI.Xaml;



namespace DesafioMatematico.WinUI
{



    public partial class App : MauiWinUIApplication
    {




        public App()
        {
            this.InitializeComponent();
        }

        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }

}
