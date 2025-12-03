using MauiApp1.Model;
using MauiApp1.ViewModel;
using MauiApp1.Services;

namespace MauiApp1.View;

public partial class AddEditBookPage : ContentPage
{
	public AddEditBookPage(Book book)
	{
		InitializeComponent();
		var bookService = MauiProgram.Current.Services.GetService<BookService>();
        BindingContext = new AddEditBookViewModel(new Services.BookService(App.DatabasePath), book);
	}
}