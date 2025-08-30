using ModernDesign.Core;

namespace ModernDesign.MVVM.ViewModel
{
    internal class MainViewModel : ObservableObject
    {
        public HomeViewModel HomeVM { get; }
        public DiscoveryViewModel DiscoveryVM { get; }
        public FeaturedViewModel FeaturedVM { get; }

        private object? currentView;
        public object? CurrentView
        {
            get => currentView;
            set
            {
                if (currentView != value)
                {
                    currentView = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsHomeSelected));
                    OnPropertyChanged(nameof(IsDiscoverySelected));
                    OnPropertyChanged(nameof(IsFeaturedSelected));
                }
            }
        }

        public bool IsHomeSelected
        {
            get => CurrentView == HomeVM;
            set { if (value) CurrentView = HomeVM; }
        }

        public bool IsDiscoverySelected
        {
            get => CurrentView == DiscoveryVM;
            set { if (value) CurrentView = DiscoveryVM; }
        }

        public bool IsFeaturedSelected
        {
            get => CurrentView == FeaturedVM;
            set { if (value) CurrentView = FeaturedVM; }
        }

        public MainViewModel()
        {
            HomeVM = new HomeViewModel();
            DiscoveryVM = new DiscoveryViewModel();
            FeaturedVM = new FeaturedViewModel();

            CurrentView = HomeVM;
        }
    }
}
