using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace Avalonia1;

// Класс одного рецепта
public class Recipe
{
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Ingredients { get; set; } = "";
    public string Instructions { get; set; } = "";
    public int CookingTime { get; set; }
    public bool IsFavorite { get; set; }
}

// Главное окно приложения
public partial class MainWindow : Window
{
    private List<Recipe> recipes = new List<Recipe>();

    private readonly string filePath = Path.Combine(
        Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData),
        "FamilyRecipeBook",
        "recipes.json");

    private StackPanel recipeList = new StackPanel();
    private TextBox searchBox = new TextBox();

    public MainWindow()
    {
        Title = "Семейная книга рецептов";
        Width = 1100;
        Height = 750;
        MinWidth = 750;
        MinHeight = 550;

        Background = Brush.Parse("#FFF8F0");

        LoadRecipes();
        CreateInterface();
    }

    // Создаём главное окно
    private void CreateInterface()
    {
        DockPanel mainPanel = new DockPanel();

        StackPanel header = new StackPanel();
        header.Spacing = 12;
        header.Margin = new Thickness(25);

        TextBlock title = new TextBlock();
        title.Text = " Семейная книга рецептов";
        title.FontSize = 32;
        title.FontWeight = FontWeight.Bold;
        title.Foreground = Brush.Parse("#704C40");

        header.Children.Add(title);

        TextBlock subtitle = new TextBlock();
        subtitle.Text = "Рецепты, которые хранят тепло нашей семьи ";
        subtitle.FontSize = 16;

        header.Children.Add(subtitle);

        searchBox.Watermark = "Поиск рецепта...";
        searchBox.FontSize = 16;

        searchBox.TextChanged += (sender, e) =>
        {
            ShowRecipes();
        };

        header.Children.Add(searchBox);

        StackPanel buttons = new StackPanel();
        buttons.Orientation = Orientation.Horizontal;
        buttons.Spacing = 10;

        Button addButton = CreateButton(" Добавить рецепт");

        addButton.Click += (sender, e) =>
        {
            OpenRecipeEditor(null);
        };

        Button allButton = CreateButton("Все рецепты");

        allButton.Click += (sender, e) =>
        {
            searchBox.Text = "";
            ShowRecipes();
        };

        Button favoritesButton = CreateButton("* Избранное");

        favoritesButton.Click += (sender, e) =>
        {
            ShowRecipes(true);
        };

        buttons.Children.Add(addButton);
        buttons.Children.Add(allButton);
        buttons.Children.Add(favoritesButton);

        header.Children.Add(buttons);

        DockPanel.SetDock(header, Dock.Top);
        mainPanel.Children.Add(header);

        ScrollViewer scroll = new ScrollViewer();

        recipeList.Spacing = 12;
        recipeList.Margin = new Thickness(25);

        scroll.Content = recipeList;

        mainPanel.Children.Add(scroll);

        Content = mainPanel;

        ShowRecipes();
    }

    // Создание кнопок
    private Button CreateButton(string text)
    {
        Button button = new Button();

        button.Content = text;
        button.Padding = new Thickness(15, 10);
        button.Background = Brush.Parse("#E8D8CC");
        button.Foreground = Brush.Parse("#50382F");

        return button;
    }

    // Показываем список рецептов
    private void ShowRecipes(bool favoritesOnly = false)
    {
        recipeList.Children.Clear();

        string search = searchBox.Text?.ToLower() ?? "";

        List<Recipe> filteredRecipes = recipes
            .Where(r =>
                r.Name.ToLower().Contains(search) &&
                (!favoritesOnly || r.IsFavorite))
            .ToList();

        if (filteredRecipes.Count == 0)
        {
            TextBlock emptyText = new TextBlock();

            emptyText.Text = "Рецепты не найдены";
            emptyText.FontSize = 18;

            recipeList.Children.Add(emptyText);
            return;
        }

        foreach (Recipe recipe in filteredRecipes)
        {
            Border card = new Border();

            card.Background = Brushes.White;
            card.CornerRadius = new CornerRadius(12);
            card.Padding = new Thickness(15);

            StackPanel cardPanel = new StackPanel();
            cardPanel.Spacing = 10;

            TextBlock name = new TextBlock();

            name.Text = recipe.IsFavorite
                ? "* " + recipe.Name
                : recipe.Name;

            name.FontSize = 21;
            name.FontWeight = FontWeight.Bold;

            cardPanel.Children.Add(name);

            TextBlock info = new TextBlock();

            info.Text =
                $"{recipe.Category} • {recipe.CookingTime} минут";

            cardPanel.Children.Add(info);

            StackPanel actions = new StackPanel();

            actions.Orientation = Orientation.Horizontal;
            actions.Spacing = 8;

            Button openButton = CreateButton("Открыть");

            openButton.Click += (sender, e) =>
            {
                OpenRecipe(recipe);
            };

            Button editButton = CreateButton("Изменить");

            editButton.Click += (sender, e) =>
            {
                OpenRecipeEditor(recipe);
            };

            Button favoriteButton = CreateButton(
                recipe.IsFavorite
                    ? "Убрать из избранного"
                    : "В избранное");

            favoriteButton.Click += (sender, e) =>
            {
                recipe.IsFavorite = !recipe.IsFavorite;

                SaveRecipes();
                ShowRecipes(favoritesOnly);
            };

            Button deleteButton = CreateButton("Удалить");

            deleteButton.Click += async (sender, e) =>
            {
                bool confirmed = await ConfirmDelete(recipe.Name);

                if (confirmed)
                {
                    recipes.Remove(recipe);
                    SaveRecipes();
                    ShowRecipes(favoritesOnly);
                }
            };

            actions.Children.Add(openButton);
            actions.Children.Add(editButton);
            actions.Children.Add(favoriteButton);
            actions.Children.Add(deleteButton);

            cardPanel.Children.Add(actions);

            card.Child = cardPanel;

            recipeList.Children.Add(card);
        }
    }

    // Открываем выбранный рецепт
    private void OpenRecipe(Recipe recipe)
    {
        Window window = new Window();

        window.Title = recipe.Name;
        window.Width = 650;
        window.Height = 600;
        window.Background = Brush.Parse("#FFF8F0");

        ScrollViewer scroll = new ScrollViewer();

        StackPanel panel = new StackPanel();

        panel.Margin = new Thickness(30);
        panel.Spacing = 18;

        TextBlock title = new TextBlock();

        title.Text = recipe.Name;
        title.FontSize = 30;
        title.FontWeight = FontWeight.Bold;

        panel.Children.Add(title);

        TextBlock category = new TextBlock();

        category.Text =
            $"Категория: {recipe.Category}\n" +
            $"Время приготовления: {recipe.CookingTime} минут";

        category.FontSize = 16;

        panel.Children.Add(category);

        TextBlock ingredientsTitle = new TextBlock();

        ingredientsTitle.Text = " Ингредиенты";
        ingredientsTitle.FontSize = 22;
        ingredientsTitle.FontWeight = FontWeight.Bold;

        panel.Children.Add(ingredientsTitle);

        TextBlock ingredients = new TextBlock();

        ingredients.Text = recipe.Ingredients;
        ingredients.TextWrapping = TextWrapping.Wrap;

        panel.Children.Add(ingredients);

        TextBlock instructionsTitle = new TextBlock();

        instructionsTitle.Text = "Способ приготовления";
        instructionsTitle.FontSize = 22;
        instructionsTitle.FontWeight = FontWeight.Bold;

        panel.Children.Add(instructionsTitle);

        TextBlock instructions = new TextBlock();

        instructions.Text = recipe.Instructions;
        instructions.TextWrapping = TextWrapping.Wrap;

        panel.Children.Add(instructions);

        scroll.Content = panel;
        window.Content = scroll;

        window.Show(this);
    }

    // Добавление и изменение рецептов
    private void OpenRecipeEditor(Recipe? recipe)
    {
        bool isEditing = recipe != null;

        Window window = new Window();

        window.Title = isEditing
            ? "Редактирование рецепта"
            : "Добавление рецепта";

        window.Width = 650;
        window.Height = 700;
        window.Background = Brush.Parse("#FFF8F0");

        ScrollViewer scroll = new ScrollViewer();

        StackPanel panel = new StackPanel();

        panel.Margin = new Thickness(25);
        panel.Spacing = 12;

        TextBox nameBox = new TextBox();
        nameBox.Watermark = "Название рецепта";
        nameBox.Text = recipe?.Name ?? "";

        TextBox categoryBox = new TextBox();
        categoryBox.Watermark = "Категория";
        categoryBox.Text = recipe?.Category ?? "";

        TextBox timeBox = new TextBox();
        timeBox.Watermark = "Время приготовления в минутах";

        timeBox.Text = recipe == null
            ? ""
            : recipe.CookingTime.ToString();

        TextBox ingredientsBox = new TextBox();
        ingredientsBox.Watermark = "Ингредиенты";
        ingredientsBox.Text = recipe?.Ingredients ?? "";
        ingredientsBox.AcceptsReturn = true;
        ingredientsBox.TextWrapping = TextWrapping.Wrap;
        ingredientsBox.Height = 150;

        TextBox instructionsBox = new TextBox();
        instructionsBox.Watermark = "Способ приготовления";
        instructionsBox.Text = recipe?.Instructions ?? "";
        instructionsBox.AcceptsReturn = true;
        instructionsBox.TextWrapping = TextWrapping.Wrap;
        instructionsBox.Height = 200;

        TextBlock errorText = new TextBlock();
        errorText.Foreground = Brushes.Red;
        errorText.TextWrapping = TextWrapping.Wrap;

        Button saveButton = CreateButton(" Сохранить рецепт");

        saveButton.Click += (sender, e) =>
        {
            string name = nameBox.Text?.Trim() ?? "";
            string category = categoryBox.Text?.Trim() ?? "";
            string ingredients = ingredientsBox.Text?.Trim() ?? "";
            string instructions = instructionsBox.Text?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(name))
            {
                errorText.Text = "Введите название рецепта.";
                return;
            }

            if (!int.TryParse(timeBox.Text, out int time) ||
                time <= 0)
            {
                errorText.Text =
                    "Введите правильное время приготовления.";
                return;
            }

            if (string.IsNullOrWhiteSpace(ingredients) ||
                string.IsNullOrWhiteSpace(instructions))
            {
                errorText.Text =
                    "Заполните ингредиенты и способ приготовления.";
                return;
            }

            if (recipe == null)
            {
                Recipe newRecipe = new Recipe();

                newRecipe.Name = name;
                newRecipe.Category = category;
                newRecipe.CookingTime = time;
                newRecipe.Ingredients = ingredients;
                newRecipe.Instructions = instructions;

                recipes.Add(newRecipe);
            }
            else
            {
                recipe.Name = name;
                recipe.Category = category;
                recipe.CookingTime = time;
                recipe.Ingredients = ingredients;
                recipe.Instructions = instructions;
            }

            SaveRecipes();
            ShowRecipes();

            window.Close();
        };

        panel.Children.Add(new TextBlock { Text = "Название" });
        panel.Children.Add(nameBox);

        panel.Children.Add(new TextBlock { Text = "Категория" });
        panel.Children.Add(categoryBox);

        panel.Children.Add(new TextBlock { Text = "Время приготовления" });
        panel.Children.Add(timeBox);

        panel.Children.Add(new TextBlock { Text = "Ингредиенты" });
        panel.Children.Add(ingredientsBox);

        panel.Children.Add(new TextBlock { Text = "Приготовление" });
        panel.Children.Add(instructionsBox);

        panel.Children.Add(errorText);
        panel.Children.Add(saveButton);

        scroll.Content = panel;
        window.Content = scroll;

        window.Show(this);
    }

    // Подтверждение удаления
    private async System.Threading.Tasks.Task<bool> ConfirmDelete(
        string recipeName)
    {
        Window dialog = new Window();

        dialog.Title = "Удаление рецепта";
        dialog.Width = 400;
        dialog.Height = 200;

        StackPanel panel = new StackPanel();

        panel.Margin = new Thickness(20);
        panel.Spacing = 15;

        TextBlock message = new TextBlock();

        message.Text = $"Удалить рецепт «{recipeName}»?";
        message.TextWrapping = TextWrapping.Wrap;

        panel.Children.Add(message);

        StackPanel buttons = new StackPanel();

        buttons.Orientation = Orientation.Horizontal;
        buttons.Spacing = 10;

        Button yesButton = CreateButton("Да, удалить");
        Button noButton = CreateButton("Отмена");

        yesButton.Click += (sender, e) =>
        {
            dialog.Close(true);
        };

        noButton.Click += (sender, e) =>
        {
            dialog.Close(false);
        };

        buttons.Children.Add(yesButton);
        buttons.Children.Add(noButton);

        panel.Children.Add(buttons);

        dialog.Content = panel;

        return await dialog.ShowDialog<bool>(this);
    }

    // Сохранение рецептов в JSON
    private void SaveRecipes()
    {
        string? directory = Path.GetDirectoryName(filePath);

        if (directory != null)
        {
            Directory.CreateDirectory(directory);
        }

        JsonSerializerOptions options = new JsonSerializerOptions();

        options.WriteIndented = true;

        string json = JsonSerializer.Serialize(recipes, options);

        File.WriteAllText(filePath, json);
    }

    // Загрузка рецептов из JSON
    private void LoadRecipes()
    {
        if (File.Exists(filePath))
        {
            try
            {
                string json = File.ReadAllText(filePath);

                recipes = JsonSerializer.Deserialize<List<Recipe>>(json)
                    ?? new List<Recipe>();
            }
            catch (Exception)
            {
                recipes = new List<Recipe>();
            }
        }
        else
        {
            AddFamilyRecipes();
            SaveRecipes();
        }
    }

    // Семейные рецепты
    private void AddFamilyRecipes()
    {
        recipes.Add(new Recipe
        {
            Name = "Бабушкин Наполеон",
            Category = "Семейное наследие",
            CookingTime = 120,
            Ingredients = "Семейный рецепт пока не заполнен.",
            Instructions = "Здесь будет настоящий бабушкин рецепт.",
            IsFavorite = true
        });

        // ПАПИН БОРЩ
        recipes.Add(new Recipe
        {
            Name = "Папин борщ",
            Category = "Семейное наследие",
            CookingTime = 150,

            Ingredients =
                "Говяжья грудинка — 800 г\n" +
                "Свежий буряк (свёкла) — 2 шт.\n" +
                "Картофель — 4 шт.\n" +
                "Капуста — 300 г\n" +
                "Морковь — 1 шт.\n" +
                "Лук — 1 шт.\n" +
                "Корень пастернака — 1 шт.\n" +
                "Томатная паста — 2 ст. л.\n" +
                "Лимонная кислота — немного, по вкусу\n" +
                "Чеснок — 2–3 зубчика\n" +
                "Лавровый лист, соль и перец — по вкусу\n" +
                "Вода — около 3 л",

            Instructions =
                "1. Говяжью грудинку залить холодной водой. " +
                "Довести до кипения, снять пену и варить " +
                "на небольшом огне до мягкости мяса.\n\n" +

                "2. Очистить картофель, морковь, лук, " +
                "свежий буряк и корень пастернака. " +
                "Нарезать овощи, капусту нашинковать.\n\n" +

                "3. Добавить овощи непосредственно " +
                "в мясной бульон без обжаривания. " +
                "Закладывать овощи с учётом времени " +
                "их приготовления.\n\n" +

                "4. Добавить томатную пасту и перемешать.\n\n" +

                "5. Добавить соль, перец, лавровый лист " +
                "и немного лимонной кислоты по вкусу.\n\n" +

                "6. Когда овощи станут мягкими, " +
                "добавить чеснок. Дать борщу настояться.",

            IsFavorite = true
        });

        recipes.Add(new Recipe
        {
            Name = "Мамина фунчоза",
            Category = "Семейное наследие",
            CookingTime = 40,
            Ingredients =
        "Фунчоза — 200 г\n" +
        "Куриное филе — 400 г\n" +
        "Морковь — 1 шт.\n" +
        "Болгарский перец — 1 шт.\n" +
        "Кабачок — 1 шт.\n" +
        "Соевый соус — по вкусу\n" +
        "Растительное масло — для обжаривания\n" +
        "Соль и специи — по вкусу",

            Instructions =
        "1. Нарезать курицу небольшими кусочками.\n\n" +
        "2. Обжарить курицу до полной готовности.\n\n" +
        "3. Нарезать морковь и болгарский перец. " +
        "Кабачок тщательно промыть и нарезать " +
        "вместе с кожурой, не очищая.\n\n" +
        "4. Потушить овощи до мягкости.\n\n" +
        "5. Приготовить фунчозу по инструкции " +
        "на упаковке.\n\n" +
        "6. Соединить горячую фунчозу с курицей " +
        "и тушёными овощами.\n\n" +
        "7. Готовое блюдо полить соевым соусом " +
        "непосредственно перед подачей.",

            IsFavorite = true
        });

        recipes.Add(new Recipe
        {
            Name = "Мой любимый бефстроганов",
            Category = "Семейное наследие",
            CookingTime = 60,
            Ingredients = "Семейный рецепт пока не заполнен.",
            Instructions = "Здесь будет мой любимый рецепт бефстроганова.",
            IsFavorite = true
        });
    }
}