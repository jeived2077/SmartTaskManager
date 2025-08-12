using SmartTaskManager.MVVM.ViewModel;
using System.Windows.Controls;

namespace SmartTaskManager.NavigationUser
{
    /// <summary>
    /// Логика взаимодействия для NavigationTask.xaml
    /// </summary>
    public partial class NavigationTask : UserControl
    {
        private readonly NavigationTaskMVM navigationTask;
        public NavigationTask()
        {
            InitializeComponent();
            navigationTask = new NavigationTaskMVM();
            DataContext = navigationTask;
            navigationTask.SelectPages("perfomance");
        }
        private void Close_Click(object sender, EventArgs e)
        {

        }

        private void Minimize_Click(object sender, EventArgs e)
        {

        }
        private void Maximize_Click(object sender, EventArgs e)
        {

        }
        private void Monitoring_Click(object sender, EventArgs e)
        {
            navigationTask.SelectPages("perfomance");
        }

        

        private void Reports_Click(object sender, EventArgs e)
        {
            navigationTask.SelectPages("reports");
        }
        private void Settings_Click(object sender, EventArgs e)
        {
            navigationTask.SelectPages("settings");
        }
        private void Script_Click(object sender, EventArgs e)
        {
            navigationTask.SelectPages("scripts");
        }
    }
    }
