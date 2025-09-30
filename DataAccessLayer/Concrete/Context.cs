using EntitiyLayer.Concrete;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Concrete
{
    public class Context : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("server=LAPTOP-Q6IJUUK7\\SQLEXPRESS;database=CoreProjeDB;integrated security=true");
        }
        public DbSet<Book> Books { get; set; }
        public DbSet<BookFilterDto> BookFilterDtos { get; set; }
        public DbSet<BookLoan> BookLoans { get; set; }
        public DbSet<BookReview> BookReviews { get; set; }
        public DbSet<Category> Categorys { get; set; }
        public DbSet<Writers> Writerses { get; set; }

        public DbSet<Comment> Comments { get; set; }

    }
}
