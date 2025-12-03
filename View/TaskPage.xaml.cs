using MauiApp1.Model;
using MauiApp1.ViewModel;
namespace MauiApp1.View
{
    public partial class TaskPage : ContentPage
    {
        public TaskPage()
        {
            InitializeComponent();
            BindingContext = new TaskPageViewModel();
        }

        private void OnTaskItemTapped(object sender, ItemTappedEventArgs e)
        {
            var viewModel = BindingContext as TaskPageViewModel;
            if (viewModel != null)
            {
                System.Diagnostics.Debug.WriteLine("OnTaskItemTapped: Executando TaskTappedCommand");
                viewModel.TaskTappedCommand.Execute(e.Item);
            }
        }
    }
}