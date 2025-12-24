using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BookManagerApp
{
    public partial class Form1 : Form
    {
        private BookManager bookManager;
        private List<Book> currentBooks;
        
        public Form1()
        {
            InitializeComponent();
            InitializeApplication();

        }
        private void InitializeApplication()
        {
            bookManager = new BookManager();
            currentBooks = new List<Book>();

            // Настраиваем внешний вид
            
            SetupBooksPanel();
            AttachEventHandlers();

            // Загружаем книги при старте
            LoadAllBooks();
        }
        private void AttachEventHandlers()
        {
            // Обработчики кликов по кнопкам
            btnAdd.Click += btnAdd_Click;
            BtnSearch.Click += BtnSearch_Click;
            btnDelete.Click += btnDelete_Click;
            btnShowAll.Click += btnShowAll_Click;
            btnRefresh.Click += btnRefresh_Click;

            // Обработчики изменения текста
            txtSearchTitle.TextChanged += txtSearchTitle_TextChanged;
            txtSearchAuthor.TextChanged += txtSearchAuthor_TextChanged;

            

            // Событие загрузки формы
            this.Load += Form1_Load;
        }
        private void SetupBooksPanel()
        {
            booksPanel.AutoScroll = true;
            booksPanel.BorderStyle = BorderStyle.FixedSingle;
            booksPanel.BackColor = Color.White;
        }
        private void LoadAllBooks()
        {
            try
            {
                currentBooks = bookManager.GetAllBooks();
                DisplayBooksInPanel(currentBooks);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,$"Ошибка при загрузке книг: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void DisplayBooksInPanel(List<Book> books)
        {
            // Очищаем панель
            booksPanel.Controls.Clear();
            currentBooks = books;

            // Если книг нет, показываем сообщение
            if (books.Count == 0)
            {
                Label emptyLabel = CreateEmptyLabel();
                booksPanel.Controls.Add(emptyLabel);
                return;
            }

            // Создаем элементы для каждой книги
            int yPosition = 10;
            foreach (Book book in books)
            {
                Panel bookPanel = CreateBookPanel(book, yPosition);
                booksPanel.Controls.Add(bookPanel);
                yPosition += 70; // Высота элемента + отступ
            }
        }
        // 1. Кнопка "Добавить книгу" (btnAdd)
        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddNewBook();
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
        }

        private void AddNewBook()
        {
            try
            {
                // Проверяем введенные данные
                if (!ValidateBookInput())
                    return;

                // Создаем новую книгу
                Book newBook = new Book
                {
                    Title = txtTitle.Text.Trim(),
                    Author = txtAuthor.Text.Trim(),
                    Year = int.Parse(txtYear.Text)
                };

                // Добавляем книгу в базу данных
                bookManager.AddBook(newBook);

                // Сообщение об успехе
                MessageBox.Show(this, $"Книга '{newBook.Title}' успешно добавлена!",
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Очищаем поля и обновляем список
                ClearInputFields();
                LoadAllBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Ошибка при добавлении книги: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private bool ValidateBookInput()
        {
            // Проверка названия
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show(this, "Введите название книги!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return false;
            }

            // Проверка автора
            if (string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show(this, "Введите автора книги!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAuthor.Focus();
                return false;
            }

            // Проверка года
            if (!int.TryParse(txtYear.Text, out int year) || year < 1000 || year > DateTime.Now.Year)
            {
                MessageBox.Show(this, $"Введите корректный год (1000-{DateTime.Now.Year})!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtYear.Focus();
                txtYear.SelectAll();
                return false;
            }

            return true;
        }

        private void ClearInputFields()
        {
            txtTitle.Clear();
            txtAuthor.Clear();
            txtYear.Clear();
            txtTitle.Focus();
        }

        // 2. Кнопка "Поиск" (BtnSearch)
        private void BtnSearch_Click(object sender, EventArgs e)
        {
            SearchBooks();
            this.BtnSearch.Click += new System.EventHandler(this.BtnSearch_Click);

        }

        private void SearchBooks()
        {
            try
            {
                string searchTitle = txtSearchTitle.Text.Trim();
                string searchAuthor = txtSearchAuthor.Text.Trim();

                // Проверяем, что хотя бы одно поле заполнено
                if (string.IsNullOrEmpty(searchTitle) && string.IsNullOrEmpty(searchAuthor))
                {
                    MessageBox.Show(this, "Введите название или автора для поиска!",
                        "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtSearchTitle.Focus();
                    return;
                }

                List<Book> searchResults;

                // Определяем тип поиска
                if (!string.IsNullOrEmpty(searchTitle) && !string.IsNullOrEmpty(searchAuthor))
                {
                    // Поиск по названию И автору
                    searchResults = SearchByTitleAndAuthor(searchTitle, searchAuthor);
                }
                else if (!string.IsNullOrEmpty(searchTitle))
                {
                    // Поиск только по названию
                    searchResults = bookManager.FindBookByName(searchTitle);
                }
                else
                {
                    // Поиск только по автору
                    searchResults = bookManager.FindBookByAuthor(searchAuthor);
                }

                // Отображаем результаты
                DisplayBooksInPanel(searchResults);

                // Показываем количество найденных книг
                MessageBox.Show(this, $"Найдено книг: {searchResults.Count}",
                    "Результаты поиска", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Ошибка при поиске: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<Book> SearchByTitleAndAuthor(string title, string author)
        {
            // Сначала ищем по названию, затем фильтруем по автору
            var booksByTitle = bookManager.FindBookByName(title);
            var result = new List<Book>();

            foreach (var book in booksByTitle)
            {
                if (book.Author.IndexOf(author, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    result.Add(book);
                }
            }

            return result;
        }

        // 3. Кнопка "Удалить книгу" (btnDelete)
        private void btnDelete_Click(object sender, EventArgs e)
        {
            DeleteBook();
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
        }

        private void DeleteBook()
        {
            try
            {
                // Проверяем, что поле ID заполнено
                if (string.IsNullOrWhiteSpace(txtBookId.Text))
                {
                    MessageBox.Show(this, "Введите ID книги для удаления!",
                        "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtBookId.Focus();
                    return;
                }

                // Пробуем преобразовать строку в Guid
                if (!Guid.TryParse(txtBookId.Text.Trim(), out Guid bookId))
                {
                    MessageBox.Show(this, "Неверный формат ID книги!",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtBookId.Focus();
                    txtBookId.SelectAll();
                    return;
                }

                // Запрашиваем подтверждение
                DialogResult result = MessageBox.Show(
                    "Вы уверены, что хотите удалить эту книгу?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                // Удаляем книгу
                bool isDeleted = bookManager.RemoveBook(bookId);

                if (isDeleted)
                {
                    MessageBox.Show(this, "Книга успешно удалена!",
                        "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Очищаем поле ID и обновляем список
                    txtBookId.Clear();
                    LoadAllBooks();
                }
                else
                {
                    MessageBox.Show(this, "Книга с указанным ID не найдена!",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Ошибка при удалении книги: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 4. Кнопка "Показать все книги" (btnShowAll)
        private void btnShowAll_Click(object sender, EventArgs e)
        {
            LoadAllBooks();
            this.btnShowAll.Click += new System.EventHandler(this.btnShowAll_Click);
            MessageBox.Show(this, "Показаны все книги из коллекции",
                "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // 5. Кнопка "Обновить список" (btnRefresh)
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAllBooks();
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            MessageBox.Show(this, "Список книг обновлен",
                "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private Label CreateEmptyLabel()
        {
            return new Label
            {
                Text = "Книги не найдены",
                Font = new Font("Arial", 12, FontStyle.Italic),
                ForeColor = Color.Gray,
                Location = new Point(booksPanel.Width / 2 - 70, booksPanel.Height / 2 - 10),
                AutoSize = true
            };
        }

        private Panel CreateBookPanel(Book book, int topPosition)
        {
            Panel panel = new Panel
            {
                Size = new Size(booksPanel.Width - 30, 60),
                Location = new Point(10, topPosition),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Tag = book.Id // Сохраняем ID для идентификации
            };

            // Название книги
            Label lblTitle = new Label
            {
                Text = book.Title,
                Font = new Font("Arial", 11, FontStyle.Bold),
                Location = new Point(10, 10),
                Size = new Size(400, 20)
            };

            // Автор книги
            Label lblAuthor = new Label
            {
                Text = $"Автор: {book.Author}",
                Font = new Font("Arial", 9),
                Location = new Point(10, 35),
                Size = new Size(300, 15)
            };

            // Год издания
            Label lblYear = new Label
            {
                Text = $"Год: {book.Year}",
                Font = new Font("Arial", 9),
                Location = new Point(320, 35),
                Size = new Size(80, 15)
            };

            // ID книги (сокращенный)
            Label lblId = new Label
            {
                Text = $"ID: {book.Id.ToString().Substring(0, 8)}...",
                Font = new Font("Arial", 8),
                ForeColor = Color.Gray,
                Location = new Point(420, 10),
                AutoSize = true
            };

            // Кнопка "Выбрать"
            Button btnSelect = new Button
            {
                Text = "Выбрать",
                Size = new Size(80, 25),
                Location = new Point(panel.Width - 180, 10),
                Tag = book.Id,
                BackColor = Color.LightGray
            };
            btnSelect.Click += (s, e) => SelectBook(book);

            // Кнопка "Копировать ID"
            Button btnCopyId = new Button
            {
                Text = "Копировать ID",
                Size = new Size(100, 25),
                Location = new Point(panel.Width - 180, 35),
                Tag = book.Id.ToString()
            };
            btnCopyId.Click += (s, e) =>
            {
                Clipboard.SetText(book.Id.ToString());
                MessageBox.Show(this, "ID книги скопирован в буфер обмена",
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            // Добавляем элементы на панель
            panel.Controls.Add(lblTitle);
            panel.Controls.Add(lblAuthor);
            panel.Controls.Add(lblYear);
            panel.Controls.Add(lblId);
            panel.Controls.Add(btnSelect);
            panel.Controls.Add(btnCopyId);

            // Обработчик клика по всей панели
            panel.Click += (s, e) => SelectBook(book);

            return panel;
        }

        private void SelectBook(Book book)
        {
            // Заполняем поля формы данными выбранной книги
            txtTitle.Text = book.Title;
            txtAuthor.Text = book.Author;
            txtYear.Text = book.Year.ToString();
            txtBookId.Text = book.Id.ToString();

            // Подсвечиваем выбранную книгу
            HighlightSelectedBook(book.Id);
        }

        private void HighlightSelectedBook(Guid selectedId)
        {
            foreach (Control control in booksPanel.Controls)
            {
                if (control is Panel panel)
                {
                    // Способ 1: Без проверки типа - просто сбрасываем все
                    panel.BackColor = Color.White;
                }
            }

            // Затем находим и подсвечиваем выбранную
            foreach (Control control in booksPanel.Controls)
            {
                if (control is Panel panel && panel.Tag != null)
                {
                    try
                    {
                        if (panel.Tag is Guid bookId && bookId == selectedId)
                        {
                            panel.BackColor = Color.LightYellow; // Прямо указываем цвет
                        }
                    }
                    catch { }
                }
            }
        }
        private void txtSearchTitle_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSearchTitle.Text) && string.IsNullOrEmpty(txtSearchAuthor.Text))
            {
                LoadAllBooks();
                this.txtSearchTitle.TextChanged += new System.EventHandler(this.txtSearchTitle_TextChanged);
            }
        }

        private void txtSearchAuthor_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSearchTitle.Text) && string.IsNullOrEmpty(txtSearchAuthor.Text))
            {
                LoadAllBooks();
                this.txtSearchAuthor.TextChanged += new System.EventHandler(this.txtSearchAuthor_TextChanged);
            }
        }

        
        private void ClearSearchFields()
        {
            txtSearchTitle.Clear();
            txtSearchAuthor.Clear();
            txtSearchTitle.Focus();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "Управление коллекцией книг";
            txtTitle.Focus();
            this.Load += new System.EventHandler(this.Form1_Load);
        }

        private void booksPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
