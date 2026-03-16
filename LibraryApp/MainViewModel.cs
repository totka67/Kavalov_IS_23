using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using LibraryApp.Models;

namespace LibraryApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<Book> _books;
        private Book _selectedBook;
        private string _newTitle;
        private string _newAuthor;
        private int _newYear;
        private string _newGenre;
        private string _searchText;

        public MainViewModel()
        {
            Books = new ObservableCollection<Book>();
            LoadSampleData();
            AddBookCommand = new RelayCommand(AddBook, CanAddBook);
            RemoveBookCommand = new RelayCommand(RemoveBook, CanRemoveBook);
            EditBookCommand = new RelayCommand(EditBook, CanEditBook);
            ClearFieldsCommand = new RelayCommand(ClearFields);
        }

        public ObservableCollection<Book> Books
        {
            get => _books;
            set
            {
                _books = value;
                OnPropertyChanged(nameof(Books));
            }
        }

        public Book SelectedBook
        {
            get => _selectedBook;
            set
            {
                _selectedBook = value;
                OnPropertyChanged(nameof(SelectedBook));

                // Заполняем поля при выборе книги
                if (_selectedBook != null)
                {
                    NewTitle = _selectedBook.Title;
                    NewAuthor = _selectedBook.Author;
                    NewYear = _selectedBook.Year;
                    NewGenre = _selectedBook.Genre;
                }
            }
        }

        public string NewTitle
        {
            get => _newTitle;
            set
            {
                _newTitle = value;
                OnPropertyChanged(nameof(NewTitle));
            }
        }



        public string NewAuthor
        {
            get => _newAuthor;
            set
            {
                _newAuthor = value;
                OnPropertyChanged(nameof(NewAuthor));
            }
        }

        public int NewYear
        {
            get => _newYear;
            set
            {
                _newYear = value;
                OnPropertyChanged(nameof(NewYear));
            }
        }

        public string NewGenre
        {
            get => _newGenre;
            set
            {
                _newGenre = value;
                OnPropertyChanged(nameof(NewGenre));
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged(nameof(SearchText));
                OnPropertyChanged(nameof(FilteredBooks));
            }
        }

        // Фильтрованная коллекция для поиска
        public ObservableCollection<Book> FilteredBooks
        {
            get
            {
                if (string.IsNullOrWhiteSpace(SearchText))
                    return Books;

                var filtered = Books.Where(b =>
                    b.Title.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    b.Author.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    b.Genre.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();

                return new ObservableCollection<Book>(filtered);
            }
        }


        // Команды
        public ICommand AddBookCommand { get; }
        public ICommand RemoveBookCommand { get; }
        public ICommand EditBookCommand { get; }
        public ICommand ClearFieldsCommand { get; }

        private void AddBook(object parameter)
        {
            var newBook = new Book
            {
                Title = NewTitle,
                Author = NewAuthor,
                Year = NewYear,
                Genre = NewGenre
            };
            Books.Add(newBook);
            ClearFields(null);
            MessageBox.Show("Книга добавлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private bool CanAddBook(object parameter)
        {
            return !string.IsNullOrWhiteSpace(NewTitle) &&
                   !string.IsNullOrWhiteSpace(NewAuthor) &&
                   NewYear > 0;
        }

        private void RemoveBook(object parameter)
        {
            if (SelectedBook != null)
            {
                var result = MessageBox.Show(
                    $"Удалить книгу '{SelectedBook.Title}'?",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    Books.Remove(SelectedBook);
                    ClearFields(null);
                }
            }
        }

        private bool CanRemoveBook(object parameter)
        {
            return SelectedBook != null;
        }

        private void EditBook(object parameter)
        {
            if (SelectedBook != null)
            {
                SelectedBook.Title = NewTitle;
                SelectedBook.Author = NewAuthor;
                SelectedBook.Year = NewYear;
                SelectedBook.Genre = NewGenre;
                MessageBox.Show("Книга обновлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private bool CanEditBook(object parameter)
        {
            return SelectedBook != null &&
                   !string.IsNullOrWhiteSpace(NewTitle) &&
                   !string.IsNullOrWhiteSpace(NewAuthor) &&
                   NewYear > 0;
        }

        private void ClearFields(object parameter)
        {
            NewTitle = string.Empty;
            NewAuthor = string.Empty;
            NewYear = 0;
            NewGenre = string.Empty;
            SelectedBook = null;
        }

        private void LoadSampleData()
        {
            Books.Add(new Book
            {
                Title = "Майн Кампф",
                Author = "Мой кумир",
                Year = 1869,
                Genre = "Роман",
                ISBN = "978‑1‑4028‑9456"
            });

            Books.Add(new Book
            {
                Title = "120 дней Содома",
                Author = "Маркиз де Сад",
                Year = 1866,
                Genre = "Роман",
                ISBN = "978‑5‑04‑12345‑3"
            });

            Books.Add(new Book
            {
                Title = "10 негритят",
                Author = "Агата Кристи",
                Year = 1967,
                Genre = "Роман",
                ISBN = "978‑5‑04‑123456‑7"
            });

            Books.Add(new Book
            {
                Title = "Мы живем прям как в 1984 Жоржа Оруэлла",
                Author = "Жордж Оруэлл",
                Year = 1949,
                Genre = "Антиутопия",
                ISBN = "0‑395‑12345‑6"
            });

            Books.Add(new Book
            {
                Title = "Негр, Негр, Трубочист",
                Author = "Маркиз де Генерат",
                Year = 1946,
                Genre = "Фэнтези",
                ISBN = "1‑234‑56789‑X"
            });
        }

        public void SortByTitle()
        {
            var sorted = Books.OrderBy(b => b.Title).ToList();
            Books.Clear();
            foreach (var book in sorted)
            {
                Books.Add(book);
            }
        }
        public void SortByYear()
        {
            var sorted = Books.OrderByDescending(b => b.Year).ToList();
            Books.Clear();
            foreach (var book in sorted)
            {
                Books.Add(book);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

    }
}
