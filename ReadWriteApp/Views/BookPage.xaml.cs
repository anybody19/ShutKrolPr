using System.Windows.Controls;
using ReadWriteApp.Models;

namespace ReadWriteApp.Views
{
    public partial class BookPage : Page
    {
        private Book currentBook;

        public BookPage(Book book)
        {
            InitializeComponent();

            currentBook = book;
        }
    }
}