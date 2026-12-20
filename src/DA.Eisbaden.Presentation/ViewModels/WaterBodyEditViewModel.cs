using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DA.Eisbaden.Core.Abstractions;
using DA.Eisbaden.Core.Domain;
using DA.Eisbaden.Presentation.Abstractions;
using Google.Protobuf.WellKnownTypes;
using System;
using System.Collections.Generic;
using System.Text;

namespace DA.Eisbaden.Presentation.ViewModels
{
	/// <ChangeLog>
	/// <Create Datum="20.12.2026" Entwickler="DA" />
	/// </ChangeLog>
	public partial class WaterBodyEditViewModel(IEisbadenRepository repository, INavigationService navigation) : ObservableObject
	{
		private readonly IEisbadenRepository _repo = repository ?? throw new ArgumentNullException(nameof(repository));
		private readonly INavigationService _nav = navigation ?? throw new ArgumentNullException(nameof(navigation));

		#region bound Props
		[ObservableProperty]
		[NotifyPropertyChangedFor(nameof(IsEmpty))]
		public partial bool IsBusy { get; private set; }

		/// <summary>
		/// <c>true</c>, wenn nicht geladen wird und es keine Einträge gibt
		/// (z. B. für den Hinweis „Noch keine Einträge“ statt einer leeren Tabelle).
		/// </summary>
		public bool IsEmpty => !IsBusy && Entry == null;

		[ObservableProperty]
		[NotifyPropertyChangedFor(nameof(IsEmpty))]
		public partial WaterBody? Entry { get; private set; }
		/// <summary>
		/// Die ID unsres darzustellenden Gewässers
		/// </summary>
		[ObservableProperty]
		public partial int WaterBodyID { get; set; }

		[ObservableProperty]
		[NotifyPropertyChangedFor(nameof(HasError))]
		public partial string? ErrorMessage { get; private set; }

		/// <summary><c>true</c>, wenn das Laden fehlgeschlagen ist.</summary>
		public bool HasError => ErrorMessage is not null;

		public bool IsNew => Entry?.CreatedAt == null;

		/// <summary>
		/// Name des Gewässers
		/// </summary>
		#endregion

		#region Relay-Commands
		[RelayCommand]
		private async Task LoadAsync()
		{
			IsBusy = true;
			try
			{
				Entry = await _repo.GetWaterBodyByIDAsync(WaterBodyID);
			}
			catch (OperationCanceledException)
			{
				//Seite wurde verlassen -> ignoriereen, da kein Fehler
			}
			catch (Exception ex)
			{
				ErrorMessage = $"Die Einträge konnten nicht geladen werden: {ex.Message}";
			}
			finally
			{
				IsBusy = false;
			}
		}
		#endregion
	}
}