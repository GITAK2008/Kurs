using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kurs.Models;
using Kurs.Views;

namespace Kurs.ViewModels
{
    public partial class ReaderEditViewModel : ViewModelBase
    {
        private readonly Reader _reader;
        private readonly ReaderEditWindow _window;

        [ObservableProperty]
        private string _readerFullName = string.Empty;

        [ObservableProperty]
        private string? _readerAddress;

        [ObservableProperty]
        private string? _readerPhone;

        [ObservableProperty]
        private string _errorMessage3 = string.Empty;

        public ReaderEditViewModel(Reader reader, ReaderEditWindow window)
        {
            _reader = reader;
            _window = window;
            ReaderFullName = reader.ReaderFullName ?? string.Empty;
            ReaderAddress = reader.ReaderAddress;
            ReaderPhone = reader.ReaderPhone;
        }

        [RelayCommand]
        private void Save()
        {
            if (string.IsNullOrWhiteSpace(ReaderFullName))
            {
                ErrorMessage3 = "ФИО обязательно!";
                return;
            }

            _reader.ReaderFullName = ReaderFullName.Trim();
            _reader.ReaderAddress = string.IsNullOrWhiteSpace(ReaderAddress) ? null : ReaderAddress.Trim();
            _reader.ReaderPhone = string.IsNullOrWhiteSpace(ReaderPhone) ? null : ReaderPhone.Trim();

            _window.Close(_reader);
        }

        [RelayCommand]
        private void Cancel()
        {
            _window.Close(null);
        }
    }
}