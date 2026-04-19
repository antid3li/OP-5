using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace InternetShop
{
    public partial class Form1 : Form
    {
        private IRepository<Product> productRepository;
        private DataGridView dgvProducts;
        private TextBox txtName, txtPrice, txtStock;
        private Button btnAdd, btnUpdate, btnDelete;
        private int selectedProductId = -1;

        public Form1()
        {
            InitializeComponent();
            productRepository = new Repository<Product>("products.json");
            SetupUI();

            if (productRepository.GetAll().Count == 0)
            {
                productRepository.Add(new Product(1, "Ноутбук", 25000, 5));
                productRepository.Add(new Product(2, "Миша", 800, 10));
                productRepository.Add(new Product(3, "Клавіатура", 1200, 7));
            }

            RefreshGrid();
        }

        private void SetupUI()
        {
            this.Text = "Адміністрування магазину";
            this.Width = 650;
            this.Height = 500;

            dgvProducts = new DataGridView
            {
                Location = new Point(20, 20),
                Size = new Size(590, 200),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };
            
            dgvProducts.Columns.Add("Id", "Id");
            dgvProducts.Columns.Add("Name", "Name");
            dgvProducts.Columns.Add("Price", "Price");
            dgvProducts.Columns.Add("StockQty", "StockQty");
            
            dgvProducts.SelectionChanged += DgvProducts_SelectionChanged;

            this.Controls.Add(dgvProducts);

            Label lblName = new Label { Text = "Назва:", Location = new Point(20, 240), AutoSize = true };
            txtName = new TextBox { Location = new Point(100, 240), Width = 200 };

            Label lblPrice = new Label { Text = "Ціна:", Location = new Point(20, 275), AutoSize = true };
            txtPrice = new TextBox { Location = new Point(100, 275), Width = 100 };

            Label lblStock = new Label { Text = "Кількість:", Location = new Point(20, 310), AutoSize = true };
            txtStock = new TextBox { Location = new Point(100, 310), Width = 100 };

            this.Controls.AddRange(new Control[] { lblName, txtName, lblPrice, txtPrice, lblStock, txtStock });

            btnAdd = new Button { Text = "Додати", Location = new Point(20, 360), Width = 100 };
            btnAdd.Click += BtnAdd_Click;

            btnUpdate = new Button { Text = "Оновити", Location = new Point(130, 360), Width = 100 };
            btnUpdate.Click += BtnUpdate_Click;

            btnDelete = new Button { Text = "Видалити", Location = new Point(240, 360), Width = 100 };
            btnDelete.Click += BtnDelete_Click;

            this.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete });
        }

        private void RefreshGrid()
        {
            dgvProducts.Rows.Clear();
            var products = productRepository.GetAll();
            foreach (var product in products)
            {
                dgvProducts.Rows.Add(product.Id, product.Name, product.Price, product.StockQty);
            }
        }

        private void DgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count > 0)
            {
                selectedProductId = Convert.ToInt32(dgvProducts.SelectedRows[0].Cells["Id"].Value);
                var product = productRepository.GetById(selectedProductId);
                if (product != null)
                {
                    txtName.Text = product.Name;
                    txtPrice.Text = product.Price.ToString();
                    txtStock.Text = product.StockQty.ToString();
                }
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || !decimal.TryParse(txtPrice.Text, out decimal price) || !int.TryParse(txtStock.Text, out int stock))
            {
                MessageBox.Show("Будь ласка, введіть коректні дані.", "Помилка");
                return;
            }

            int newId = productRepository.GetAll().Count > 0 ? productRepository.GetAll().Max(p => p.Id) + 1 : 1;
            Product newProduct = new Product(newId, txtName.Text, price, stock);
            productRepository.Add(newProduct);

            RefreshGrid();

            txtName.Text = "";
            txtPrice.Text = "";
            txtStock.Text = "";

            MessageBox.Show($"Об'єкт '{newProduct.Name}' успішно створено!", "Створення об'єкта");
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedProductId == -1) return;

            if (string.IsNullOrWhiteSpace(txtName.Text) || !decimal.TryParse(txtPrice.Text, out decimal price) || !int.TryParse(txtStock.Text, out int stock))
            {
                MessageBox.Show("Будь ласка, введіть коректні дані.", "Помилка");
                return;
            }

            var product = productRepository.GetById(selectedProductId);
            if (product != null)
            {
                product.Name = txtName.Text;
                product.Price = price;
                product.StockQty = stock;

                productRepository.SaveData();

                RefreshGrid();
                MessageBox.Show("Товар успішно оновлено!", "Оновлення");
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedProductId == -1) return;

            var product = productRepository.GetById(selectedProductId);
            if (product != null)
            {
                productRepository.Remove(product);
                RefreshGrid();

                txtName.Text = "";
                txtPrice.Text = "";
                txtStock.Text = "";
                selectedProductId = -1;

                MessageBox.Show("Товар успішно видалено!", "Видалення");
            }
        }
    }
}