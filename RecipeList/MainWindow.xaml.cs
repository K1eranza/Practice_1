using System.Collections.Generic;
using System.Windows;

namespace RecipeList
{
    public partial class MainWindow : Window
    {
        public List<RecipeCategory> RecipeCategories { get; set; }
        private RecipeCategory categoria;

        public MainWindow()
        {
            InitializeComponent();

            RecipeCategories = new List<RecipeCategory>
            {
                new RecipeCategory { Name = "Перекус", Time = "5 минут" },
                new RecipeCategory { Name = "Завтрак", Time = "10 минут" },
                new RecipeCategory { Name = "Обед", Time = "20 минут" },
                new RecipeCategory { Name = "Полдник", Time = "25 минут" },
                new RecipeCategory { Name = "Ужин", Time = "40 минут" }
            };

            DataContext = this;
        }

        private void Change(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            categoria = (RecipeCategory)RecipesListBox.SelectedItem;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (categoria != null)
            {
                string recipe = GenerateRecipe(categoria);
                RecipeTextBlock.Text = recipe;
            }
            else
            {
                RecipeTextBlock.Text = "сначала выберите категорию рецепта";
            }
        }

        private string GenerateRecipe(RecipeCategory category)
        {
            return category.Name switch
            {
                "Перекус" => Snack(),
                "Завтрак" => Zavtrak(),
                "Обед" => Lunch(),
                "Полдник" => Poldnik(),
                "Ужин" => Dinner(),
                _ => "Рецепт не найден"
            };
        }

        private string Snack()
        {
            return $"=== ПЕРЕКУС (5 минут) ===\n\n" +
                   "Яблоко с арахисовой пастой\n\n" +
                   "Ингредиенты:\n" +
                   "- 1 яблоко\n" +
                   "- 2 ст. ложки арахисовой пасты\n" +
                   "- Щепотка корицы (по желанию)\n\n" +
                   "Инструкции:\n" +
                   "1. Яблоко вымыть и нарезать дольками\n" +
                   "2. На каждую дольку намазать арахисовую пасту\n" +
                   "3. Посыпать корицей по вкусу\n\n" +
                   "Приятного аппетита!";
        }

        private string Zavtrak()
        {
            return $"=== ЗАВТРАК (10 минут) ===\n\n" +
                   "Омлет с овощами\n\n" +
                   "Ингредиенты:\n" +
                   "- 2 яйца\n" +
                   "- 1/4 болгарского перца\n" +
                   "- 2-3 помидора черри\n" +
                   "- Щепотка соли\n" +
                   "- 1 ч. ложка растительного масла\n" +
                   "- Зелень по вкусу\n\n" +
                   "Инструкции:\n" +
                   "1. Яйца взбить вилкой с солью\n" +
                   "2. Перец нарезать кубиками, помидоры пополам\n" +
                   "3. На сковороде обжарить овощи 2 минуты\n" +
                   "4. Залить яйцами и жарить 5-7 минут под крышкой\n" +
                   "5. Посыпать зеленью перед подачей\n\n" +
                   "Приятного аппетита!";
        }

        private string Lunch()
        {
            return $"=== ОБЕД (20 минут) ===\n\n" +
                   "Куриный суп с лапшой\n\n" +
                   "Ингредиенты:\n" +
                   "- 200 г куриного филе\n" +
                   "- 1 л воды\n" +
                   "- 1 морковь\n" +
                   "- 1/2 луковицы\n" +
                   "- 100 г лапши\n" +
                   "- Соль, перец по вкусу\n" +
                   "- Зелень для подачи\n\n" +
                   "Инструкции:\n" +
                   "1. Курицу отварить в подсоленной воде 15 минут\n" +
                   "2. Морковь и лук нарезать, добавить в бульон\n" +
                   "3. Достать курицу, нарезать кубиками\n" +
                   "4. В кипящий бульон добавить лапшу и курицу\n" +
                   "5. Варить 5 минут, посыпать зеленью\n\n" +
                   "Приятного аппетита!";
        }

        private string Poldnik()
        {
            return $"=== ПОЛДНИК (25 минут) ===\n\n" +
                   "Тосты с авокадо и яйцом\n\n" +
                   "Ингредиенты:\n" +
                   "- 2 ломтика хлеба\n" +
                   "- 1 спелый авокадо\n" +
                   "- 2 яйца\n" +
                   "- Соль, перец по вкусу\n" +
                   "- 1 ч. ложка лимонного сока\n" +
                   "- Кунжут для посыпки\n\n" +
                   "Инструкции:\n" +
                   "1. Хлеб поджарить в тостере\n" +
                   "2. Авокадо размять вилкой, добавить соль и лимонный сок\n" +
                   "3. Яйца сварить вкрутую (8-10 минут)\n" +
                   "4. На тосты намазать авокадо\n" +
                   "5. Сверху выложить нарезанные яйца\n" +
                   "6. Посыпать перцем и кунжутом\n\n" +
                   "Приятного аппетита!";
        }

        private string Dinner()
        {
            return $"=== УЖИН (40 минут) ===\n\n" +
                   "Лосось с овощами в духовке\n\n" +
                   "Ингредиенты:\n" +
                   "- 2 стейка лосося\n" +
                   "- 1 кабачок\n" +
                   "- 1 баклажан\n" +
                   "- 1 болгарский перец\n" +
                   "- 2 ст. ложки оливкового масла\n" +
                   "- Соль, перец\n" +
                   "- Лимон для подачи\n\n" +
                   "Инструкции:\n" +
                   "1. Духовку разогреть до 200°C\n" +
                   "2. Овощи нарезать кубиками\n" +
                   "3. Смешать овощи с маслом и специями\n" +
                   "4. Выложить на противень, запекать 20 минут\n" +
                   "5. Добавить лосось, запекать еще 15 минут\n" +
                   "6. Подавать с долькой лимона\n\n" +
                   "Приятного аппетита!";
        }
    }

    public class RecipeCategory
    {
        public string? Name { get; set; }
        public string? Time { get; set; }
        public string DisplayText => $"{Name} ({Time})";
    }
}