using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DA.Eisbaden.Core.Abstractions;
using DA.Eisbaden.Core.Domain;
using DA.Eisbaden.Presentation.Abstractions;
using System.Collections.ObjectModel;

namespace DA.Eisbaden.Presentation.ViewModels
{
	/// <ChangeLog>
	/// <Create Datum="20.12.2026" Entwickler="DA" />
	/// </ChangeLog>
	public partial class WaterBodyEditViewModel(IEisbadenRepository repository,
		INavigationService navigation,
		IFileDialogService fileDlg) : ObservableObject
	{
		private readonly IEisbadenRepository _repo = repository ?? throw new ArgumentNullException(nameof(repository));
		private readonly INavigationService _nav = navigation ?? throw new ArgumentNullException(nameof(navigation));
		private readonly IFileDialogService _fileDlg = fileDlg ?? throw new ArgumentNullException(nameof(fileDlg));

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
		[NotifyPropertyChangedFor(nameof(IsNew))]
		[NotifyPropertyChangedFor(nameof(Images))]
		[NotifyPropertyChangedFor(nameof(TemperatureEntries))]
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

		public bool IsNew => Entry?.Id == 0;
		public ObservableCollection<WaterBodyImage> Images { get; set; } = [];

		public IEnumerable<TemperatureEntry>? TemperatureEntries => Entry?.TemperatureEntries;

		#endregion

		#region Relay-Commands
		[RelayCommand]
		private async Task LoadAsync()
		{
			IsBusy = true;
			try
			{
				if (WaterBodyID == 0)

					Entry = new() { Name = "" };
				else
				{
					Entry = await _repo.GetWaterBodyByIDAsync(WaterBodyID);
					Entry.Images.ToList().ForEach(Images.Add);
				}
			}
			catch (OperationCanceledException)
			{
				//Seite wurde verlassen -> ignorieren, da kein Fehler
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

		[RelayCommand]
		private async Task SaveAsync()
		{
			try
			{
				IsBusy = true;
				if (IsNew && Entry != null)
				{
					await _repo.SaveNewWaterBodyAsync(Entry);
					// DONE: fire changed-event, because we got a new ID for the Entry, so IsNew has changed
					OnPropertyChanged(nameof(IsNew));
				}
				else
					await _repo.SaveRepositoryAsync();
			}
			catch (Exception ex)
			{
				ErrorMessage = $"Die Einträge konnten nicht gespeichert werden: {ex.Message}";
			}
			finally
			{
				IsBusy = false;
			}
		}

		[RelayCommand]
		private async Task CancelAsync()
		{
			await _nav.GoBackAsync();
		}

		[RelayCommand]
		private async Task AddImageAsync()
		{
			string? imageFilename = _fileDlg.OpenFile("Bilder|*.jp*g;*.png");
			if (imageFilename !=null && Entry != null)
			{
				var buffer = File.ReadAllBytes(imageFilename);
				WaterBodyImage wbi = new() { Image = buffer };
				Entry.Images.Add(wbi);
				Images.Add(wbi);
				await _repo.SaveRepositoryAsync();
			}
		}

		[RelayCommand]
		private async Task RemoveImageAsync(WaterBodyImage image)
		{
			await _repo.DeleteWaterBodyImageAsync(image);
			Images.Remove(image);
		}

		[RelayCommand]
		private async Task DeleteAsync()
		{
			if (Entry == null || IsNew) // das kann ich nicht löschen!
				throw new ApplicationException("kann keinen nicht-vorhandenen Eintrag löschen.");
			await _repo.DeleteWaterBodyAsync(Entry!);
			await _nav.GoBackAsync();
		}
		#endregion
	}
}