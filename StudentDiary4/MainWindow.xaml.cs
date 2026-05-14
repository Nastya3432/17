using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace StudentDiary4
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<Subject> subjects;
        private ObservableCollection<Grade> currentGrades;

        public MainWindow()
        {
            InitializeComponent();
            InitializeData();
        }

        private void InitializeData()
        {
            subjects = new ObservableCollection<Subject>
            {
                new Subject { Name = "Математика" },
                new Subject { Name = "Физика" },
                new Subject { Name = "Информатика" },
                new Subject { Name = "Русский язык" }
            };

            subjects[0].Grades.Add(new Grade { Value = 5, Date = DateTime.Now, Comment = "Отлично" });
            subjects[0].Grades.Add(new Grade { Value = 4, Date = DateTime.Now, Comment = "Хорошо" });
            subjects[1].Grades.Add(new Grade { Value = 3, Date = DateTime.Now, Comment = "Удовлетворительно" });
            subjects[2].Grades.Add(new Grade { Value = 5, Date = DateTime.Now, Comment = "Отлично" });

            SubjectsList.ItemsSource = subjects;
        }

        private void MainGrid_Loaded(object sender, RoutedEventArgs e)
        {
            Storyboard sb = (Storyboard)this.Resources["FadeInAnimation"];
            sb.Begin(MainGrid);
        }

        private async void SubjectsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SubjectsList.SelectedItem == null) return;

            Storyboard fadeOut = (Storyboard)this.Resources["FadeOutAnimation"];
            fadeOut.Begin(GradesList);

            await Task.Delay(300);

            Subject selectedSubject = (Subject)SubjectsList.SelectedItem;
            currentGrades = selectedSubject.Grades;
            GradesList.ItemsSource = null;
            GradesList.ItemsSource = currentGrades;

            Storyboard fadeIn = (Storyboard)this.Resources["FadeInAnimation"];
            fadeIn.Begin(GradesList);
        }

        private void GradesList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (GradesList.SelectedItem != null)
            {
                Grade selectedGrade = (Grade)GradesList.SelectedItem;
                ShowPopup(selectedGrade);
                GradesList.SelectedItem = null;
            }
        }

        private void ShowPopup(Grade grade)
        {
            PopupTitle.Text = $"Оценка: {grade.Value}";
            PopupDetails.Text = $"Дата: {grade.Date:dd.MM.yyyy}\nКомментарий: {grade.Comment}";

            PopupBorder.Visibility = Visibility.Visible;
            Storyboard showAnimation = (Storyboard)this.Resources["PopupShowAnimation"];
            showAnimation.Begin(PopupBorder);
        }

        private void ClosePopupButton_Click(object sender, RoutedEventArgs e)
        {
            Storyboard hideAnimation = (Storyboard)this.Resources["PopupHideAnimation"];
            hideAnimation.Begin(PopupBorder);
        }

        private void PopupHideAnimation_Completed(object sender, EventArgs e)
        {
            PopupBorder.Visibility = Visibility.Collapsed;
        }

        private void AddGradeButton_Click(object sender, RoutedEventArgs e)
        {
            if (SubjectsList.SelectedItem == null)
            {
                MessageBox.Show("Выберите предмет", "Внимание",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Random random = new Random();
            int newGradeValue = random.Next(2, 6);

            Grade newGrade = new Grade
            {
                Value = newGradeValue,
                Date = DateTime.Now,
                Comment = newGradeValue >= 4 ? "Хороший результат" : "Требуется улучшение"
            };

            Subject selectedSubject = (Subject)SubjectsList.SelectedItem;
            selectedSubject.Grades.Add(newGrade);

            try
            {
                Task.Delay(50).ContinueWith(_ =>
                {
                    Dispatcher.Invoke(() =>
                    {
                        ListBoxItem item = (ListBoxItem)GradesList.ItemContainerGenerator.ContainerFromItem(newGrade);
                        if (item != null)
                        {
                            Border gradeBorder = FindVisualChild<Border>(item);
                            if (gradeBorder != null)
                            {
                                Storyboard highlightAnimation = (Storyboard)this.Resources["HighlightAnimation"];
                                highlightAnimation.Begin(gradeBorder);
                            }
                        }
                    });
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }

        private async void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            Storyboard fadeOut = (Storyboard)this.Resources["FadeOutAnimation"];
            fadeOut.Begin(MainGrid);

            await Task.Delay(300);

            if (SubjectsList.SelectedItem != null)
            {
                Subject selectedSubject = (Subject)SubjectsList.SelectedItem;
                GradesList.ItemsSource = null;
                GradesList.ItemsSource = selectedSubject.Grades;
            }

            Storyboard fadeIn = (Storyboard)this.Resources["FadeInAnimation"];
            fadeIn.Begin(MainGrid);
        }

        private T FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(parent, i);
                if (child is T typedChild)
                    return typedChild;

                T result = FindVisualChild<T>(child);
                if (result != null)
                    return result;
            }
            return null;
        }
    }

    public class Subject : INotifyPropertyChanged
    {
        private string name;
        private ObservableCollection<Grade> grades;

        public string Name
        {
            get => name;
            set { name = value; OnPropertyChanged(nameof(Name)); }
        }

        public ObservableCollection<Grade> Grades
        {
            get => grades ?? (grades = new ObservableCollection<Grade>());
            set { grades = value; OnPropertyChanged(nameof(Grades)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class Grade : INotifyPropertyChanged
    {
        private int value;
        private DateTime date;
        private string comment;

        public int Value
        {
            get => value;
            set { this.value = value; OnPropertyChanged(nameof(Value)); }
        }

        public DateTime Date
        {
            get => date;
            set { date = value; OnPropertyChanged(nameof(Date)); }
        }

        public string Comment
        {
            get => comment;
            set { comment = value; OnPropertyChanged(nameof(Comment)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}