using ArtGallery.Models;
using Microsoft.EntityFrameworkCore;

namespace ArtGallery.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ArtGalleryContext context)
        {
            // Removed EnsureDeleted() to prevent data loss on every restart
            context.Database.EnsureCreated();

            // Check if categories exist - if not, then seed basic data
            if (context.Categories.Any()) return;

            var categories = new Category[]
            {
                new Category { Name = "Calligraphy", Description = "Traditional and modern Islamic calligraphy" },
                new Category { Name = "Landscape", Description = "Breathtaking views of Pakistan's natural beauty" },
                new Category { Name = "Truck Art", Description = "Vibrant and cultural folk art of Pakistan" },
                new Category { Name = "Contemporary", Description = "Modern art from Pakistani visionaries" }
            };

            foreach (Category c in categories) context.Categories.Add(c);
            context.SaveChanges();

            if (!context.Artists.Any())
            {
                var artists = new Artist[]
                {
                    new Artist { Name = "Sadequain Naqqash", Email = "sadequain@artgallery.pk", Bio = "World-renowned Pakistani calligrapher and painter.", Nationality = "Pakistani", ProfilePicture = "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=400" },
                    new Artist { Name = "Abdur Rahman Chughtai", Email = "rahman@artgallery.pk", Bio = "The first significant modern Muslim artist from South Asia.", Nationality = "Pakistani", ProfilePicture = "https://images.unsplash.com/photo-1500648767791-00dcc994a43e?w=400" },
                    new Artist { Name = "Gulgee", Email = "gulgee@artgallery.pk", Bio = "Famous for his abstract paintings and calligraphy.", Nationality = "Pakistani", ProfilePicture = "https://images.unsplash.com/photo-1472099645785-5658abf4ff4e?w=400" },
                    new Artist { Name = "Zubayda Agha", Email = "zubayda@artgallery.pk", Bio = "Pioneer of modern art in Pakistan.", Nationality = "Pakistani", ProfilePicture = "https://images.unsplash.com/photo-1438761681033-6461ffad8d80?w=400" }
                };

                foreach (Artist a in artists) context.Artists.Add(a);
                context.SaveChanges();
            }

            // Artworks are now added manually via the Admin Panel
            // context.Artworks.AddRange(artworks); 

            if (!context.Admins.Any())
            {
                context.Admins.Add(new Admin { UserName = "admin", Email = "admin@artgallery.com", Password = "Password123", FullName = "Gallery Administrator" });
            }
            
            // Add some sample customers for testing if none exist
            if (!context.Customers.Any())
            {
                var customers = new Customer[]
                {
                    new Customer { FullName = "Ali Ahmed", Email = "ali@example.com", Password = "Password123", Address = "Lahore, Pakistan", Phone = "03001234567" },
                    new Customer { FullName = "Sara Khan", Email = "sara@example.com", Password = "Password123", Address = "Karachi, Pakistan", Phone = "03217654321" }
                };
                foreach (Customer c in customers) context.Customers.Add(c);
            }

            context.SaveChanges();
        }
    }
}
