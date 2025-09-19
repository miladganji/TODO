using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TOTO.Domain.Entities;

namespace TODO.Infra.Data
{
    public class ToDoDbContext:DbContext
    {
        

        public ToDoDbContext(DbContextOptions<ToDoDbContext> options)
            : base(options)
        {


        }

        public DbSet<User> Tbl_User { get; set; }
        public DbSet<ToDo> Tbl_ToDo { get; set; }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var modifiedUsers = ChangeTracker.Entries<User>()
                .Where(e => e.State == EntityState.Modified);

            foreach (var entry in modifiedUsers)
            {
                entry.Entity.UpdateDate = DateTime.UtcNow; 
            }
            var newuser = ChangeTracker.Entries<User>()
                .Where(e => e.State == EntityState.Added);

            foreach (var entry in newuser)
            {
                entry.Entity.CreateDate = DateTime.UtcNow;
            }

            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}
