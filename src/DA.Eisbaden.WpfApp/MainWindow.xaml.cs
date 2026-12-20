using DA.Eisbaden.WpfApp.Services;
using DA.Eisbaden.WpfApp.Views;
using System.Windows;

namespace DA.Eisbaden.WpfApp
{
	/// <summary>
	/// Interaction logic for MainWindow.xaml
	/// </summary>
	/// <ChangeLog>
	/// <Change Datum="20.12.2026" Entwickler="Claude">Navigation per DI: Frame an den WpfNavigationService übergeben, Startseite OverviewPage</Change>
	/// </ChangeLog>
	public partial class MainWindow : Window
	{
		public MainWindow(WpfNavigationService navigation)
		{
			InitializeComponent();
			navigation.Initialize(MainFrame);
			navigation.NavigateTo<OverviewPage>();
		}
	}
}
