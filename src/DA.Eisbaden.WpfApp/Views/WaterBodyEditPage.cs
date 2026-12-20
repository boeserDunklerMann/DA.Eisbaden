using DA.Eisbaden.Presentation.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;

namespace DA.Eisbaden.WpfApp.Views
{
	/// <ChangeLog>
	/// <Create Datum="20.12.2026" Entwickler="DA" />
	/// </ChangeLog>
	public partial class WaterBodyEditPage : Page
	{
		/// <param name="viewModel">VM aus dem CI-Container</param>
		public WaterBodyEditPage(WaterBodyEditViewModel viewModel)
		{
			InitializeComponent();
			DataContext = viewModel;
			Loaded += (_, _) =>
			{
				if (viewModel.LoadCommand.CanExecute(null))
					viewModel.LoadCommand.Execute(null);
			};
			Unloaded += (_, _) =>
			{
				viewModel.LoadCommand.Cancel();
			};
		}
	}
}