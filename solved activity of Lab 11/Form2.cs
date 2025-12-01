using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace solved_activity_of_Lab_11
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            LibraryContext context = new LibraryContext();
            var result = from b in context.Books
                         join a in context.Authors on b.AuthorId equals a.AuthorId
                         select new { b.Title, a.Name };

            dataGridView1.DataSource = result.ToList();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (var lc = new LibraryContext())
                {
                    
                    var existingBook = lc.Books.Find(1);
                    if (existingBook != null)
                    {
                        MessageBox.Show("Book with ID 1 already exists!");
                        return;
                    }

                   
                    var book = new Book
                    {
                        BookId = 1,
                        Title = "HP 1",
                        Author = new Author { AuthorId = 2, Name = "J.K. Rowling" },
                        Category = new Category { CategoryId = 3, CategoryName = "Fantasy" }
                    };

                    lc.Books.Add(book); 
                    lc.SaveChanges();

                    MessageBox.Show("Book added successfully!");
                }

                
                using (var Library = new LibraryContext())
                {
                    var result = from b in Library.Books
                                 join a in Library.Authors on b.AuthorId equals a.AuthorId
                                 select new { b.Title, a.Name };
                    dataGridView1.DataSource = result.ToList();
                }
            }
            catch (DbUpdateException ex)
            {
                MessageBox.Show($"Database Error: {ex.Message}\n\nInner Exception: {ex.InnerException?.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                using (var context = new LibraryContext())
                {
                    var result = from b in context.Books
                                 join c in context.Categories on b.CategoryId equals c.CategoryId
                                 select new { b.Title, c.CategoryName };

                    dataGridView2.DataSource = result.ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading categories: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                using (var context = new LibraryContext())
                {
                    var result = from a in context.Authors
                                 join b in context.Books on a.AuthorId equals b.AuthorId into bookGroup
                                 from bg in bookGroup.DefaultIfEmpty()
                                 group bg by a.Name into g
                                 select new
                                 {
                                     AuthorName = g.Key,
                                     BookCount = g.Count(b => b != null)
                                 };

                    dataGridView3.DataSource = result.ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading author stats: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                using (var context = new LibraryContext())
                {
                    var result = from c in context.Categories
                                 join b in context.Books on c.CategoryId equals b.CategoryId into bookGroup
                                 from bg in bookGroup.DefaultIfEmpty()
                                 group bg by c.CategoryName into g
                                 select new
                                 {
                                     CategoryName = g.Key,
                                     BookCount = g.Count(b => b != null)
                                 };

                    dataGridView4.DataSource = result.ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading category stats: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            
            try
            {
                using (var context = new LibraryContext())
                {
                   
                    context.Database.EnsureCreated();

                  
                    var booksWithAuthors = from b in context.Books
                                           join a in context.Authors on b.AuthorId equals a.AuthorId
                                           select new { b.Title, a.Name };
                    dataGridView1.DataSource = booksWithAuthors.ToList();

                    var booksWithCategories = from b in context.Books
                                              join c in context.Categories on b.CategoryId equals c.CategoryId
                                              select new { b.Title, c.CategoryName };
                    dataGridView2.DataSource = booksWithCategories.ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading form: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       
        private void btnClearData_Click(object sender, EventArgs e)
        {
            try
            {
                using (var context = new LibraryContext())
                {
                   
                    context.Books.RemoveRange(context.Books);
                    context.Authors.RemoveRange(context.Authors);
                    context.Categories.RemoveRange(context.Categories);
                    context.SaveChanges();

                    MessageBox.Show("All data cleared!");

                
                    Form2_Load(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error clearing data: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}