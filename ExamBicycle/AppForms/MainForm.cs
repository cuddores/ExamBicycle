using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ExamBicycle.AppForms;
using ExamBicycle.AppModels;
using ExamBicycle.CustomUserControl;

namespace ExamBicycle.AppForms
{
    public partial class MainForm : Form
    {
        // null, если пользователь вошёл как гость
        private Users_import _currentUser;

        public MainForm()
        {
            InitializeComponent();
        }

        public MainForm(Users_import user) : this()
        {
            _currentUser = user;
        }

        private void ShowProducts()
        {
            List<Products_import> products = Program.context.Products_import.OrderBy(p => p.Наименование_товара).ToList();

            foreach (Products_import prod in products)
            {
                CatalogFlowLayout.Controls.Add(new BikeUserControl(prod));
            }
        }

        private void ShowUserName()
        {
            fioLabel.Text = _currentUser.Фамилия + " " + _currentUser.Имя + " " + _currentUser.Отчество;
            fioLabel.Visible = true;
            fioLabel.BringToFront();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            List<Categories> categories = Program.context.Categories.ToList();
            categories.Insert(0, new Categories { id = 0, category_name = "Все категории" });

            FilterComboBox.DataSource = categories;
            FilterComboBox.DisplayMember = "category_name";
            FilterComboBox.ValueMember = "id";

            SortComboBox.Items.Add("Цена по возрастанию");
            SortComboBox.Items.Add("Цена по убыванию");

            if (_currentUser != null)
            {
                ShowUserName();
            }
            else
            {
                // гость может только просматривать каталог
                SeacrhTextBox.Enabled = false;
                FilterComboBox.Enabled = false;
                SortComboBox.Enabled = false;
                fioLabel.Visible = false;
            }

            ApplyFilters();
        }

        private void ApplyFilters()
        {
            string searchText = SeacrhTextBox.Text.Trim().ToLower();

            List<Products_import> products = Program.context.Products_import.ToList();

            // поиск по наименованию и назначению
            products = products.Where(p => p.Наименование_товара.ToLower().Contains(searchText)
                || p.Purpose.name.ToLower().Contains(searchText)).ToList();

            // категория
            if (FilterComboBox.Text != "" && FilterComboBox.Text != "Все категории")
            {
                products = products.Where(p => p.Categories.category_name == FilterComboBox.Text).ToList();
            }

            // сортировка по цене со скидкой, так как именно её видит пользователь
            if (SortComboBox.Text == "Цена по возрастанию")
                products = products.OrderBy(p => p.GetDiscountedPrice()).ToList();
            else if (SortComboBox.Text == "Цена по убыванию")
                products = products.OrderByDescending(p => p.GetDiscountedPrice()).ToList();
            else
                products = products.OrderBy(p => p.Наименование_товара).ToList();

            CatalogFlowLayout.Controls.Clear();

            foreach (Products_import prod in products)
            {
                CatalogFlowLayout.Controls.Add(new BikeUserControl(prod));
            }
        }

        private void SeacrhTextBox_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void FilterComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void SortComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }
    }
}
