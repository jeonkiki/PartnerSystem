using PartnerSystem.Entities;
using PartnerSystem.Services;
using System;
using System.Linq;
using System.Windows.Forms;

namespace PartnerSystem.Forms
{
    public partial class SaleAddForm : Form
    {
        private readonly int _partnerId;
        private Product _selectedProduct;

        public SaleAddForm(int partnerId)
        {
            _partnerId = partnerId;
            InitializeComponent();
            InitializeForm();
        }

        private void InitializeForm()
        {
            // Загружаем список продукции
            var products = DatabaseHelper.GetAllProducts();
            cmbProduct.DataSource = products;
            cmbProduct.DisplayMember = "Name";
            cmbProduct.ValueMember = "Id";

            // События
            cmbProduct.SelectedIndexChanged += CmbProduct_SelectedIndexChanged;
            nudQuantity.ValueChanged += RecalculateTotal;
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;

            // Инициализируем первую продукцию
            if (products.Any())
            {
                _selectedProduct = products.First();
                UpdatePriceLabels();
            }
        }

        private void CmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedValue is int productId)
            {
                _selectedProduct = DatabaseHelper.QuerySingle<Product>(
                    "SELECT Id, ProductType, Name, Article, MinPrice FROM Products WHERE Id = @p1",
                    r => new Product
                    {
                        Id = r.GetInt32(0),
                        Name = r.GetString(2),
                        MinPrice = r.GetDecimal(4)
                    }, productId);
                UpdatePriceLabels();
            }
        }

        private void UpdatePriceLabels()
        {
            if (_selectedProduct != null)
            {
                lblPrice.Text = $"Цена за ед.: {_selectedProduct.MinPrice:N2} ₽";
                RecalculateTotal(null, null);
            }
        }

        private void RecalculateTotal(object sender, EventArgs e)
        {
            if (_selectedProduct != null)
            {
                decimal total = _selectedProduct.MinPrice * (int)nudQuantity.Value;
                lblTotal.Text = $"Итого: {total:N2} ₽";
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Валидация
            if (_selectedProduct == null)
            {
                MessageBox.Show("Выберите продукцию", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (nudQuantity.Value <= 0)
            {
                MessageBox.Show("Количество должно быть больше 0", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Добавляем продажу в БД
                var sale = new PartnerProduct
                {
                    PartnerId = _partnerId,
                    ProductId = _selectedProduct.Id,
                    Quantity = (int)nudQuantity.Value,
                    SaleDate = dtpDate.Value
                };

                DatabaseHelper.AddSale(sale);

                // Показываем новую скидку партнера
                var partner = DatabaseHelper.GetPartnerById(_partnerId);
                MessageBox.Show(
                    $"Продажа добавлена!\n\n" +
                    $"Общий объём продаж: {partner.TotalSalesVolume:N2} ₽\n" +
                    $"Текущая скидка партнера: {partner.Discount}",
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}