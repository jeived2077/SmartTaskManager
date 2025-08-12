using SmartTaskManager.NavigationUser.GraphicsPefomance;
using SmartTaskManager.NavigationUser.Scripts;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartTaskManager.MVVM.ViewModel
{
    public class NavigationTaskMVM : INotifyPropertyChanged
    {
        private object _currentView;
        private RelayCommand _settingsWrite; 

        
        public RelayCommand Navigation
        {
            get
            {
                return _settingsWrite ?? (_settingsWrite = new RelayCommand(param => SelectPages(param?.ToString())));
            }
            private set => _settingsWrite = value;
        }

        public object NavigationView
        {
            get { return _currentView; }
            set
            {
                _currentView = value;
                OnPropertyChanged(nameof(NavigationView));
            }
        }
        

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        public void SelectPages(string Select)
        {
            try
            {
                switch (Select)
            {

                case"perfomance":
                        NavigationView = new PerfomersGraphics();
                    break;
                case "settings":
                        NavigationView = new Settings();
                    break;
                case "scripts":
                        NavigationView = new Scripts();
                        
                        break;
                case "reports":
                    break;

            }
                Debug.WriteLine($"Клик на {Select}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка метода на клик: {ex.Message}");
                
    }
}

    }
}
