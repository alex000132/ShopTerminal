using ShoppingTerminal.Data.Models;

namespace ShoppingTerminal.Data.Database;

/// <summary>
/// Выполняет начальное заполнение базы данных тестовыми данными.
/// </summary>
public static class DbInitializer
{
    /// <summary>
    /// Добавляет роли, пользователей, товары,
    /// категории, производителей, статусы и заказы,
    /// если они отсутствуют в базе данных.
    /// </summary>
    /// <param name="context">
    /// Контекст базы данных приложения.
    /// </param>
    public static void Seed(AppDbContext context)
    {
        Console.WriteLine("SEED START");
        if (!context.Roles.Any())
        {
            context.Roles.AddRange(
                new Role { RoleName = "Администратор" },
                new Role { RoleName = "Менеджер" },
                new Role { RoleName = "Авторизованный клиент" }
            );

            context.SaveChanges();
        }

        if (!context.OrderStatuses.Any())
        {
            context.OrderStatuses.AddRange(
                new OrderStatus { Name = "Новый" },
                new OrderStatus { Name = "В обработке" },
                new OrderStatus { Name = "Завершен" }
            );

            context.SaveChanges();
        }
        if (!context.Manufacturers.Any())
        {
            context.Manufacturers.AddRange(
                new Manufacturer { Name = "Яуза" },
                new Manufacturer { Name = "Т8 Издательские технологии" },
                new Manufacturer { Name = "Прогресс книга" },
                new Manufacturer { Name = "Время" },
                new Manufacturer { Name = "Лениздат" },
                new Manufacturer { Name = "Неолит" },
                new Manufacturer { Name = "Амрита-Русь" },
                new Manufacturer { Name = "Златоуст" },
                new Manufacturer { Name = "Аспект Пресс" },
                new Manufacturer { Name = "ВКН" }
            );

            context.SaveChanges();
        }

        if (!context.Categories.Any())
        {
            context.Categories.AddRange(
                new Category { Name = "Художественная литература" },
                new Category { Name = "Учебник для вузов" },
                new Category { Name = "Хрестоматия" },
                new Category { Name = "Учебное пособие" }
            );

            context.SaveChanges();
        }

        if (!context.Users.Any())
        {
            context.Users.AddRange(
                new User
                {
                    FullName = "Никифорова Анна Семеновна",
                    Login = "94d5ous@gmail.com",
                    Password = "uzWC67",
                    RoleId = 1
                },
                new User
                {
                    FullName = "Степина Евгения Петровна",
                    Login = "uth4iz@mail.com",
                    Password = "2L6KZG",
                    RoleId = 1
                },
                new User
                {
                    FullName = "Михайлюк Анна Вячеславовна",
                    Login = "5d4zbu@tutanota.com",
                    Password = "rwVDh9",
                    RoleId = 1
                },
                new User
                {
                    FullName = "Ситдикова Елена Анатольевна",
                    Login = "ptec8ym@yahoo.com",
                    Password = "LdNyos",
                    RoleId = 2
                },
                new User
                {
                    FullName = "Ворсин Петр Евгеньевич",
                    Login = "1qz4kw@mail.com",
                    Password = "gynQMT",
                    RoleId = 2
                },
                new User
                {
                    FullName = "Старикова Елена Павловна",
                    Login = "4np6se@mail.com",
                    Password = "AtnDjr",
                    RoleId = 2
                },
                new User
                {
                    FullName = "Никифорова Весения Николаевна",
                    Login = "yzls62@outlook.com",
                    Password = "JlFRCZ",
                    RoleId = 3
                },
                new User
                {
                    FullName = "Сазонов Руслан Германович",
                    Login = "1diph5e@tutanota.com",
                    Password = "8ntwUp",
                    RoleId = 3
                },
                new User
                {
                    FullName = "Одинцов Серафим Артёмович",
                    Login = "tjde7c@yahoo.com",
                    Password = "YOyhfR",
                    RoleId = 3
                },
                new User
                {
                    FullName = "Степанов Михаил Артёмович",
                    Login = "wpmrc3do@tutanota.com",
                    Password = "RSbvHv",
                    RoleId = 3
                }
            );

            context.SaveChanges();
        }

        if (!context.Products.Any())
        {
            context.Products.AddRange(

                new Product
                {
                    Article = "A112T4",
                    Name = "Прокляты и убиты",
                    Unit = "шт.",
                    Price = 585,
                    Author = "Виктор Астафьев",
                    ManufacturerId = 1,
                    CategoryId = 1,
                    Discount = 25,
                    StockQuantity = 6,
                    Description = "Роман-эпопея",
                    Photo = "/Resources/1.jpg"
                },

                new Product
                {
                    Article = "G843H5",
                    Name = "Тайны и загадки отца Брауна",
                    Unit = "шт.",
                    Price = 193,
                    Author = "Гилберт Кит Честертон",
                    ManufacturerId = 1,
                    CategoryId = 1,
                    Discount = 30,
                    StockQuantity = 9,
                    Description = "Сборник рассказов",
                    Photo = "/Resources/2.jpg"
                },

                new Product
                {
                    Article = "D325D4",
                    Name = "Девайс",
                    Unit = "шт.",
                    Price = 1599,
                    Author = "Кирилл Календюк",
                    ManufacturerId = 2,
                    CategoryId = 1,
                    Discount = 5,
                    StockQuantity = 12,
                    Description = "Художественное произведение",
                    Photo = "/Resources/3.jpg"
                },

                new Product
                {
                    Article = "5432T5",
                    Name = "Необыкновенное обыкновенное чудо",
                    Unit = "шт.",
                    Price = 549,
                    Author = "Людмила Улицкая",
                    ManufacturerId = 2,
                    CategoryId = 1,
                    Discount = 15,
                    StockQuantity = 15,
                    Description = "Школьные истории",
                    Photo = "/Resources/4.jpg"
                },

                new Product
                {
                    Article = "F325D4",
                    Name = "Чук и Гек",
                    Unit = "шт.",
                    Price = 209,
                    Author = "Аркадий Гайдар",
                    ManufacturerId = 2,
                    CategoryId = 1,
                    Discount = 18,
                    StockQuantity = 3,
                    Description = "Повесть",
                    Photo = "/Resources/5.jpg"
                },

                new Product
                {
                    Article = "G432G6",
                    Name = "Информационная безопасность",
                    Unit = "шт.",
                    Price = 3899,
                    Author = "Юрий Родичев",
                    ManufacturerId = 3,
                    CategoryId = 2,
                    Discount = 22,
                    StockQuantity = 3,
                    Description = "Учебник",
                    Photo = "/Resources/6.jpg"
                },

                new Product
                {
                    Article = "H542F5",
                    Name = "Linux. Командная строка",
                    Unit = "шт.",
                    Price = 1799,
                    Author = "Дэниел Джей Барретт",
                    ManufacturerId = 3,
                    CategoryId = 2,
                    Discount = 4,
                    StockQuantity = 5,
                    Description = "Учебное пособие",
                    Photo = "/Resources/7.jpg"
                },

                new Product
                {
                    Article = "C346T5",
                    Name = "Квантовые миры",
                    Unit = "шт.",
                    Price = 1349,
                    Author = "Шон Кэрролл",
                    ManufacturerId = 3,
                    CategoryId = 2,
                    Discount = 5,
                    StockQuantity = 4,
                    Description = "Научно-популярная книга",
                    Photo = "/Resources/8.jpg"
                },

                new Product
                {
                    Article = "F256G6",
                    Name = "Вселенная",
                    Unit = "шт.",
                    Price = 1799,
                    Author = "Шон Кэрролл",
                    ManufacturerId = 3,
                    CategoryId = 2,
                    Discount = 6,
                    StockQuantity = 2,
                    Description = "Научно-популярная книга",
                    Photo = "/Resources/9.jpg"
                },

                new Product
                {
                    Article = "I532V5",
                    Name = "Пушкин. Бродский",
                    Unit = "шт.",
                    Price = 529,
                    Author = "Яков Гордин",
                    ManufacturerId = 4,
                    CategoryId = 3,
                    Discount = 8,
                    StockQuantity = 6,
                    Description = "Литературоведение",
                    Photo = "/Resources/10.jpg"
                },

                new Product
                {
                    Article = "G543F4",
                    Name = "Избранные эссе",
                    Unit = "шт.",
                    Price = 4925,
                    Author = "Иосиф Бродский",
                    ManufacturerId = 5,
                    CategoryId = 3,
                    Discount = 2,
                    StockQuantity = 24,
                    Description = "Сборник эссе",
                    Photo = "/Resources/11.jpg"
                },

                new Product
                {
                    Article = "J326V5",
                    Name = "Тысячелетие императрицы",
                    Unit = "шт.",
                    Price = 2599,
                    Author = "Янь Чуньян",
                    ManufacturerId = 5,
                    CategoryId = 3,
                    Discount = 5,
                    StockQuantity = 4,
                    Description = "Исторический роман",
                    Photo = "/Resources/12.jpg"
                },

                new Product
                {
                    Article = "I632F6",
                    Name = "Вечные спутники",
                    Unit = "шт.",
                    Price = 1599,
                    Author = "Дмитрий Мережковский",
                    ManufacturerId = 5,
                    CategoryId = 3,
                    Discount = 0,
                    StockQuantity = 6,
                    Description = "Литературная критика",
                    Photo = "/Resources/13.jpg"
                },

                new Product
                {
                    Article = "G632H6",
                    Name = "Портреты критиков",
                    Unit = "шт.",
                    Price = 1349,
                    Author = "Дмитрий Щербаков",
                    ManufacturerId = 6,
                    CategoryId = 3,
                    Discount = 2,
                    StockQuantity = 8,
                    Description = "Монография",
                    Photo = "/Resources/14.jpg"
                },

                new Product
                {
                    Article = "N642E5",
                    Name = "Теория искусства",
                    Unit = "шт.",
                    Price = 879,
                    Author = "Роджер Осборн",
                    ManufacturerId = 6,
                    CategoryId = 3,
                    Discount = 3,
                    StockQuantity = 2,
                    Description = "Краткий путеводитель",
                    Photo = "/Resources/15.jpg"
                },

                new Product
                {
                    Article = "G543F5",
                    Name = "Религиозные верования",
                    Unit = "шт.",
                    Price = 879,
                    Author = "Дмитрий Щербаков",
                    ManufacturerId = 7,
                    CategoryId = 3,
                    Discount = 4,
                    StockQuantity = 6,
                    Description = "История религии",
                    Photo = "/Resources/16.jpg"
                },

                new Product
                {
                    Article = "B653G6",
                    Name = "Русский язык",
                    Unit = "шт.",
                    Price = 2699,
                    Author = "Любовь Беляева",
                    ManufacturerId = 8,
                    CategoryId = 4,
                    Discount = 8,
                    StockQuantity = 9,
                    Description = "Учебное пособие",
                    Photo = "/Resources/17.jpg"
                },

                new Product
                {
                    Article = "7735J7",
                    Name = "Синтетический образ",
                    Unit = "шт.",
                    Price = 1099,
                    Author = "Сергей Моргачев",
                    ManufacturerId = 8,
                    CategoryId = 3,
                    Discount = 9,
                    StockQuantity = 4,
                    Description = "Философское исследование",
                    Photo = "/Resources/18.jpg"
                },

                new Product
                {
                    Article = "H436H7",
                    Name = "Английский язык в спорте",
                    Unit = "шт.",
                    Price = 1999,
                    Author = "Екатерина Габара",
                    ManufacturerId = 9,
                    CategoryId = 4,
                    Discount = 2,
                    StockQuantity = 0,
                    Description = "Учебное пособие",
                    Photo = "/Resources/19.jpg"
                },

                new Product
                {
                    Article = "H475R5",
                    Name = "Новый практический курс китайского языка",
                    Unit = "шт.",
                    Price = 608,
                    Author = "Татьяна Полянская",
                    ManufacturerId = 10,
                    CategoryId = 4,
                    Discount = 25,
                    StockQuantity = 12,
                    Description = "Учебное пособие",
                    Photo = "/Resources/20.jpg"
                }

            );

            context.SaveChanges();
        }

        if (!context.Orders.Any())
        {
            context.Orders.Add(
                new Order
                {
                    OrderNumber = 1001,
                    OrderDate = DateTime.Now,
                    DeliveryDate = DateTime.Now.AddDays(3),
                    ReceiveCode = "123",
                    UserId = 1,
                    OrderStatusId = 1
                });

            context.SaveChanges();
        }
    }

}