using Database_Driven_Blogging_Platform.Models;
using Microsoft.EntityFrameworkCore;

namespace Database_Driven_Blogging_Platform.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
        {
            
        }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Post> Posts { get; set; }

        public DbSet<Comment> Comments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Technology" },
                new Category { Id = 2, Name = "Health" },
                new Category { Id = 3, Name = "Lifestyle" }
                );

            modelBuilder.Entity<Post>().HasData(
                new Post
                {
                    Id = 1,
                    Title = "Tech Post 1",
                    Content = "Content for tech post 1",
                    Author = "Swati Jathar",
                    PublishedDate = new DateTime(2024, 1, 1),
                    CategoryId = 1,
                    FeatureImagePath = "images/tech1.jpg",
                },

                new Post
                {
                    Id = 2,
                    Title = "Health Post 1",
                    Content = "Content for health post 1",
                    Author = "Pradip Jathar",
                    PublishedDate = new DateTime(2024, 2, 1),
                    CategoryId = 2,
                    FeatureImagePath = "images/health1.jpg",
                },

                new Post
                {
                    Id = 3,
                    Title = "Lifestyle Post 1",
                    Content = "Content for lifestyle post 1",
                    Author = "Komal Jathar",
                    PublishedDate = new DateTime(2024, 3, 1),
                    CategoryId = 3,
                    FeatureImagePath = "images/lifestyle1.jpg",
                }


            );
        }
    }
}
