using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Scheduler.ViewModels;

namespace Scheduler.Views
{
    public partial class EventDisplayView : UserControl
    {
        public EventDisplayView()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
} 