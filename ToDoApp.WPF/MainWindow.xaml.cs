using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ToDoApp.Data;

namespace ToDoApp.WPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadTasks();
        }
        private void LoadTasks()
        {
            List<ToDoTask> tasks = ToDoListDbContext.Instance.GetAllTasks();
            TasksListView.ItemsSource = tasks;
        }

        private void ClearInputs()
        {
            TitleTextBox.Text = "";
            DescriptionTextBox.Text = "";
            TasksListView.SelectedItem = null;
        }

        private ToDoTask SelectedTask => TasksListView.SelectedItem as ToDoTask;

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
            {
                MessageBox.Show("Title cannot be empty !");
                return;
            }

            ToDoListDbContext.Instance.AddTask(
                TitleTextBox.Text,
                DescriptionTextBox.Text
            );

            LoadTasks();
            ClearInputs();
        }

        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedTask == null) return;

            SelectedTask.Title = TitleTextBox.Text;
            SelectedTask.Description = DescriptionTextBox.Text;

            ToDoListDbContext.Instance.UpdateTask(SelectedTask);

            LoadTasks();
            ClearInputs();
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedTask == null) return;

            ToDoListDbContext.Instance.DeleteTask(SelectedTask.ID);

            LoadTasks();
            ClearInputs();
        }

        private void ToggleDoneButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedTask == null) return;

            SelectedTask.IsDone = !SelectedTask.IsDone;
            ToDoListDbContext.Instance.UpdateTask(SelectedTask);

            LoadTasks();
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadTasks();
            ClearInputs();
        }

        private void DoneCheckBox_Changed(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox cb && cb.DataContext is ToDoTask task)
            {
                ToDoListDbContext.Instance.UpdateTask(task);
            }
        }
        private void TasksListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SelectedTask == null) return;

            TitleTextBox.Text = SelectedTask.Title;
            DescriptionTextBox.Text = SelectedTask.Description;
        }
    }
}