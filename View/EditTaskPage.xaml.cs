using MauiApp1.Model;
using MauiApp1.ViewModel;
namespace MauiApp1.View
{
    public partial class EditTaskPage : ContentPage
    {
        public EditTaskPage(TaskItem taskItem)
        {
            InitializeComponent();
            BindingContext = new EditTaskViewModel(taskItem);
        }
    }
}
