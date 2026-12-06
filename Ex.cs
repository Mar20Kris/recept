using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;

class Recipe
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Ingredients { get; set; } = "";
    public string Instructions { get; set; } = "";
    public bool IsFavorite { get; set; }
}

class Program
{
    static List<Recipe> recipes = new List<Recipe>();

    static string filePath = Path.Combine(
        AppContext.BaseDirectory,
        "recipes.json"
    );

    static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        LoadRecipes();

        bool running = true;

        while (running)
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine("========================================");
            Console.WriteLine("       СЕМЕЙНАЯ КНИГА РЕЦЕПТОВ");
            Console.WriteLine("========================================");

            Console.ResetColor();

            Console.WriteLine();
            Console.WriteLine("Добро пожаловать в нашу семейную книгу!");
            Console.WriteLine();

            Console.WriteLine("1. Посмотреть все рецепты");
            Console.WriteLine("2. Посмотреть семейные рецепты");
            Console.WriteLine("3. Найти рецепт");
            Console.WriteLine("4. Добавить новый рецепт");
            Console.WriteLine("5. Изменить рецепт");
            Console.WriteLine("6. Удалить рецепт");
            Console.WriteLine("7. Добавить или убрать из избранного");
            Console.WriteLine("8. Посмотреть избранное");
            Console.WriteLine("9. Сохранить рецепты");
            Console.WriteLine("0. Выход");

            Console.WriteLine();
            Console.Write("Выберите действие: ");

            string choice = Console.ReadLine() ?? "";

            Console.Clear();

            switch (choice)
            {
                case "1":
                    ShowAllRecipes();
                    break;

                case "2":
                    ShowFamilyRecipes();
                    break;

                case "3":
                    SearchRecipe();
                    break;

                case "4":
                    AddRecipe();
                    break;

                case "5":
                    EditRecipe();
                    break;

                case "6":
                    DeleteRecipe();
                    break;

                case "7":
                    ToggleFavorite();
                    break;

                case "8":
                    ShowFavorites();
                    break;

                case "9":
                    SaveRecipes();
                    Console.WriteLine("Рецепты успешно сохранены!");
                    break;

                case "0":
                    SaveRecipes();
                    running = false;
                    Console.WriteLine("До новых встреч!");
                    break;

                default:
                    Console.WriteLine("Неверный пункт меню!");
                    break;
            }

            if (running)
            {
                Console.WriteLine();
                Console.WriteLine("Нажмите любую клавишу для продолжения...");
                Console.ReadKey(true);
            }
        }
    }

    // =====================================
    // ПРОСМОТР ВСЕХ РЕЦЕПТОВ
    // =====================================

    static void ShowAllRecipes()
    {
        Console.WriteLine("ВСЕ РЕЦЕПТЫ");
        Console.WriteLine("----------------------------------------");

        if (recipes.Count == 0)
        {
            Console.WriteLine("Рецептов пока нет.");
            return;
        }

        foreach (Recipe recipe in recipes.OrderBy(r => r.Id))
        {
            Console.WriteLine(
                $"{recipe.Id}. {recipe.Name} " +
                $"{(recipe.IsFavorite ? "♥" : "")}"
            );

            Console.WriteLine($"   Категория: {recipe.Category}");
        }

        Console.WriteLine();
        Console.Write("Введите номер рецепта для просмотра (0 — назад): ");

        int id = ReadNumber();

        if (id == 0)
            return;

        Recipe? selected = recipes.FirstOrDefault(r => r.Id == id);

        if (selected == null)
        {
            Console.WriteLine("Рецепт не найден.");
            return;
        }

        ShowRecipeDetails(selected);
    }

    // =====================================
    // СЕМЕЙНЫЕ РЕЦЕПТЫ
    // =====================================

    static void ShowFamilyRecipes()
    {
        Console.WriteLine("СЕМЕЙНЫЕ РЕЦЕПТЫ");
        Console.WriteLine("----------------------------------------");

        var family = recipes
            .Where(r => r.Category == "Семейные рецепты")
            .ToList();

        if (family.Count == 0)
        {
            Console.WriteLine("Семейных рецептов пока нет.");
            return;
        }

        foreach (Recipe recipe in family)
        {
            Console.WriteLine($"{recipe.Id}. {recipe.Name}");
        }

        Console.WriteLine();
        Console.Write("Введите номер рецепта (0 — назад): ");

        int id = ReadNumber();

        if (id == 0)
            return;

        Recipe? selected = family.FirstOrDefault(r => r.Id == id);

        if (selected != null)
        {
            ShowRecipeDetails(selected);
        }
        else
        {
            Console.WriteLine("Рецепт не найден.");
        }
    }

    // =====================================
    // ПОДРОБНОСТИ РЕЦЕПТА
    // =====================================

    static void ShowRecipeDetails(Recipe recipe)
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Yellow;

        Console.WriteLine("========================================");
        Console.WriteLine(recipe.Name.ToUpper());
        Console.WriteLine("========================================");

        Console.ResetColor();

        Console.WriteLine();
        Console.WriteLine("Категория: " + recipe.Category);

        if (recipe.IsFavorite)
        {
            Console.WriteLine("♥ Избранный рецепт");
        }

        Console.WriteLine();
        Console.WriteLine("ИНГРЕДИЕНТЫ:");
        Console.WriteLine("----------------------------------------");
        Console.WriteLine(recipe.Ingredients);

        Console.WriteLine();
        Console.WriteLine("СПОСОБ ПРИГОТОВЛЕНИЯ:");
        Console.WriteLine("----------------------------------------");
        Console.WriteLine(recipe.Instructions);
    }

    // =====================================
    // ПОИСК РЕЦЕПТОВ
    // =====================================

    static void SearchRecipe()
    {
        Console.WriteLine("ПОИСК РЕЦЕПТА");
        Console.WriteLine();

        Console.Write("Введите название блюда: ");

        string search = Console.ReadLine() ?? "";

        var results = recipes
            .Where(r => r.Name.Contains(
                search,
                StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (results.Count == 0)
        {
            Console.WriteLine("Ничего не найдено.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine("Найденные рецепты:");

        foreach (Recipe recipe in results)
        {
            Console.WriteLine($"{recipe.Id}. {recipe.Name}");
        }

        Console.WriteLine();
        Console.Write("Введите номер рецепта (0 — назад): ");

        int id = ReadNumber();

        if (id == 0)
            return;

        Recipe? selected = results.FirstOrDefault(r => r.Id == id);

        if (selected != null)
        {
            ShowRecipeDetails(selected);
        }
        else
        {
            Console.WriteLine("Рецепт не найден.");
        }
    }

    // =====================================
    // ДОБАВЛЕНИЕ РЕЦЕПТА
    // =====================================

    static void AddRecipe()
    {
        Console.WriteLine("ДОБАВЛЕНИЕ НОВОГО РЕЦЕПТА");
        Console.WriteLine();

        Console.Write("Название блюда: ");
        string name = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Название не может быть пустым.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine("Выберите категорию:");
        Console.WriteLine("1. Семейные рецепты");
        Console.WriteLine("2. Первые блюда");
        Console.WriteLine("3. Вторые блюда");
        Console.WriteLine("4. Десерты");
        Console.WriteLine("5. Завтраки");
        Console.WriteLine("6. Другое");

        Console.Write("Номер категории: ");

        string categoryChoice = Console.ReadLine() ?? "";

        string category = categoryChoice switch
        {
            "1" => "Семейные рецепты",
            "2" => "Первые блюда",
            "3" => "Вторые блюда",
            "4" => "Десерты",
            "5" => "Завтраки",
            _ => "Другое"
        };

        Console.WriteLine();
        Console.WriteLine("Введите ингредиенты.");
        Console.WriteLine("Каждый ингредиент с новой строки.");
        Console.WriteLine("Для завершения введите слово КОНЕЦ.");

        string ingredients = ReadMultilineText();

        Console.WriteLine();
        Console.WriteLine("Введите способ приготовления.");
        Console.WriteLine("Каждый шаг с новой строки.");
        Console.WriteLine("Для завершения введите слово КОНЕЦ.");

        string instructions = ReadMultilineText();

        int newId = recipes.Count == 0
            ? 1
            : recipes.Max(r => r.Id) + 1;

        Recipe newRecipe = new Recipe
        {
            Id = newId,
            Name = name,
            Category = category,
            Ingredients = ingredients,
            Instructions = instructions,
            IsFavorite = false
        };

        recipes.Add(newRecipe);

        SaveRecipes();

        Console.WriteLine();
        Console.WriteLine("Рецепт успешно добавлен!");
    }

    // =====================================
    // РЕДАКТИРОВАНИЕ РЕЦЕПТА
    // =====================================

    static void EditRecipe()
    {
        Console.WriteLine("РЕДАКТИРОВАНИЕ РЕЦЕПТА");
        Console.WriteLine();

        PrintRecipeNames();

        Console.WriteLine();
        Console.Write("Введите номер рецепта: ");

        int id = ReadNumber();

        Recipe? recipe = recipes.FirstOrDefault(r => r.Id == id);

        if (recipe == null)
        {
            Console.WriteLine("Рецепт не найден.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine("Редактируем: " + recipe.Name);

        Console.WriteLine();
        Console.Write("Новое название (Enter — оставить прежнее): ");

        string newName = Console.ReadLine() ?? "";

        if (!string.IsNullOrWhiteSpace(newName))
        {
            recipe.Name = newName;
        }

        Console.WriteLine();
        Console.WriteLine("Изменить ингредиенты? (да/нет)");

        string answer = Console.ReadLine() ?? "";

        if (answer.Equals("да", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Введите ингредиенты. КОНЕЦ — завершить.");

            recipe.Ingredients = ReadMultilineText();
        }

        Console.WriteLine();
        Console.WriteLine("Изменить приготовление? (да/нет)");

        answer = Console.ReadLine() ?? "";

        if (answer.Equals("да", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Введите приготовление. КОНЕЦ — завершить.");

            recipe.Instructions = ReadMultilineText();
        }

        SaveRecipes();

        Console.WriteLine();
        Console.WriteLine("Изменения сохранены!");
    }

    // =====================================
    // УДАЛЕНИЕ РЕЦЕПТА
    // =====================================

    static void DeleteRecipe()
    {
        Console.WriteLine("УДАЛЕНИЕ РЕЦЕПТА");
        Console.WriteLine();

        PrintRecipeNames();

        Console.WriteLine();
        Console.Write("Введите номер рецепта: ");

        int id = ReadNumber();

        Recipe? recipe = recipes.FirstOrDefault(r => r.Id == id);

        if (recipe == null)
        {
            Console.WriteLine("Рецепт не найден.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"Удалить «{recipe.Name}»? (да/нет)");

        string answer = Console.ReadLine() ?? "";

        if (answer.Equals("да", StringComparison.OrdinalIgnoreCase))
        {
            recipes.Remove(recipe);

            SaveRecipes();

            Console.WriteLine("Рецепт удалён.");
        }
        else
        {
            Console.WriteLine("Удаление отменено.");
        }
    }

    // =====================================
    // ИЗБРАННОЕ
    // =====================================

    static void ToggleFavorite()
    {
        Console.WriteLine("УПРАВЛЕНИЕ ИЗБРАННЫМ");
        Console.WriteLine();

        PrintRecipeNames();

        Console.WriteLine();
        Console.Write("Введите номер рецепта: ");

        int id = ReadNumber();

        Recipe? recipe = recipes.FirstOrDefault(r => r.Id == id);

        if (recipe == null)
        {
            Console.WriteLine("Рецепт не найден.");
            return;
        }

        recipe.IsFavorite = !recipe.IsFavorite;

        SaveRecipes();

        Console.WriteLine(
            recipe.IsFavorite
                ? "Рецепт добавлен в избранное!"
                : "Рецепт удалён из избранного!"
        );
    }

    static void ShowFavorites()
    {
        Console.WriteLine("ИЗБРАННЫЕ РЕЦЕПТЫ");
        Console.WriteLine();

        var favorites = recipes.Where(r => r.IsFavorite).ToList();

        if (favorites.Count == 0)
        {
            Console.WriteLine("Избранных рецептов пока нет.");
            return;
        }

        foreach (Recipe recipe in favorites)
        {
            Console.WriteLine($"♥ {recipe.Id}. {recipe.Name}");
        }

        Console.WriteLine();
        Console.Write("Введите номер рецепта (0 — назад): ");

        int id = ReadNumber();

        if (id == 0)
            return;

        Recipe? selected = favorites.FirstOrDefault(r => r.Id == id);

        if (selected != null)
        {
            ShowRecipeDetails(selected);
        }
        else
        {
            Console.WriteLine("Рецепт не найден.");
        }
    }

    // =====================================
    // СОХРАНЕНИЕ JSON
    // =====================================

    static void SaveRecipes()
    {
        try
        {
            JsonSerializerOptions options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(recipes, options);

            File.WriteAllText(filePath, json, Encoding.UTF8);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка сохранения: " + ex.Message);
        }
    }

    // =====================================
    // ЗАГРУЗКА JSON
    // =====================================

    static void LoadRecipes()
    {
        if (File.Exists(filePath))
        {
            try
            {
                string json = File.ReadAllText(filePath, Encoding.UTF8);

                recipes = JsonSerializer.Deserialize<List<Recipe>>(json)
                    ?? new List<Recipe>();

                return;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка загрузки: " + ex.Message);
                Console.WriteLine("Будут загружены начальные рецепты.");
            }
        }

        AddDefaultRecipes();
        SaveRecipes();
    }

    // =====================================
    // НАЧАЛЬНЫЕ СЕМЕЙНЫЕ РЕЦЕПТЫ
    // =====================================

    static void AddDefaultRecipes()
    {
        recipes.Add(new Recipe
        {
            Id = 1,
            Name = "Папин борщ",
            Category = "Семейные рецепты",

            Ingredients =
                "Говяжья грудинка\n" +
                "Картофель\n" +
                "Свежая свёкла\n" +
                "Морковь\n" +
                "Капуста\n" +
                "Лук\n" +
                "Корень пастернака\n" +
                "Томатная паста\n" +
                "Соль и специи\n" +
                "Сухой лимон",

            Instructions =
                "1. Сварить бульон из говяжьей грудинки.\n" +
                "2. Нарезать картофель и остальные овощи.\n" +
                "3. Добавить овощи непосредственно в бульон.\n" +
                "4. Положить свежую свёклу и пастернак.\n" +
                "5. Добавить томатную пасту.\n" +
                "6. Приправить специями.\n" +
                "7. Варить до готовности.\n\n" +
                "Особенность: борщ готовится без зажарки."
        });

        recipes.Add(new Recipe
        {
            Id = 2,
            Name = "Мамина фунчоза",
            Category = "Семейные рецепты",

            Ingredients =
                "Фунчоза\n" +
                "Куриное филе\n" +
                "Морковь\n" +
                "Болгарский перец\n" +
                "Кабачок с кожурой\n" +
                "Соевый соус\n" +
                "Растительное масло\n" +
                "Специи",

            Instructions =
                "1. Нарезать куриное филе.\n" +
                "2. Обжарить курицу отдельно.\n" +
                "3. Нарезать морковь, перец и кабачок.\n" +
                "4. Потушить овощи.\n" +
                "5. Приготовить фунчозу по инструкции.\n" +
                "6. Соединить ингредиенты.\n" +
                "7. Подавать горячей.\n" +
                "8. Полить соевым соусом.\n\n" +
                "Особенность: без лука."
        });

        recipes.Add(new Recipe
        {
            Id = 3,
            Name = "Мой любимый бефстроганов",
            Category = "Семейные рецепты",

            Ingredients =
                "Говядина\n" +
                "Шампиньоны\n" +
                "Репчатый лук\n" +
                "Сметана\n" +
                "Соль\n" +
                "Перец\n" +
                "Картофель\n" +
                "Маринованные корнишоны",

            Instructions =
                "1. Нарезать говядину полосками.\n" +
                "2. Отдельно обжарить грибы.\n" +
                "3. Затем обжарить лук.\n" +
                "4. Отдельно приготовить мясо.\n" +
                "5. Соединить мясо, грибы и лук.\n" +
                "6. Добавить сметану.\n" +
                "7. Потушить до готовности.\n" +
                "8. Приготовить картофельное пюре.\n" +
                "9. Подавать с пюре и корнишонами.\n\n" +
                "Особенность: без муки, соус только из сметаны."
        });

        recipes.Add(new Recipe
        {
            Id = 4,
            Name = "Бабушкин Наполеон",
            Category = "Семейные рецепты",

            Ingredients =
                "Семейный рецепт будет дополнен.",

            Instructions =
                "Здесь будет записан настоящий " +
                "бабушкин рецепт торта Наполеон."
        });

        recipes.Add(new Recipe
        {
            Id = 5,
            Name = "Домашние сырники",
            Category = "Завтраки",

            Ingredients =
                "Творог — 3 пачки\n" +
                "Яичные желтки\n" +
                "Рисовая мука\n" +
                "Ванилин\n" +
                "Сахар по вкусу",

            Instructions =
                "1. Протереть творог через сито.\n" +
                "2. Добавить желтки.\n" +
                "3. Добавить рисовую муку.\n" +
                "4. Добавить ванилин.\n" +
                "5. Перемешать массу.\n" +
                "6. Сформировать сырники.\n" +
                "7. Обжарить до золотистой корочки."
        });

        recipes.Add(new Recipe
        {
            Id = 6,
            Name = "Слишком ленивые голубцы",
            Category = "Вторые блюда",

            Ingredients =
                "Фарш индейки\n" +
                "Капуста\n" +
                "2 яйца\n" +
                "Томатный соус\n" +
                "Сметана\n" +
                "Соль и специи",

            Instructions =
                "1. Измельчить капусту.\n" +
                "2. Смешать с фаршем индейки.\n" +
                "3. Добавить два яйца.\n" +
                "4. Добавить специи.\n" +
                "5. Сформировать котлетки.\n" +
                "6. При необходимости заморозить.\n" +
                "7. Обжарить котлетки.\n" +
                "8. Потушить в томатном соусе " +
                "со сметаной до готовности.\n\n" +
                "Особенность: без риса."
        });

        recipes.Add(new Recipe
        {
            Id = 7,
            Name = "Яблочная шарлотка",
            Category = "Десерты",

            Ingredients =
                "Яблоки — 3 шт.\n" +
                "Яйца — 3 шт.\n" +
                "Сахар — 150 г\n" +
                "Мука — 150 г\n" +
                "Разрыхлитель — 1 ч. л.",

            Instructions =
                "1. Взбить яйца с сахаром.\n" +
                "2. Добавить муку и разрыхлитель.\n" +
                "3. Нарезать яблоки.\n" +
                "4. Выложить яблоки в форму.\n" +
                "5. Залить тестом.\n" +
                "6. Выпекать при 180 градусах " +
                "около 35–40 минут."
        });

        recipes.Add(new Recipe
        {
            Id = 8,
            Name = "Грибной крем-суп",
            Category = "Первые блюда",

            Ingredients =
                "Шампиньоны — 400 г\n" +
                "Картофель — 2 шт.\n" +
                "Лук — 1 шт.\n" +
                "Сливки — 200 мл\n" +
                "Вода или бульон\n" +
                "Соль и перец",

            Instructions =
                "1. Нарезать грибы и лук.\n" +
                "2. Обжарить грибы с луком.\n" +
                "3. Отварить картофель.\n" +
                "4. Соединить ингредиенты.\n" +
                "5. Измельчить блендером.\n" +
                "6. Добавить сливки.\n" +
                "7. Прогреть суп, не доводя " +
                "до сильного кипения."
        });
    }

    // =====================================
    // ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ
    // =====================================

    static void PrintRecipeNames()
    {
        foreach (Recipe recipe in recipes)
        {
            Console.WriteLine($"{recipe.Id}. {recipe.Name}");
        }
    }

    static int ReadNumber()
    {
        string input = Console.ReadLine() ?? "";

        if (int.TryParse(input, out int number))
        {
            return number;
        }

        return -1;
    }

    static string ReadMultilineText()
    {
        StringBuilder builder = new StringBuilder();

        while (true)
        {
            string line = Console.ReadLine() ?? "";

            if (line.Equals(
                "КОНЕЦ",
                StringComparison.OrdinalIgnoreCase))
            {
                break;
            }

            builder.AppendLine(line);
        }

        return builder.ToString().TrimEnd();
    }
}
