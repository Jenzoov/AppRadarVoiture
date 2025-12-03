using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


namespace RadarLib;
  
internal partial class MyContext : DbContext
{
    public virtual DbSet<Immatriculation> Immatriculations { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=RadarSQL;persist security info = True; trust server certificate=true;");
    }
}
