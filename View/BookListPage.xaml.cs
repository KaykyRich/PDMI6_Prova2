using MauiApp1.Model;
using MauiApp1.Services;
using MauiApp1.ViewModel;

namespace MauiApp1.View;

public partial class BookListPage : ContentPage
{
    private BookListViewModel _viewModel;

    public BookListPage()
    {
        InitializeComponent();
        var bookService = MauiProgram.Current.Services.GetService<BookService>();
        BindingContext = _viewModel = new BookListViewModel(new BookService(App.DatabasePath));
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.LoadBooksCommand.Execute(null);
    }

    private async void OnBookTapped(object sender, ItemTappedEventArgs e)
    {
        if (e.Item != null)
        {
            var book = e.Item as Book;
            await Navigation.PushAsync(new AddEditBookPage(book));
        }
    }
}
