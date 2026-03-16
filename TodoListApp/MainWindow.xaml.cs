using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace TodoListApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        
        private void AddTask_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(TaskInput.Text))
            {
                TaskList.Items.Add(TaskInput.Text);
                TaskInput.Clear();
            }
            else
            {
                MessageBox.Show("Введите задачу");
            }
        }

        
        private void DeleteTask_Click(object sender, RoutedEventArgs e)
        {
            if (TaskList.SelectedItem != null)
            {
                TaskList.Items.Remove(TaskList.SelectedItem);
            }
        }

        
        private void ClearList_Click(object sender, RoutedEventArgs e)
        {
            TaskList.Items.Clear();
        }

        
        private void SortTasks_Click(object sender, RoutedEventArgs e)
        {
            var sorted = TaskList.Items.Cast<string>().OrderBy(x => x).ToList();
            TaskList.Items.Clear();

            foreach (var item in sorted)
            {
                TaskList.Items.Add(item);
            }
        }
    }
}