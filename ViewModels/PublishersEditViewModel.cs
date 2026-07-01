using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kurs.Models;
using Kurs.Views;
using System.Threading.Tasks;

namespace Kurs.ViewModels
{
    // Окно добавления издателя
    public partial class PublisherEditViewModel : ViewModelBase
    {
        private readonly Publisher _publisher;
        private readonly PublisherEditWindow _window;

        [ObservableProperty]
        private string _publisherName = string.Empty;

        [ObservableProperty]
        private string? _publisherCity;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        public PublisherEditViewModel(Publisher publisher, PublisherEditWindow window)
        {
            _publisher = publisher;
            _window = window;
            PublisherName = publisher.PublisherName ?? string.Empty;
            PublisherCity = publisher.PublisherCity;
        }

        [RelayCommand]
        private void Save()
        {
            if (string.IsNullOrWhiteSpace(PublisherName))
            {
                ErrorMessage = "Название издателя обязательно!";
                return;
            }

            _publisher.PublisherName = PublisherName.Trim();
            _publisher.PublisherCity = string.IsNullOrWhiteSpace(PublisherCity) ? null : PublisherCity.Trim();

            _window.Close(_publisher);
        }

        [RelayCommand]
        private void Cancel()
        {
            _window.Close(null);
        }
    }
}
