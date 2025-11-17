using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Pal_Adel_Lab2.Models;

namespace Pal_Adel_Lab2.Data
{
    public class Pal_Adel_Lab2Context : DbContext
    {
        public Pal_Adel_Lab2Context (DbContextOptions<Pal_Adel_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Pal_Adel_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Pal_Adel_Lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Pal_Adel_Lab2.Models.Author> Author { get; set; } = default!;
        public DbSet<Pal_Adel_Lab2.Models.Category> Category { get; set; } = default!;
    }
}
