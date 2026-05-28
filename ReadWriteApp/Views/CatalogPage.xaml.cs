using System.Windows.Controls;
using System.Windows.Media;
using System.Windows;
using System.Windows.Media.Imaging;
using ReadWriteApp.Services;
using ReadWriteApp.Models;
using System.Linq;
using System.Collections.Generic;

namespace ReadWriteApp.Views
{
    public partial class CatalogPage : Page
    {
        private List<Book> allBooks;
        public CatalogPage()
        {
            InitializeComponent();

            LoadBooks();
        }

        private void LoadBooks()
        {
            BooksPanel.Children.Clear();

            allBooks = BookService.GetBooks();

            var books = allBooks;

            DisplayBooks(books);
        }




        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (allBooks == null)
                return;

            string search = SearchBox.Text.ToLower();

            var filteredBooks = allBooks.Where(b =>
                b.Title.ToLower().Contains(search) ||
                b.Author.ToLower().Contains(search))
                .ToList();

            DisplayBooks(filteredBooks);
        }





        private void DisplayBooks(List<Book> books)
        {
            BooksPanel.Children.Clear();

            foreach (var book in books)
            {
                Border card = new Border
                {
                    Width = 220,
                    Height = 420,
                    Margin = new Thickness(10),
                    CornerRadius = new CornerRadius(15),
                    Background = new SolidColorBrush(
                        (Color)ColorConverter.ConvertFromString("#1E1E1E"))
                };

                StackPanel stack = new StackPanel();

                Image image = new Image
                {
                    Height = 250,
                    Stretch = Stretch.Fill
                };

                image.Source = new BitmapImage(
                    new System.Uri(book.Cover));

                TextBlock title = new TextBlock
                {
                    Text = book.Title,
                    Foreground = new SolidColorBrush(
                    (Color)ColorConverter.ConvertFromString("#5C4B51")),
                    FontSize = 18,
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(10, 10, 10, 0),
                    TextWrapping = TextWrapping.Wrap
                };

                TextBlock author = new TextBlock
                {
                    Text = book.Author,
                    Foreground = new SolidColorBrush(
                    (Color)ColorConverter.ConvertFromString("#8C7A80")),
                    Margin = new Thickness(10, 5, 10, 0)
                };

                Button openButton = new Button
                {
                    Content = "Открыть",
                    Height = 40,
                    Margin = new Thickness(10),
                    Background = new SolidColorBrush(
                    (Color)ColorConverter.ConvertFromString("#D9A299")),
                    Foreground = Brushes.White
                };

                openButton.Click += (s, e) =>
                {
                    NavigationService.Navigate(new BookPage(book));
                };

                stack.Children.Add(image);
                stack.Children.Add(title);
                stack.Children.Add(author);
                stack.Children.Add(openButton);

                card.Child = stack;

                BooksPanel.Children.Add(card);
            }
        }

    }
}