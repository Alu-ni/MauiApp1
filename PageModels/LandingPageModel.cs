using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiApp1.Models;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace MauiApp1.PageModels
{
    public partial class LandingPageModel : ObservableObject
    {
        public LandingPageModel()
        {
            // create demo menu from Project repository model shapes for simplicity
            MenuItems = new List<MauiApp1.Models.Project>
            {
                new Project { Name = "Club Sandwich", Description = "Chicken, lettuce, tomato" },
                new Project { Name = "Caesar Salad", Description = "Romaine, parmesan" },
                new Project { Name = "Pasta Alfredo", Description = "Creamy sauce" },
            };

            CurrentOrder = new Order();
            ResetStages();
        }

        [ObservableProperty]
        private List<MauiApp1.Models.Project> _menuItems = new();

        [ObservableProperty]
        private MauiApp1.Models.Project? _selectedMenuItem;

        [ObservableProperty]
        private Order _currentOrder = new();

        [RelayCommand]
        private void GoHome()
        {
            Shell.Current.GoToAsync("//main");
        }

        [RelayCommand]
        private void AddToOrder(Project item)
        {
            if (item is null) return;
            var existing = CurrentOrder.Items.FirstOrDefault(i => i.Title == item.Name);
            if (existing != null) existing.Quantity++;
            else CurrentOrder.Items.Add(new OrderItem { Title = item.Name, Quantity = 1 });
            OnPropertyChanged(nameof(CurrentOrder));
        }

        [RelayCommand]
        private async Task PlaceOrder()
        {
            if (!CurrentOrder.HasItems) return;
            CurrentOrder.Status = "Received";
            SetStageColors(0);
            OnPropertyChanged(nameof(CurrentOrder));

            // simulate real-time progression
            await Task.Delay(2000);
            CurrentOrder.Status = "Processed";
            SetStageColors(1);
            OnPropertyChanged(nameof(CurrentOrder));

            await Task.Delay(2000);
            CurrentOrder.Status = "Delivered";
            SetStageColors(2);
            OnPropertyChanged(nameof(CurrentOrder));
            // Reset stages for next order
            await Task.Delay(1000);
            CurrentOrder = new Order();
            ResetStages();
            OnPropertyChanged(nameof(CurrentOrder));
        }

        private void ResetStages()
        {
            CurrentOrder.Stages = new List<OrderStage>
            {
                new OrderStage { Name = "Received", Color = "LightGray" },
                new OrderStage { Name = "Processed", Color = "LightGray" },
                new OrderStage { Name = "Delivered", Color = "LightGray" },
            };
        }

        private void SetStageColors(int activeIndex)
        {
            for (int i = 0; i < CurrentOrder.Stages.Count; i++)
            {
                CurrentOrder.Stages[i].Color = i <= activeIndex ? "Green" : "LightGray";
            }
        }
    }
}
