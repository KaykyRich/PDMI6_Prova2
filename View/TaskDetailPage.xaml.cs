using MauiApp1.Model;
using MauiApp1.ViewModel;

namespace MauiApp1.View
{
    public partial class TaskDetailPage : ContentPage
    {
        public TaskDetailPage(TaskItem task)
        {
            InitializeComponent();
            BindingContext = new TaskDetailViewModel(task);
        }
    }
}
