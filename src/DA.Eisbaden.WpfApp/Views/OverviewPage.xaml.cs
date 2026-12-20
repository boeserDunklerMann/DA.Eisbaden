using DA.Eisbaden.Presentation.ViewModels;
using System.Windows.Controls;

namespace DA.Eisbaden.WpfApp.Views
{
	/// <summary>
	/// Interaction logic for OverviewPage.xaml
	/// </summary>
	public partial class OverviewPage : Page
	{
		/// <param name="viewModel">kommt aus dem DI-Container (siehe App.OnStartup)</param>
		public OverviewPage(OverviewViewModel viewModel)
		{
			InitializeComponent();
			DataContext = viewModel;
		}
	}
}
