using Microsoft.AspNetCore.Identity;
using OnlineShopDVD.Models;

namespace OnlineShopDVD.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            // Ensure database is created
            await context.Database.EnsureCreatedAsync();

            // Create roles if they don't exist
            var roles = new[] { "SuperAdmin", "Admin", "Moderator", "Customer" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Create default admin user if no users exist
            if (!userManager.Users.Any())
            {
                var adminUser = new ApplicationUser
                {
                    UserName = "admin@onlineshopdvd.com",
                    Email = "admin@onlineshopdvd.com",
                    FirstName = "Admin",
                    LastName = "User",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, "Admin123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "SuperAdmin");
                }
            }

            // Seed categories if none exist
            if (!context.Categories.Any())
            {
                var categories = new List<Category>
                {
                    new Category { Name = "Action", Description = "High-energy films with exciting sequences" },
                    new Category { Name = "Comedy", Description = "Humorous and entertaining films" },
                    new Category { Name = "Drama", Description = "Serious, plot-driven presentations" },
                    new Category { Name = "Horror", Description = "Films designed to frighten and unsettle" },
                    new Category { Name = "Sci-Fi", Description = "Science fiction and futuristic themes" },
                    new Category { Name = "Thriller", Description = "Suspenseful and exciting films" }
                };

                context.Categories.AddRange(categories);
                await context.SaveChangesAsync();
            }

            // Seed DVDs if none exist
            if (!context.DVDs.Any())
            {
                var actionCategory = context.Categories.First(c => c.Name == "Action");
                var comedyCategory = context.Categories.First(c => c.Name == "Comedy");
                var sciFiCategory = context.Categories.First(c => c.Name == "Sci-Fi");

                var dvds = new List<DVD>
                {
                    new DVD
                    {
                        Title = "The Matrix",
                        Director = "The Wachowskis",
                        Cast = "Keanu Reeves, Laurence Fishburne, Carrie-Anne Moss",
                        CategoryId = actionCategory.Id,
                        ReleaseYear = 1999,
                        Description = "A computer hacker learns about the true nature of reality and his role in the war against its controllers.",
                        Price = 19.99m,
                        StockQuantity = 50,
                        ImageUrl = "/images/matrix.jpg"
                    },
                    new DVD
                    {
                        Title = "Inception",
                        Director = "Christopher Nolan",
                        Cast = "Leonardo DiCaprio, Marion Cotillard, Tom Hardy",
                        CategoryId = sciFiCategory.Id,
                        ReleaseYear = 2010,
                        Description = "A thief who steals corporate secrets through dream-sharing technology is given the inverse task of planting an idea into the mind of a C.E.O.",
                        Price = 24.99m,
                        StockQuantity = 30,
                        ImageUrl = "/images/inception.jpg"
                    },
                    new DVD
                    {
                        Title = "The Dark Knight",
                        Director = "Christopher Nolan",
                        Cast = "Christian Bale, Heath Ledger, Aaron Eckhart",
                        CategoryId = actionCategory.Id,
                        ReleaseYear = 2008,
                        Description = "When the menace known as the Joker wreaks havoc and chaos on the people of Gotham, Batman must accept one of the greatest psychological and physical tests of his ability to fight injustice.",
                        Price = 22.99m,
                        StockQuantity = 40,
                        ImageUrl = "/images/darkknight.jpg"
                    },
                    new DVD
                    {
                        Title = "Deadpool",
                        Director = "Tim Miller",
                        Cast = "Ryan Reynolds, Morena Baccarin, T.J. Miller",
                        CategoryId = comedyCategory.Id,
                        ReleaseYear = 2016,
                        Description = "A wisecracking mercenary gets experimented on and becomes immortal but ugly, and sets out to track down the man who ruined his looks.",
                        Price = 18.99m,
                        StockQuantity = 25,
                        ImageUrl = "/images/deadpool.jpg"
                    },
                    new DVD
                    {
                        Title = "Interstellar",
                        Director = "Christopher Nolan",
                        Cast = "Matthew McConaughey, Anne Hathaway, Jessica Chastain",
                        CategoryId = sciFiCategory.Id,
                        ReleaseYear = 2014,
                        Description = "A team of explorers travel through a wormhole in space in an attempt to ensure humanity's survival.",
                        Price = 26.99m,
                        StockQuantity = 35,
                        ImageUrl = "/images/interstellar.jpg"
                    },
                    new DVD
                    {
                        Title = "Midnights",
                        Director = "Taylor Swift",
                        Cast = "Taylor Swift",
                        CategoryId = comedyCategory.Id, // Using comedy category for music
                        ReleaseYear = 2022,
                        Description = "Taylor Swift's tenth studio album featuring pop and electronic music.",
                        Price = 12.99m,
                        StockQuantity = 50,
                        ImageUrl = "/images/music/midnights.jpg"
                    },
                    new DVD
                    {
                        Title = "30",
                        Director = "Adele",
                        Cast = "Adele",
                        CategoryId = comedyCategory.Id, // Using comedy category for music
                        ReleaseYear = 2021,
                        Description = "Adele's fourth studio album featuring soul and pop music.",
                        Price = 14.99m,
                        StockQuantity = 45,
                        ImageUrl = "/images/music/30.jpg"
                    },
                    new DVD
                    {
                        Title = "Renaissance",
                        Director = "Beyoncé",
                        Cast = "Beyoncé",
                        CategoryId = comedyCategory.Id, // Using comedy category for music
                        ReleaseYear = 2022,
                        Description = "Beyoncé's seventh studio album featuring dance and electronic music.",
                        Price = 15.99m,
                        StockQuantity = 40,
                        ImageUrl = "/images/music/renaissance.jpg"
                    },
                    new DVD
                    {
                        Title = "Her Loss",
                        Director = "Drake & 21 Savage",
                        Cast = "Drake, 21 Savage",
                        CategoryId = comedyCategory.Id, // Using comedy category for music
                        ReleaseYear = 2022,
                        Description = "Collaborative album by Drake and 21 Savage featuring hip-hop and rap music.",
                        Price = 13.99m,
                        StockQuantity = 35,
                        ImageUrl = "/images/music/herloss.jpg"
                    },
                    // More Movies
                    new DVD
                    {
                        Title = "Avatar: The Way of Water",
                        Director = "James Cameron",
                        Cast = "Sam Worthington, Zoe Saldana, Sigourney Weaver",
                        CategoryId = sciFiCategory.Id,
                        ReleaseYear = 2022,
                        Description = "Set more than a decade after the events of the first film, Avatar: The Way of Water begins to tell the story of the Sully family.",
                        Price = 29.99m,
                        StockQuantity = 60,
                        ImageUrl = "/images/avatar2.jpg"
                    },
                    new DVD
                    {
                        Title = "Top Gun: Maverick",
                        Director = "Joseph Kosinski",
                        Cast = "Tom Cruise, Miles Teller, Jennifer Connelly",
                        CategoryId = actionCategory.Id,
                        ReleaseYear = 2022,
                        Description = "After thirty years, Maverick is still pushing the envelope as a top naval aviator, but must confront ghosts of his past when he leads TOP GUN's elite graduates on a mission that demands the ultimate sacrifice from those chosen to fly it.",
                        Price = 27.99m,
                        StockQuantity = 55,
                        ImageUrl = "/images/topgun2.jpg"
                    },
                    new DVD
                    {
                        Title = "Spider-Man: No Way Home",
                        Director = "Jon Watts",
                        Cast = "Tom Holland, Zendaya, Benedict Cumberbatch",
                        CategoryId = actionCategory.Id,
                        ReleaseYear = 2021,
                        Description = "With Spider-Man's identity now revealed, Peter asks Doctor Strange for help. When a spell goes wrong, dangerous foes from other worlds start to appear, forcing Peter to discover what it truly means to be Spider-Man.",
                        Price = 25.99m,
                        StockQuantity = 45,
                        ImageUrl = "/images/spiderman.jpg"
                    },
                    new DVD
                    {
                        Title = "Dune",
                        Director = "Denis Villeneuve",
                        Cast = "Timothée Chalamet, Rebecca Ferguson, Oscar Isaac",
                        CategoryId = sciFiCategory.Id,
                        ReleaseYear = 2021,
                        Description = "Paul Atreides, a brilliant and gifted young man born into a great destiny beyond his understanding, must travel to the most dangerous planet in the universe to ensure the future of his family and his people.",
                        Price = 23.99m,
                        StockQuantity = 40,
                        ImageUrl = "/images/dune.jpg"
                    },
                    // More Music Albums
                    new DVD
                    {
                        Title = "Harry's House",
                        Director = "Harry Styles",
                        Cast = "Harry Styles",
                        CategoryId = comedyCategory.Id, // Using comedy category for music
                        ReleaseYear = 2022,
                        Description = "Harry Styles' third studio album featuring pop and rock music.",
                        Price = 16.99m,
                        StockQuantity = 50,
                        ImageUrl = "/images/music/harryshouse.jpg"
                    },
                    new DVD
                    {
                        Title = "Sour",
                        Director = "Olivia Rodrigo",
                        Cast = "Olivia Rodrigo",
                        CategoryId = comedyCategory.Id, // Using comedy category for music
                        ReleaseYear = 2021,
                        Description = "Olivia Rodrigo's debut studio album featuring pop and alternative music.",
                        Price = 15.99m,
                        StockQuantity = 45,
                        ImageUrl = "/images/music/sour.jpg"
                    },
                    new DVD
                    {
                        Title = "Planet Her",
                        Director = "Doja Cat",
                        Cast = "Doja Cat",
                        CategoryId = comedyCategory.Id, // Using comedy category for music
                        ReleaseYear = 2021,
                        Description = "Doja Cat's third studio album featuring pop, R&B, and hip-hop music.",
                        Price = 17.99m,
                        StockQuantity = 40,
                        ImageUrl = "/images/music/planether.jpg"
                    },
                    new DVD
                    {
                        Title = "Future Nostalgia",
                        Director = "Dua Lipa",
                        Cast = "Dua Lipa",
                        CategoryId = comedyCategory.Id, // Using comedy category for music
                        ReleaseYear = 2020,
                        Description = "Dua Lipa's second studio album featuring disco-pop and dance music.",
                        Price = 14.99m,
                        StockQuantity = 35,
                        ImageUrl = "/images/music/futurenostalgia.jpg"
                    },
                    // Games
                    new DVD
                    {
                        Title = "Elden Ring",
                        Director = "FromSoftware",
                        Cast = "George R.R. Martin, Hidetaka Miyazaki",
                        CategoryId = actionCategory.Id, // Using action category for games
                        ReleaseYear = 2022,
                        Description = "A fantasy action-RPG game developed by FromSoftware and published by Bandai Namco Entertainment.",
                        Price = 59.99m,
                        StockQuantity = 30,
                        ImageUrl = "/images/games/eldenring.jpg"
                    },
                    new DVD
                    {
                        Title = "The Legend of Zelda: Breath of the Wild",
                        Director = "Nintendo EPD",
                        Cast = "Nintendo",
                        CategoryId = actionCategory.Id, // Using action category for games
                        ReleaseYear = 2017,
                        Description = "An action-adventure game developed and published by Nintendo for the Nintendo Switch and Wii U consoles.",
                        Price = 49.99m,
                        StockQuantity = 25,
                        ImageUrl = "/images/games/zelda.jpg"
                    },
                    new DVD
                    {
                        Title = "Cyberpunk 2077",
                        Director = "CD Projekt Red",
                        Cast = "CD Projekt Red",
                        CategoryId = sciFiCategory.Id, // Using sci-fi category for games
                        ReleaseYear = 2020,
                        Description = "An open-world, action-adventure RPG set in the megalopolis of Night City.",
                        Price = 39.99m,
                        StockQuantity = 20,
                        ImageUrl = "/images/games/cyberpunk.jpg"
                    },
                    new DVD
                    {
                        Title = "The Witcher 3: Wild Hunt",
                        Director = "CD Projekt Red",
                        Cast = "CD Projekt Red",
                        CategoryId = actionCategory.Id, // Using action category for games
                        ReleaseYear = 2015,
                        Description = "An action role-playing game developed and published by CD Projekt Red.",
                        Price = 29.99m,
                        StockQuantity = 35,
                        ImageUrl = "/images/games/witcher3.jpg"
                    }
                };

                context.DVDs.AddRange(dvds);
                await context.SaveChangesAsync();
            }
        }
    }
}
