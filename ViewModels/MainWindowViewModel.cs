using Kurs.Services;
using Kurs.Models;
using Kurs.ViewModels;
using Kurs.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Diagnostics;
using System.Linq;
using ReactiveUI;

namespace Kurs.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        //public string Greeting { get; } = "Welcome to Avalonia!";

        private readonly NavigationService _navigationService;
        [ObservableProperty]
        private object? currentPage;
        [ObservableProperty]
        private string title;





        // Атрибут [RelayCommand] автоматически создаст команду с именем "MyButtonCommand"
        [RelayCommand]
        private void MyButton()
        {
            // Логика, которая сработает при нажатии на кнопку
            Debug.WriteLine("Кнопка была нажата!");
        }






        private string _connectionStatus;

        public string ConnectionStatus
        {
            get => _connectionStatus;
            // Для CommunityToolkit синтаксис выглядит так:
            set => SetProperty(ref _connectionStatus, value);
        }











        public MainWindowViewModel()
        {

            _navigationService = new NavigationService(this);
            _navigationService.RegisterPage("Home", new HomePageViewModel());
            _navigationService.RegisterPage("Publishers", new PublishersViewModel());
            _navigationService.RegisterPage("Readers", new ReadersViewModel());
            _navigationService.RegisterPage("Books", new BooksViewModel());
            _navigationService.RegisterPage("Loans", new LoansViewModel());
            _navigationService.RegisterPage("Reports", new ReportsViewModel());
            _navigationService.RegisterPage("Grafs", new GrafsViewModel());
            _navigationService.RegisterPage("Imports", new ImportsViewModel());

            // Переходим на главную страницу
            _navigationService.NavigateTo("Home");
            title = "Магазин";


            try
            {
                // Создаем контекст (используйте имя вашего сгенерированного контекста)
                using (var db = new AppDbContext())
                {
                    // Пробуем посчитать количество записей в любой таблице
                    // Например, в таблице Издательства или Книги:
                    int count = db.Loans.Count();

                    ConnectionStatus = $"Успешно! Найдено записей Выдач: {count}";
                }
            }
            catch (Exception ex)
            {
                // Если что-то пошло не так (не найден файл, нет провайдера и т.д.)
                ConnectionStatus = $"Ошибка подключения: {ex.Message}";
            }
        }

        [RelayCommand]
        public void Navigate(string pageKey)
        {
            _navigationService.NavigateTo(pageKey);
        }
    }
}
