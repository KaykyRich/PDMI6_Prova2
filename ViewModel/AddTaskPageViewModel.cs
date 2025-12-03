using CommunityToolkit.Mvvm.Messaging;
using MauiApp1.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MauiApp1.ViewModel
{
    internal class AddTaskPageViewModel: BaseViewModel
    {
        public TaskItem NewTask { get; set; }
        public ObservableCollection<Priority> Priorities { get; set; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public AddTaskPageViewModel()
        {
            NewTask = new TaskItem { CreationDate = DateTime.Now };
            Priorities = new ObservableCollection<Priority>
            {
                Priority.Baixa,
                Priority.Média,
                Priority.Alta
            };

            SaveCommand = new Command(OnSave);
            CancelCommand = new Command(OnCancel);
        }
        private async void OnSave()
        {
            WeakReferenceMessenger.Default.Send(new TaskUpdatedMessage(NewTask));
            await Application.Current.MainPage.Navigation.PopToRootAsync();
        }

        private async void OnCancel()
        {
            await Application.Current.MainPage.Navigation.PopModalAsync();
        }
    }
}
