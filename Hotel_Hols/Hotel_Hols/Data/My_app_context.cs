using Hotel_Hols.Models;
using Microsoft.EntityFrameworkCore;

namespace Hotel_Hols.Data
{
    public class My_app_context : DbContext
    {
        public My_app_context(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Guest> Guests { get; set; }
        public DbSet<Staff> Staff { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Room>().HasIndex(x => x.RoomNumber);

            modelBuilder.Entity<Guest>()
                .HasMany(x => x.Staff)
                .WithMany(x => x.Guests)
                .UsingEntity(x => x.ToTable("GuestStaff"));

            modelBuilder.Entity<Guest>()
                .HasOne(x => x.Room)
                .WithOne(x => x.Guest)
                .HasForeignKey<Guest>(x => x.RoomId);

            // Departments
            modelBuilder.Entity<Department>().HasData(
                new Department { Id = 1, Name = "Reception", Description = "Guest reception and assistance" },
                new Department { Id = 2, Name = "Housekeeping", Description = "Room cleaning and maintenance" },
                new Department { Id = 3, Name = "Restaurant", Description = "Food and beverage services" }
            );

            // Staff
            modelBuilder.Entity<Staff>().HasData(
                new Staff { Id = 1, Name = "Ahmed Ali", Email = "ahmed@hotel.com", DepartmentId = 1 },
                new Staff { Id = 2, Name = "Mona Hassan", Email = "mona@hotel.com", DepartmentId = 1 },
                new Staff { Id = 3, Name = "Omar Khaled", Email = "omar@hotel.com", DepartmentId = 2 },
                new Staff { Id = 4, Name = "Sara Mohamed", Email = "sara@hotel.com", DepartmentId = 3 }
            );

            // Rooms
            modelBuilder.Entity<Room>().HasData(
                new Room { Id = 1, RoomNumber = "101", Type = "Single" },
                new Room { Id = 2, RoomNumber = "102", Type = "Double" },
                new Room { Id = 3, RoomNumber = "201", Type = "Suite" }
            );

            // Guests
            modelBuilder.Entity<Guest>().HasData(
                new Guest { Id = 1, Name = "Ali Hassan", Email = "ali@gmail.com", RoomId = 1 },
                new Guest { Id = 2, Name = "Nour Ahmed", Email = "nour@gmail.com", RoomId = 2 },
                new Guest { Id = 3, Name = "Mariam Samir", Email = "mariam@gmail.com", RoomId = 3 }
            );

            base.OnModelCreating(modelBuilder);
        }
    }
}
