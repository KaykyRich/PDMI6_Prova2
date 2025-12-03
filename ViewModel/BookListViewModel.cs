using MauiApp1.Model;
using MauiApp1.Services;
using MauiApp1.View;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MauiApp1.ViewModel
{
    public class BookListViewModel : BaseViewModel
    {
        private readonly BookService _bookService;
        public ObservableCollection<Book> Books { get; }

        public ICommand LoadBooksCommand { get; }
        public ICommand AddBookCommand { get; }
        public ICommand DeleteBookCommand { get; }
        public ICommand EditBookCommand { get; }
        public ICommand GetLocationCommand { get; }
        public ICommand CreditosCommand { get; }

        public BookListViewModel(BookService bookService)
        {
            _bookService = bookService;
            Books = new ObservableCollection<Book>();

            LoadBooksCommand = new Command(async () => await LoadBooks());
            AddBookCommand = new Command(async () => await AddBook());
            DeleteBookCommand = new Command<Book>(async (book) => await DeleteBook(book));
            EditBookCommand = new Command<Book>(async (book) => await EditBook(book));
            GetLocationCommand = new Command(async () => await GetLocation());
            CreditosCommand = new Command(async () => await Creditos());
        }
        private async Task LoadBooks()
        {
            Books.Clear();
            var books = await _bookService.GetBooksAsync();
            foreach (var book in books)
            {
                Books.Add(book);
            }
        }
        private async Task AddBook()
        {
            await Application.Current.MainPage.Navigation.PushAsync(new AddEditBookPage(new Book()));
        }
        private async Task EditBook(Book book)
        {
            await Application.Current.MainPage.Navigation.PushAsync(new AddEditBookPage(book));
        }
        private async Task DeleteBook(Book book)
        {
            await _bookService.DeleteBookAsync(book);
            await LoadBooks();
        }
        private async Task GetLocation()
        {
            try
            {
                var location = await Geolocation.GetLastKnownLocationAsync();

                if (location != null)
                {
                    await Application.Current.MainPage.DisplayAlert("Localização Atual", $"Latitude: {location.Latitude}, Longitude: {location.Longitude}", "OK");
                }
                else
                {
                    await Application.Current.MainPage.DisplayAlert("Erro", "Não foi possível obter a localização.", "OK");
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Erro", $"Erro ao obter localização: {ex.Message}", "OK");
            }
        }
        private async Task Creditos()
        {
            await Application.Current.MainPage.DisplayAlert("Créditos", "Alunos: Vinnicius Oliveira Rodrigues e John Demétrio", "OK");
        }
    }
}
