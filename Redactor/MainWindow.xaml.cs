using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace TextEditorApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // Кнопка "Открыть" - открыть текстовый файл
        private void OpenButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            openFileDialog.Title = "Выберите текстовый файл";

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    string text = File.ReadAllText(openFileDialog.FileName);
                    MainTextBox.Text = text;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при открытии файла: " + ex.Message,
                                  "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Кнопка "Сохранить" - сохранить текст в файл
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            saveFileDialog.Title = "Сохранить текст";
            saveFileDialog.DefaultExt = "txt";

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    File.WriteAllText(saveFileDialog.FileName, MainTextBox.Text);
                    MessageBox.Show("Файл успешно сохранён!", "Успех",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при сохранении файла: " + ex.Message,
                                  "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Кнопка "Очистить текст" - очистить TextBox
        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            MainTextBox.Clear();
        }

        // Изменение шрифта
        private void FontComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MainTextBox != null && FontComboBox.SelectedItem != null)
            {
                ComboBoxItem selectedItem = (ComboBoxItem)FontComboBox.SelectedItem;
                string fontName = selectedItem.Content.ToString();
                MainTextBox.FontFamily = new System.Windows.Media.FontFamily(fontName);
            }
        }

        // Изменение размера шрифта
        private void SizeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MainTextBox != null && SizeComboBox.SelectedItem != null)
            {
                ComboBoxItem selectedItem = (ComboBoxItem)SizeComboBox.SelectedItem;
                if (double.TryParse(selectedItem.Content.ToString(), out double fontSize))
                {
                    MainTextBox.FontSize = fontSize;
                }
            }
        }
    }
}