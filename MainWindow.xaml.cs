using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PhehelloSemoko_ST10163295_PROG6221_FinalPOE
{
    public partial class MainWindow : Window
    {
        private List<string> recipeNames;
        private List<List<string>> ingredients;
        private List<List<string>> foodGroups;
        private List<List<int>> calories;

        public MainWindow(List<string> recipeNames, List<List<string>> ingredients, List<List<string>> foodGroups, List<List<int>> calories)
        {
            InitializeComponent();
            this.recipeNames = recipeNames;
            this.ingredients = ingredients;
            this.foodGroups = foodGroups;
            this.calories = calories;
            
        }

        private void FilterRecipes_Click(object sender, RoutedEventArgs e)
        {
            string ingredientFilter = IngredientFilterTextBox.Text.ToLower();
            string foodGroupFilter = FoodGroupFilterComboBox.Text;
            int maxCalories = int.TryParse(CaloriesFilterTextBox.Text, out int c) ? c : int.MaxValue;

            var filteredRecipes = recipeNames
                .Where((r, i) => ingredients[i].Any(ing => ing.ToLower().Contains(ingredientFilter)) &&
                                 foodGroups[i].Any(fg => fg == foodGroupFilter || string.IsNullOrEmpty(foodGroupFilter)) &&
                                 calories[i].Sum() <= maxCalories)
                .ToList();

            FilteredRecipesListBox.Items.Clear();
            foreach (var recipe in filteredRecipes)
            {
                FilteredRecipesListBox.Items.Add(recipe);
            }
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            create Create = new create();
            Create.Show();
            this.Close();
        }
    }
}
