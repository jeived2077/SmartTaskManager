using SmartTaskManager.NavigationUser;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Controls;

namespace SmartTaskManager.MVVM.ViewModel
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private object _currentView;

        public object CurrentView
        {
            get { return _currentView; }
            set
            {
                _currentView = value;
                OnPropertyChanged(nameof(CurrentView));
            }
        }

        public MainViewModel()
        {
            CheckAutorizeUserControl();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void CheckAutorizeUserControl()
        {
            try
            {
                if (Settings.Default.Autorized)
                {
                    CurrentView = new NavigationTask();
                }
                else
                {
                    CurrentView = new UserControl(); 
                }
            }
            catch (System.Configuration.ConfigurationErrorsException ex)
            {
                Debug.WriteLine($"Ошибка чтения переменной настройки подробнее Ошибка: {ex.Message}");
                CurrentView = new UserControl(); 
            }
        }
    }
}