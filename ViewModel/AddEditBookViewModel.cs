using MauiApp1.Model;
using MauiApp1.Services;
using System.Windows.Input;

namespace MauiApp1.ViewModel
{
    public class AddEditBookViewModel : BaseViewModel
    {
        private readonly BookService _bookService;
        public Book Book { get; set; }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public AddEditBookViewModel(BookService bookService, Book book)
        {
            _bookService = bookService;
            Book = book;

            SaveCommand = new Command(async () => await SaveBook());
            CancelCommand = new Command(async () => await Cancel());
        }

        private async Task SaveBook()
        {
            await _bookService.SaveBookAsync(Book);
            await Application.Current.MainPage.Navigation.PopAsync();
        }

        private async Task Cancel()
        {
            await Application.Current.MainPage.Navigation.PopAsync();
        }
    }
}
