using Domin.Entittes;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructre.Context
{
    public class BookContext : DbContext
    {
        public BookContext(DbContextOptions<BookContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            var relationShips = modelBuilder.Model
                .GetEntityTypes().SelectMany(e => e.GetForeignKeys());

            foreach (var relationship in relationShips)
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }

            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<ServiceCategory>().HasData(
                new ServiceCategory { Id = 1, Name = "Plumbing", Code = Domin.Enums.ServiceCategoryeEnum.Plumbing },
                new ServiceCategory { Id = 2, Name = "Electrical", Code = Domin.Enums.ServiceCategoryeEnum.Electrical },
                new ServiceCategory { Id = 3, Name = "Cleaning", Code = Domin.Enums.ServiceCategoryeEnum.Cleaning },
                new ServiceCategory { Id = 4, Name = "Landscaping", Code = Domin.Enums.ServiceCategoryeEnum.Landscaping },
                new ServiceCategory { Id = 5, Name = "Painting", Code = Domin.Enums.ServiceCategoryeEnum.Painting },
                new ServiceCategory { Id = 6, Name = "Carpentry", Code = Domin.Enums.ServiceCategoryeEnum.Carpentry },
                new ServiceCategory { Id = 7, Name = "HVAC", Code = Domin.Enums.ServiceCategoryeEnum.HVAC },
                new ServiceCategory { Id = 8, Name = "Roofing", Code = Domin.Enums.ServiceCategoryeEnum.Roofing },
                new ServiceCategory { Id = 9, Name = "PestControl", Code = Domin.Enums.ServiceCategoryeEnum.PestControl },
                new ServiceCategory { Id = 10, Name = "MovingServices", Code = Domin.Enums.ServiceCategoryeEnum.MovingServices }
            );
        }

        public async Task<object> SavechangesAsync()
        {
            throw new NotImplementedException();
        }

        public DbSet<User> Users { get; set; }
        public DbSet<ServiceProvider> ServiceProviders { get; set; }
        public DbSet<ClientUser> ClientUsers { get; set; }
        public DbSet<RefershToken> RefershTokens { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<ServiceCategory> ServiceCategories { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Chat> Chats { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
    }
}