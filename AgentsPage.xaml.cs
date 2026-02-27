using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Багманов_Глазки
{
    /// <summary>
    /// Логика взаимодействия для AgentsPage.xaml
    /// </summary>
    public partial class AgentsPage : Page
    {
        int CountRecords;
        int CountPage;
        int CurrentPage = 0;
        int NumberElements = 10;

        List<Agent> CurrentPageList = new List<Agent>();
        List<Agent> TableList;

        public AgentsPage()
        {
            InitializeComponent();

            var currentAgents = БагмановГлазкиEntities.GetContext().Agent.ToList();

            AgentsListView.ItemsSource = currentAgents;

            this.IsVisibleChanged += Page_IsVisibleChanged;
        }

        private IEnumerable<Agent> allAgents;

        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (Visibility == Visibility.Visible)
            {
                // Загружаем всех агентов один раз
                allAgents = БагмановГлазкиEntities.GetContext().Agent.ToList();

                // Загружаем типы агентов для фильтрации
                LoadFilterTypes();

                // Устанавливаем сортировку по умолчанию (по наименованию)
                ComboFil.SelectedIndex = 0;

                // Обновляем список
                UpdateAgents();
            }
        }

        private void LoadFilterTypes()
        {
            var types = БагмановГлазкиEntities.GetContext().AgentType.ToList();
            types.Insert(0, new AgentType { Title = "Все типы" });
            ComboSort.ItemsSource = types;
            ComboSort.SelectedIndex = 0;
        }

        private string CleanPhoneNumber(string phone)
        {
            return phone?.Replace("+", "")
                        .Replace("(", "")
                        .Replace(")", "")
                        .Replace(" ", "")
                        .Replace("-", "")
                        .ToLower() ?? string.Empty;
        }

        private void UpdateAgents()
        {
            if (allAgents == null) return;

            // Начинаем со всех агентов
            var filteredAgents = allAgents.AsEnumerable();

            // 1. ПОИСК по названию или телефону
            string searchText = TBoxSearch.Text.Trim();
            if (!string.IsNullOrEmpty(searchText))
            {
                string searchTextClean = CleanPhoneNumber(searchText);

                filteredAgents = filteredAgents.Where(agent =>
                {
                    // Проверка по названию (Title)
                    bool matchesTitle = agent.Title?.ToLower().Contains(searchTextClean) == true;

                    // Очищаем номер телефона от спецсимволов
                    string phoneClean = CleanPhoneNumber(agent.Phone);

                    // Проверка по номеру телефона
                    bool matchesPhone = phoneClean.Contains(searchTextClean);

                    // Проверка по email
                    bool matchesEmail = !string.IsNullOrEmpty(agent.Email) &&
                                      agent.Email.ToLower().Contains(searchText.ToLower());

                    return matchesTitle || matchesPhone || matchesEmail;
                });
            }

            // 2. ФИЛЬТРАЦИЯ по типу агента
            if (ComboSort.SelectedItem != null && ComboSort.SelectedIndex > 0)
            {
                var selectedType = ComboSort.SelectedItem as AgentType;
                if (selectedType != null)
                {
                    filteredAgents = filteredAgents.Where(a =>
                        a.AgentType != null && a.AgentType.ID == selectedType.ID);
                }
            }

            // 3. СОРТИРОВКА
            if (ComboFil.SelectedItem is ComboBoxItem selectedSort)
            {
                string sortTag = selectedSort.Tag as string;

                switch (sortTag)
                {
                    case "NameAsc":
                        filteredAgents = filteredAgents.OrderBy(a => a.Title);
                        break;
                    case "NameDesc":
                        filteredAgents = filteredAgents.OrderByDescending(a => a.Title);
                        break;
                    case "DiscountAsc":
                        filteredAgents = filteredAgents.OrderBy(a => a.Discount);
                        break;
                    case "DiscountDesc":
                        filteredAgents = filteredAgents.OrderByDescending(a => a.Discount);
                        break;
                    case "PriorityAsc":
                        filteredAgents = filteredAgents.OrderBy(a => a.Priority);
                        break;
                    case "PriorityDesc":
                        filteredAgents = filteredAgents.OrderByDescending(a => a.Priority);
                        break;
                }
            }

            // Применяем результаты
            TableList = filteredAgents.ToList();

            // Перестраиваем текущую страницу
            ChangePage(0, 0);
        }

        private void UpdatePageControls()
        {
            PageListBox.Items.Clear();
            for (int i = 1; i <= CountPage; i++)
            {
                PageListBox.Items.Add(i);
            }
            PageListBox.SelectedIndex = CurrentPage;

            int displayedCount = Math.Min((CurrentPage + 1) * NumberElements, CountRecords);
            //TBCount.Text = displayedCount.ToString();
            //TBALLRecords.Text = " из " + CountRecords.ToString();

            AgentsListView.ItemsSource = CurrentPageList;
            AgentsListView.Items.Refresh();
        }

        private void ChangePage(int direction, int? selectedPage)
        {
            CurrentPageList.Clear();
            CountRecords = TableList.Count;
            CountPage = (int)Math.Ceiling((double)CountRecords / NumberElements); // Упрощённый расчёт количества страниц

            // Определяем новую страницу
            if (selectedPage.HasValue && selectedPage >= 0 && selectedPage < CountPage)
            {
                CurrentPage = selectedPage.Value;
            }
            else
            {
                switch (direction)
                {
                    case 1 when CurrentPage > 0: CurrentPage--; break;
                    case 2 when CurrentPage < CountPage - 1: CurrentPage++; break;
                }
            }

            // Заполняем текущую страницу
            int startIndex = CurrentPage * NumberElements;
            int endIndex = Math.Min(startIndex + NumberElements, CountRecords);
            CurrentPageList = TableList.Skip(startIndex).Take(10).ToList();

            UpdatePageControls();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddEditPage());
        }

        private void TBoxSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateAgents();
        }

        private void ComboSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateAgents();
        }

        private void ComboFil_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateAgents();
        }

        private void LeftDirButton_Click(object sender, RoutedEventArgs e)
        {
            ChangePage(1, null);
        }

        private void PageListBox_MouseUp(object sender, MouseButtonEventArgs e)
        {
            ChangePage(0, Convert.ToInt32(PageListBox.SelectedItem.ToString()) - 1);
        }

        private void RightDirButton_Click(object sender, RoutedEventArgs e)
        {
            ChangePage(2, null);
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddEditPage());
        }

        private void AgentsListView_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
           Agent selectedAgent = AgentsListView.SelectedItem as Agent;
            if (selectedAgent != null) {
                ContextMenu menu = new ContextMenu();
                MenuItem item = new MenuItem();
                item.Header = "Редактировать";
                item.Click += (s, args) =>
                {
                    Manager.MainFrame.Navigate(new AddEditPage(selectedAgent));
                };
                menu.Items.Add(item);
                menu.IsOpen = true;
            }
        }
    }
}

