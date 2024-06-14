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
using System.Windows.Shapes;

namespace PhehelloSemoko_ST10163295_PROG6221_FinalPOE
{
    /// <summary>
    /// Interaction logic for create.xaml
    /// </summary>
    public partial class create : Window
    {
        private List<string> recipeNames = new List<string>();
        private List<List<string>> ingred = new List<List<string>>();
        private List<List<string>> quantities = new List<List<string>>();
        private List<List<string>> foodgroup = new List<List<string>>();
        private List<List<int>> calories = new List<List<int>>();
        private List<List<string>> steps = new List<List<string>>();

        private void AddIngredient_Click(object sender, RoutedEventArgs e)
        {
            string ingredientName = Textbox2.Text;
            string quantity = Combobox1.Text;
            string foodGroup = Combobox2.Text;
            int calorieCount = int.Parse(Textbox4.Text);

            if (calorieCount > 300)
            {
                MessageBox.Show("Calories exceed 300!", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            Listbox1.Items.Add($"{ingredientName} - {quantity} - {foodGroup} - {calorieCount} calories");

            // Save to arrays
            ingred.Last().Add(ingredientName);
            quantities.Last().Add(quantity);
            foodgroup.Last().Add(foodGroup);
            calories.Last().Add(calorieCount);
        }

        private void SaveRecipe_Click(object sender, RoutedEventArgs e)
        {
            string recipeName = Textbox1.Text;
            List<string> stepList = Textbox3.Text.Split('\n').ToList();

            recipeNames.Add(recipeName);
            ingred.Add(new List<string>());
            quantities.Add(new List<string>());
            foodgroup.Add(new List<string>());
            calories.Add(new List<int>());
            steps.Add(stepList);

            MessageBox.Show("Recipe saved successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void OpenFilterWindow_Click(object sender, RoutedEventArgs e)
        {
            MainWindow MainWindow = new MainWindow(recipeNames, ingred, foodgroup, calories);
            MainWindow.Show();
        }
    }
}
