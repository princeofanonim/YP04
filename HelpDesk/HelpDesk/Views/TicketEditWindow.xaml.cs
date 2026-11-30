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
using System.Windows.Shapes;
using HelpDesk.Models;

namespace HelpDesk.Views
{

    public partial class TicketEditWindow : Window
    {
        private Ticket currentTicket;

        public TicketEditWindow(Ticket ticket)
        {
            InitializeComponent();
            currentTicket = ticket;

            TicketIdTextBlock.Text = $"Заявка №: {currentTicket.Id}";
            CategoryComboBox.Text = currentTicket.Category;
            DescriptionTextBox.Text = currentTicket.Description;
            PriorityComboBox.Text = currentTicket.Priority;
            StatusComboBox.Text = currentTicket.Status;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (CategoryComboBox.SelectedItem == null)
            {
                MessageBox.Show(
                    "Выберите категорию заявки.",
                    "Проверка данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(DescriptionTextBox.Text))
            {
                MessageBox.Show(
                    "Введите описание проблемы.",
                    "Проверка данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (PriorityComboBox.SelectedItem == null)
            {
                MessageBox.Show(
                    "Выберите приоритет заявки.",
                    "Проверка данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (StatusComboBox.SelectedItem == null)
            {
                MessageBox.Show(
                    "Выберите статус заявки.",
                    "Проверка данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            currentTicket.Category = CategoryComboBox.Text;
            currentTicket.Description = DescriptionTextBox.Text;
            currentTicket.Priority = PriorityComboBox.Text;
            currentTicket.Status = StatusComboBox.Text;

            MessageBox.Show(
                "Изменения сохранены (временно в памяти).\n" +
                "На следующих занятиях обновление будет выполняться в MS SQL Server.",
                "HelpDesk",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}