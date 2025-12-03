using MauiApp1.ViewModel;

namespace MauiApp1.View;

public partial class AddTaskPage : ContentPage
{
	public AddTaskPage()
	{
		InitializeComponent();
        BindingContext = new AddTaskPageViewModel();
    }
}