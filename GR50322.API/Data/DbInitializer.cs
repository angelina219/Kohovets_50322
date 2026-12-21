using GR50322.API.Data;
using GR50322.UI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GR50322.API.Data
{
    public static class DbInitializer
    {
        public static async Task SeedData(WebApplication app)
        {
           var uri = "https://localhost:7002/";

            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            await context.Database.MigrateAsync();

            if (!context.Categories.Any() && !context.Dishes.Any())
            {
               var categories = new Category[]
                {
                    new Category { Name = "Стартеры", NormalizedName = "starters" },
                    new Category { Name = "Салаты", NormalizedName = "salads" },
                    new Category { Name = "Супы", NormalizedName = "soups" },
                    new Category { Name = "Основные блюда", NormalizedName = "main-dishes" },
                    new Category { Name = "Напитки", NormalizedName = "drinks" },
                    new Category { Name = "Десерты", NormalizedName = "desserts" }
                };

                await context.Categories.AddRangeAsync(categories);
                await context.SaveChangesAsync();

                var dishes = new List<Dish>
                {
                    new Dish
                    {
                        Name = "Супчик",
                        Description = "Грузины рекомендуют",
                        Calories = 200,
                        Category = categories.FirstOrDefault(c => c.NormalizedName == "soups"),
                        Image = uri + "Images/Суп.jpg"
                    },
                    new Dish
                    {
                        Name = "Ворщ",
                        Description = "Сметанка в комплекте",
                        Calories = 330,
                        Category = categories.FirstOrDefault(c => c.NormalizedName == "soups"),
                        Image = uri + "Images/Борщ.jpg"
                    },
                    new Dish
                    {
                        Name = "Котлета",
                        Description = "Котлета из говядины",
                        Calories = 635,
                        Category = categories.FirstOrDefault(c => c.NormalizedName == "main-dishes"),
                        Image = uri + "Images/Котлета.jpg"
                    },
                    new Dish
                    {
                        Name = "Карбонара",
                        Description = "С беконом",
                        Calories = 524,
                        Category = categories.FirstOrDefault(c => c.NormalizedName == "main-dishes"),
                        Image = uri + "Images/Макароны.jpg"
                    },
                    new Dish
                    {
                        Name = "Компот",
                        Description = "Домашний",
                        Calories = 180,
                        Category = categories.FirstOrDefault(c => c.NormalizedName == "drinks"),
                        Image = uri + "Images/Компот.jpg"
                    },
                    new Dish
                    {
                        Name = "Оливьешка",
                        Description = "По советским рецептам и ничего лишнего",
                        Calories = 222,
                        Category = categories.FirstOrDefault(c => c.NormalizedName == "salads"),
                        Image = uri + "Images/Оливье.jpg"
                    }
                };

                await context.Dishes.AddRangeAsync(dishes);
                await context.SaveChangesAsync();
            }
        }
    }
}