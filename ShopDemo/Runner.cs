using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ShopDemo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopDemo
{
    public class Runner
    {
        public static void Run()
        {
            using var context = new AppDbContext();

            //cleaning database
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();

            //2 користувачі
            var user1 = new User { Id = Guid.NewGuid(), Name = "Omi", Login="alice", Password="123", Email="omi@mail.com" };
            var user2 = new User { Id = Guid.NewGuid(), Name = "Oni", Login="bob", Password="321", Email="oni@mail.com" };

            //3 категорії
            var cat1 = new Category { Id = Guid.NewGuid(), Name = "Electronics", Icon="null1.png" };
            var cat2 = new Category { Id = Guid.NewGuid(), Name = "Books", Icon="null2.png" };
            var cat3 = new Category { Id = Guid.NewGuid(), Name = "Clothes", Icon="null2.png" };

            //7 продуктів 
            var p1 = new Product { Id = Guid.NewGuid(), Name = "Laptop", Category = cat1, CategoryId = cat1.Id, Price=999, ActionPrice=1000, Description="black laptop", DescriptionField1="", DescriptionField2="", ImageUrl="" };
            var p2 = new Product { Id = Guid.NewGuid(), Name = "Smartphone", Category = cat1, CategoryId = cat1.Id, Price=888, ActionPrice=900, Description="IPhone", DescriptionField1="", DescriptionField2="", ImageUrl="" };
            var p3 = new Product { Id = Guid.NewGuid(), Name = "Headphones", Category = cat1, CategoryId = cat1.Id, Price=777, ActionPrice=800, Description="Airpots", DescriptionField1="", DescriptionField2="", ImageUrl="" };
            var p4 = new Product { Id = Guid.NewGuid(), Name = "Atomic Habits", Category = cat2, CategoryId = cat2.Id, Price=666, ActionPrice=700, Description="Very cool book", DescriptionField1="", DescriptionField2="", ImageUrl="" };
            var p5 = new Product { Id = Guid.NewGuid(), Name = "Textbook", Category = cat2, CategoryId = cat2.Id, Price=555, ActionPrice=600, Description="Text book is useful", DescriptionField1="", DescriptionField2="", ImageUrl="" };
            var p6 = new Product { Id = Guid.NewGuid(), Name = "T-Shirt", Category = cat3, CategoryId = cat3.Id, Price=444, ActionPrice=500, Description="a T-Shirt made of good material", DescriptionField1="", DescriptionField2="", ImageUrl="" };
            var p7 = new Product { Id = Guid.NewGuid(), Name = "Jeans", Category = cat3, CategoryId = cat3.Id, Price=333, ActionPrice=400, Description="we have jeans in different sizes and colors", DescriptionField1="", DescriptionField2="", ImageUrl="" };

            //та ключові слова для них
            var w1 = new Word { Id = Guid.NewGuid(), Header = "Tech", KeyWord = "Gadget" };
            var w2 = new Word { Id = Guid.NewGuid(), Header = "Reading", KeyWord = "Productivity" };
            var w3 = new Word { Id = Guid.NewGuid(), Header = "Clothes", KeyWord = "Fashion" };

            var kp1 = new KeyParams { Id = Guid.NewGuid(), Product = p1, ProductId=p1.Id,KeyWord=w1, KeyWordId=w1.Id};
            var kp2 = new KeyParams { Id = Guid.NewGuid(), Product = p2, ProductId=p2.Id,KeyWord=w1, KeyWordId=w1.Id};
            var kp3 = new KeyParams { Id = Guid.NewGuid(), Product = p4, ProductId=p4.Id,KeyWord=w2, KeyWordId=w2.Id};
            var kp4 = new KeyParams { Id = Guid.NewGuid(), Product = p6, ProductId=p6.Id,KeyWord=w3, KeyWordId=w3.Id};
            var kp5 = new KeyParams { Id = Guid.NewGuid(), Product = p7, ProductId=p7.Id,KeyWord=w3, KeyWordId=w3.Id};

            var cart1 = new Cart { Id = Guid.NewGuid(), Product = p1, ProductId=p1.Id, User = user1, UserId=user1.Id };
            var cart2 = new Cart { Id = Guid.NewGuid(), Product = p4, ProductId=p4.Id, User = user1, UserId=user1.Id };
            var cart3 = new Cart { Id = Guid.NewGuid(), Product = p6, ProductId=p6.Id, User = user2, UserId=user2.Id };

            // add entities and save
            context.AddRange(
                user1, user2,
                cat1, cat2, cat3,
                p1, p2, p3, p4, p5, p6, p7,
                w1, w2, w3,
                kp1, kp2, kp3, kp4, kp5,
                cart1, cart2, cart3
            );
            context.SaveChanges();
        }





        //GreedyLoad
        private static void GreedyLoad(AppDbContext context)
        {
            var users = context.Users.ToList();
            var categories = context.Categories.ToList();
            var products = context.Products.ToList();
            var keyParams = context.KeyParams.ToList();

            foreach (var user in users)
            {
                Console.WriteLine($"User: {user.Name} ({user.Email})");
                var carts = context.Carts.Where(c => c.UserId == user.Id).ToList();
                foreach (var cart in carts)
                {
                    var product = products.First(p => p.Id == cart.ProductId);
                    var keys = keyParams.Where(kp => kp.ProductId == product.Id)
                                        .Select(kp => kp.KeyWord.Header + " (" + kp.KeyWord.KeyWord + ")")
                                        .ToList();
                    Console.WriteLine($"{product.Name} | Price: {product.Price} | Keywords: {string.Join(", ", keys)}");
                }
            }
        }





        //ExplicitInclude
        private static void ExplicitInclude(AppDbContext context)
        {
            var users = context.Users
                               .Include(u => u.Carts)
                                   .ThenInclude(c => c.Product)
                                       .ThenInclude(p => p.KeyParams)
                                           .ThenInclude(kp => kp.KeyWord)
                               .ToList();

            foreach (var user in users)
            {
                Console.WriteLine($"User: {user.Name} ({user.Email})");
                foreach (var cart in user.Carts)
                {
                    var product = cart.Product;
                    var keys = product.KeyParams.Select(kp => kp.KeyWord.Header + " (" + kp.KeyWord.KeyWord + ")");
                    Console.WriteLine($"{product.Name} | Price: {product.Price} | Keywords: {string.Join(", ", keys)}");
                }
            }
            var categories = context.Categories
                                                .Include(c => c.Products)
                                                    .ThenInclude(p => p.KeyParams)
                                                        .ThenInclude(kp => kp.KeyWord)
                                                .ToList();

            Console.WriteLine("\nProducts by Category");
            foreach (var cat in categories)
            {
                Console.WriteLine($"Category: {cat.Name}");
                foreach (var p in cat.Products)
                {
                    var keys = p.KeyParams.Select(kp => kp.KeyWord.Header + " (" + kp.KeyWord.KeyWord + ")");
                    Console.WriteLine($"{p.Name} | Price: {p.Price} | Keywords: {string.Join(", ", keys)}");
                }
            }
        }




        // 3 Lazy Load
        private static void LazyLoad(AppDbContext context)
        {
            var users = context.Users.ToList();

            foreach (var user in users)
            {
                Console.WriteLine($"User: {user.Name} ({user.Email})");
                foreach (var cart in user.Carts)
                {
                    var product = cart.Product;
                    var keys = product.KeyParams.Select(kp => kp.KeyWord.Header + " (" + kp.KeyWord.KeyWord + ")");
                    Console.WriteLine($"Product: {product.Name} | Price: {product.Price} | Keywords: {string.Join(", ", keys)}");
                }
            }
        }







































    }
    }
