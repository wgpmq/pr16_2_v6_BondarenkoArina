using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace pr16_v6_Arina
{
    public partial class MainWindow : Window
    {
        private readonly List<Student> _students = new List<Student>();

        public MainWindow()
        {
            InitializeComponent();

            GroupComboBox.ItemsSource = new List<string>
            {
                "ПР-11",
                "ПР-12",
                "ПР-13",
                "ИС-21",
                "ИС-22",
                "ИС-23"
            };

            SpecialtyComboBox.ItemsSource = new List<string>
            {
                "Программирование",
                "Информационные системы",
                "Сетевое администрирование",
                "Дизайн",
                "Экономика"
            };

            GroupComboBox.SelectedIndex = 0;
            SpecialtyComboBox.SelectedIndex = 0;
            GradeComboBox.SelectedIndex = 0;

            SeedStudents();
            RefreshGrid(_students);
            ShowStatus("Программа запущена. Список студентов загружен.");
        }

        private void SeedStudents()
        {
            _students.Add(new Student { FullName = "Иванова Анна", Group = "ПР-11", Specialty = "Программирование", Subject = "Математика", Grade = 5 });
            _students.Add(new Student { FullName = "Петрова Мария", Group = "ИС-21", Specialty = "Информационные системы", Subject = "Информатика", Grade = 4 });
            _students.Add(new Student { FullName = "Сидоров Кирилл", Group = "ПР-12", Specialty = "Программирование", Subject = "Программирование", Grade = 5 });
            _students.Add(new Student { FullName = "Кузнецова Дарья", Group = "ИС-22", Specialty = "Дизайн", Subject = "Графика", Grade = 4 });
        }

        private void RefreshGrid(IEnumerable<Student> source)
        {
            List<Student> list = source.ToList();
            StudentsGrid.ItemsSource = null;
            StudentsGrid.ItemsSource = list;
            ShowStatus(string.Format("Показано записей: {0}", list.Count));
        }

        private void ShowStatus(string message)
        {
            StatusTextBlock.Text = message;
        }

        private int GetSelectedGrade()
        {
            ComboBoxItem item = GradeComboBox.SelectedItem as ComboBoxItem;
            if (item == null)
            {
                return 2;
            }

            int grade;
            if (int.TryParse(item.Content.ToString(), out grade))
            {
                return grade;
            }

            return 2;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            string name = NameTextBox.Text.Trim();
            string group = GroupComboBox.SelectedItem as string;
            string specialty = SpecialtyComboBox.SelectedItem as string;
            string subject = SubjectTextBox.Text.Trim();
            int grade = GetSelectedGrade();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите фамилию и имя студента.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                ShowStatus("Ошибка: не заполнено поле фамилии и имени.");
                return;
            }

            if (string.IsNullOrWhiteSpace(subject))
            {
                MessageBox.Show("Введите предмет.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                ShowStatus("Ошибка: не заполнен предмет.");
                return;
            }

            if (group == null)
            {
                MessageBox.Show("Выберите группу студента.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                ShowStatus("Ошибка: не выбрана группа.");
                return;
            }

            if (specialty == null)
            {
                MessageBox.Show("Выберите специальность.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                ShowStatus("Ошибка: не выбрана специальность.");
                return;
            }

            if (_students.Any(s => s.FullName.Equals(name, StringComparison.OrdinalIgnoreCase) &&
                                   s.Group == group &&
                                   s.Specialty == specialty &&
                                   s.Subject.Equals(subject, StringComparison.OrdinalIgnoreCase) &&
                                   s.Grade == grade))
            {
                MessageBox.Show("Такая запись уже есть в списке.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Information);
                ShowStatus("Дублирование записи не выполнено.");
                return;
            }

            _students.Add(new Student
            {
                FullName = name,
                Group = group,
                Specialty = specialty,
                Subject = subject,
                Grade = grade
            });

            NameTextBox.Clear();
            SubjectTextBox.Clear();
            NameTextBox.Focus();
            RefreshGrid(_students);
            MessageBox.Show("Запись добавлена.", "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);
            ShowStatus(string.Format("Добавлена запись: {0} ({1}, {2}, {3}, {4}).", name, group, specialty, subject, grade));
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            Student selected = StudentsGrid.SelectedItem as Student;
            if (selected == null)
            {
                MessageBox.Show("Выберите запись в таблице.", "Удаление", MessageBoxButton.OK, MessageBoxImage.Warning);
                ShowStatus("Удаление не выполнено: строка не выбрана.");
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                string.Format("Удалить запись {0}?", selected.FullName),
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _students.Remove(selected);
                RefreshGrid(_students);
                MessageBox.Show("Запись удалена.", "Удаление", MessageBoxButton.OK, MessageBoxImage.Information);
                ShowStatus(string.Format("Удалена запись: {0}.", selected.FullName));
            }
            else
            {
                ShowStatus("Удаление отменено пользователем.");
            }
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            string query = SearchTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(query))
            {
                RefreshGrid(_students);
                MessageBox.Show("Введите текст для поиска.", "Поиск", MessageBoxButton.OK, MessageBoxImage.Warning);
                ShowStatus("Поиск не выполнен: строка поиска пустая.");
                return;
            }

            List<Student> filtered = _students
                .Where(s => s.FullName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                            s.Group.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                            s.Specialty.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                            s.Subject.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                            s.Grade.ToString().IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            RefreshGrid(filtered);
            MessageBox.Show(string.Format("Найдено: {0}", filtered.Count), "Поиск", MessageBoxButton.OK, MessageBoxImage.Information);
            ShowStatus(string.Format("Поиск по запросу «{0}». Найдено записей: {1}.", query, filtered.Count));
        }

        private void ShowAllButton_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Clear();
            RefreshGrid(_students);
            ShowStatus("Показан полный список записей.");
        }

        private void SortButton_Click(object sender, RoutedEventArgs e)
        {
            ComboBoxItem selectedItem = SortComboBox.SelectedItem as ComboBoxItem;
            string selectedSort = selectedItem != null ? selectedItem.Content.ToString() : "По фамилии";

            IEnumerable<Student> sorted;
            if (selectedSort == "По группе")
            {
                sorted = _students.OrderBy(s => s.Group).ThenBy(s => s.FullName).ThenBy(s => s.Specialty).ThenBy(s => s.Subject);
            }
            else if (selectedSort == "По специальности")
            {
                sorted = _students.OrderBy(s => s.Specialty).ThenBy(s => s.Group).ThenBy(s => s.FullName);
            }
            else
            {
                sorted = _students.OrderBy(s => s.FullName).ThenBy(s => s.Group).ThenBy(s => s.Specialty).ThenBy(s => s.Subject);
            }

            RefreshGrid(sorted.ToList());
            MessageBox.Show("Список отсортирован.", "Сортировка", MessageBoxButton.OK, MessageBoxImage.Information);
            ShowStatus(string.Format("Сортировка выполнена: {0}.", selectedSort));
        }

        private void HelpButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "WPF — это технология для создания оконных приложений на C#." + Environment.NewLine + Environment.NewLine +
                "В этой программе используются: Window, Grid, TextBox, ComboBox, Button, DataGrid, ToolTip и MessageBox." + Environment.NewLine + Environment.NewLine +
                "Как работать: введи ФИО, выбери группу, специальность, предмет и оценку, затем нажми 'Добавить'. Для удаления выдели строку и нажми 'Удалить выбранного'.",
                "Справка по программе",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            ShowStatus("Открыта справка по программе.");
        }
    }
}
