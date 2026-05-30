using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace SQL_в_Entity_Framework_Core
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void All_Objects_From_Books(object sender, EventArgs e)
        {
            try
            {
                using (BooksDbContext db = new BooksDbContext())
                {
                    var books = db.Books.FromSqlRaw("SELECT * FROM Books").OrderBy(b => b.Title).ToList();
                    dataGridView1.DataSource = books;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Parameterized_Query(object sender, EventArgs e)
        {
            try
            {
                using (BooksDbContext db = new BooksDbContext())
                {
                    SqlParameter first = new SqlParameter("@lowborder", Convert.ToInt32(textBox1.Text));
                    SqlParameter second = new SqlParameter("@highborder", Convert.ToInt32(textBox2.Text));
                    var books = db.Books.FromSqlRaw("select * from Books where pages>=@lowborder and pages<=@highborder", first, second).ToList();
                    dataGridView1.DataSource = books;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void SqlInterpolated(object sender, EventArgs e)
        {
            try
            {
                using (BooksDbContext db = new BooksDbContext())
                {
                    var first = Convert.ToInt32(textBox1.Text);
                    var second = Convert.ToInt32(textBox2.Text);
                    var books = db.Books.FromSqlInterpolated($"select * from Books where pages>={first} and pages<={second}").ToList();
                    dataGridView1.DataSource = books;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void QueryToInsert(object sender, EventArgs e)
        {
            try
            {
                using (BooksDbContext db = new BooksDbContext())
                {
                    int numberOfRowInserted = db.Database.ExecuteSqlRaw("INSERT INTO books (Title, Pages, PublishYear, Price, Author, IsAvailable, Genre, Rating )" +
                        "VALUES ('Платформа .NET та мова програмування C#', 300, 2020, 1000, 'Коноваленко', 1, 'Програмування', 4.7)");
                    if (numberOfRowInserted == 1)
                        MessageBox.Show("Запис успішно додано до таблиці!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void QueryToDelete(object sender, EventArgs e)
        {
            try
            {
                using (BooksDbContext db = new BooksDbContext())
                {
                    string title = "Платформа .NET та мова програмування C#";
                    int numberOfRowDeleted = db.Database.ExecuteSqlInterpolated($"DELETE FROM books WHERE title = {title}");
                    MessageBox.Show("Кількість віддалених записів: " + numberOfRowDeleted.ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void QueryToUpdate(object sender, EventArgs e)
        {
            try
            {
                using (BooksDbContext db = new BooksDbContext())
                {
                    int year = 2025;
                    string title = "Платформа .NET та мова програмування C#";
                    int numberOfRowUpdated = db.Database.ExecuteSqlInterpolated($"UPDATE books SET PublishYear = {year} WHERE Title = {title}");
                    MessageBox.Show("Кількість оновлених записів: " + numberOfRowUpdated.ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /*
          create function BooksList(
                @Author nvarchar(50)
            )
              returns @returntable table
              (
                BookId int,
                Title nvarchar(150),
	            Author nvarchar (100),
                PublishYear smallint,
	            Price decimal (8,2),
	            Pages int,
	            IsAvailable bit,
	            Genre varchar (50),
	            Rating float
            )
              as
              BEGIN
                INSERT @returntable
                SELECT BookId, Title, Author, PublishYear, Price, Pages, IsAvailable, Genre, Rating
	            FROM Books WHERE Author = @Author
                RETURN
              END
              go

              select * from BooksList(N'Тарас Шевченко')
        */

        private void ExecuteTableFunction(object sender, EventArgs e)
        {
            try
            {
                using (BooksDbContext db = new BooksDbContext())
                {
                    SqlParameter param = new SqlParameter("@author", "Тарас Шевченко");
                    var books = db.Books.FromSqlRaw("SELECT * FROM BooksList (@author)", param).ToList();
                    dataGridView1.DataSource = books;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /*
            create procedure ShowBooksByGenre
            @genre varchar (50) as
            select * from books
            where genre like @genre
            order by title desc
            go

            execute ShowBooksByGenre 'Фентезі' 
         */

        private void ShowBooksByThemes(object sender, EventArgs e)
        {
            try
            {
                using (BooksDbContext db = new BooksDbContext())
                {
                    SqlParameter param = new("@genre", "Фентезі");
                    var books = db.Books.FromSqlRaw("ShowBooksByGenre @genre", param).ToList();
                    dataGridView1.DataSource = books;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /*
            create procedure how_many_books @quantity int output  
            as
            select @quantity = COUNT(*) from books 
            go

            declare @quantity int
            execute how_many_books @quantity output
            select 'Кількість записів у таблиці Books:',@quantity
            go
        */

        private void How_many_books(object sender, EventArgs e)
        {
            try
            {
                using (BooksDbContext db = new BooksDbContext())
                {
                    SqlParameter param = new()
                    {
                        ParameterName = "@quantity",
                        SqlDbType = SqlDbType.Int,
                        Direction = ParameterDirection.Output,
                    };
                    db.Database.ExecuteSqlRaw("how_many_books @quantity out", param);
                    MessageBox.Show("Кількість записів у таблиці Books: " + param.Value.ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /*
           create procedure Delete_Book
           @title nvarchar (150) as
           delete from books where title like @title 
		   go
		   
            declare @title nvarchar(150)
            set @title = '%NET%'
            execute Delete_Book @title 
            go
        */

        private void Delete_Book(object sender, EventArgs e)
        {
            try
            {
                using (BooksDbContext db = new BooksDbContext())
                {
                    SqlParameter param = new()
                    {
                        ParameterName = "@title",
                        SqlDbType = SqlDbType.NVarChar,
                        Value = "%NET%"
                    };
                    var numberOfRowDeleted = db.Database.ExecuteSqlRaw("Delete_Book @title", param);
                    MessageBox.Show("Кількість віддалених записів: " + numberOfRowDeleted.ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /*
              Відобразити видавництво, яке має найбільшу кількість сторінок.

               create view sum_of_pages (pages, genre) as
               SELECT sum(pages), genre 
               FROM books
               GROUP BY genre
               go

              create procedure MaxPages @genre varchar(50) output, @sum int output
              as
              SELECT @genre=genre, @sum=sum(pages)
              FROM books
              GROUP BY genre
              HAVING sum(pages) = (SELECT max(pages) from sum_of_pages)
              go

               declare @genre varchar(50), @sum int
               execute MaxPages @genre output, @sum output
               select 'Видавництво:',@genre,'Сума:',@sum
         */

        private void MaxPages(object sender, EventArgs e)
        {
            try
            {
                using (BooksDbContext db = new BooksDbContext())
                {
                    SqlParameter param = new()
                    {
                        ParameterName = "@genre",
                        SqlDbType = SqlDbType.VarChar,
                        Direction = ParameterDirection.Output,
                        Size = 50
                    };
                    SqlParameter param2 = new()
                    {
                        ParameterName = "@sum",
                        SqlDbType = SqlDbType.Int,
                        Direction = ParameterDirection.Output
                    };
                    db.Database.ExecuteSqlRaw("MaxPages @genre out, @sum out", param, param2);
                    MessageBox.Show("Видавництво: " + param.Value.ToString() + "  Сума: " + param2.Value.ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /*
            create procedure Add_Book 
			    @Title nvarchar(150),
	            @Author nvarchar (100),
                @PublishYear smallint,
	            @Price decimal (8,2),
	            @Pages int,
	            @IsAvailable bit,
	            @Genre varchar (50),
	            @Rating float
            as
            INSERT INTO books (Title, Author, PublishYear, Price, Pages, IsAvailable, Genre, Rating)
            VALUES (@Title, @Author, @PublishYear, @Price, @Pages, @IsAvailable, @Genre, @Rating)
        */

        private void Add_Book(object sender, EventArgs e)
        {
            try
            {
                using (BooksDbContext db = new BooksDbContext())
                {
                    SqlParameter[] sqlParameters = {
                        new SqlParameter("Title", "Платформа .NET та мова програмування C#"),
                        new SqlParameter("Author", "Коноваленко"),
                        new SqlParameter("PublishYear", 2020),
                        new SqlParameter("Price", 1000),
                        new SqlParameter("Pages", 300),                    
                        new SqlParameter("IsAvailable", 1),
                        new SqlParameter("Genre", "Програмування"),
                        new SqlParameter("Rating", 4.7)
                    };
                    var numberOfRowInserted = db.Database.ExecuteSqlRaw("Add_Book @Title, @Author,  @PublishYear, @Price, @Pages, @IsAvailable, @Genre, @Rating", sqlParameters);
                    if (numberOfRowInserted == 1)
                        MessageBox.Show("Запис успішно додано до таблиці!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

    }
}
