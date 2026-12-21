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
	public sealed partial class OverviewViewModel(IEisbadenRepository repository, INavigationService navigation) : ObservableObject
	{
		private readonly IEisbadenRepository _repo = repository ?? throw new ArgumentNullException(nameof(repository));
		private readonly INavigationService _nav = navigation ?? throw new ArgumentNullException(nameof(navigation));

		#region bound Props
		/// <summary><c>true</c>, solange geladen wird (z. B. für eine Ladeanzeige).</summary>
		[ObservableProperty]
		[NotifyPropertyChangedFor(nameof(IsEmpty))]
		public partial bool IsBusy { get; private set; }

		/// <summary>Fehlermeldung des letzten Ladevorgangs; <c>null</c>, wenn er erfolgreich war.</summary>
		[ObservableProperty]
		[NotifyPropertyChangedFor(nameof(HasError))]
		public partial string? ErrorMessage { get; private set; }

		/// <summary><c>true</c>, wenn das Laden fehlgeschlagen ist.</summary>
		public bool HasError => ErrorMessage is not null;

		[ObservableProperty]
		[NotifyPropertyChangedFor(nameof(IsEmpty))]

		public partial IReadOnlyList<WaterBodyRow> Entries { get; set; } = [];

		/// <summary>
		/// <c>true</c>, wenn nicht geladen wird und es keine Einträge gibt
		/// (z. B. für den Hinweis „Noch keine Einträge“ statt einer leeren Tabelle).
		/// </summary>
		public bool IsEmpty => !IsBusy && Entries.Count == 0;
		#endregion

		#region Relay-Commands
		/// <summary>
		/// Lädt alle Gewässer und ersetzt
		/// </summary>
		/// <returns></returns>
		[RelayCommand]
		private async Task LoadAsync(CancellationToken cancellationToken)
		{
			IsBusy = true;
			ErrorMessage = null;
			try
			{
				IReadOnlyList<WaterBody> entries = await _repo.GetAllWaterBodiesAsync(cancellationToken);
				Entries = entries.Select(WaterBodyRow.From).ToList();
			}
			catch(OperationCanceledException)
			{
				//Seite wurde verlassen -> ignorieren, da kein Fehler
			}
			catch(Exception ex)
			{
				ErrorMessage = $"Die Einträge konnten nicht geladen werden: {ex.Message}";
			}
			finally
			{
				IsBusy = false;
			}
		}

		[RelayCommand]
		private void OpenWaterBody(int waterBodyID)
		{
			_nav.GoToWaterBodyAsync(waterBodyID);
		}

		[RelayCommand]
		private void NewWaterBody()
		{
			_nav.GoToNewWaterBodyAsync();
		}
		#endregion
	}
}