using PartnerSystem.Entities;
using PartnerSystem.Services;
using System;
using System.Linq;
using System.Windows.Forms;

namespace PartnerSystem.Forms
{
    public partial class SalesHistoryForm : Form
    {
        private readonly int _partnerId;
        private readonly string _partnerName;
        private PartnerProduct _selectedSale;

        public SalesHistoryForm(int partnerId, string partnerName)
        {
            _partnerId = partnerId;
            _partnerName = partnerName;
            InitializeComponent();
            LoadHistory();

            btnBack.Click += BtnBack_Click;
            btnAddSale.Click += BtnAddSale_Click;
            btnDeleteSale.Click += BtnDeleteSale_Click;
            dgvHistory.SelectionChanged += DgvHistory_SelectionChanged;
        }

        private void LoadHistory()
        {
            try
            {
                var partner = DatabaseHelper.GetPartnerById(_partnerId);
                lblPartnerName.Text = $"Партнер: {_partnerName} | Скидка: {partner.Discount} | Объём: {partner.TotalSalesVolume:N2} ₽";

                var history = DatabaseHelper.GetSalesHistoryByPartner(_partnerId);

                var displayData = history.Select(sale => new
                {
                    sale.Id,
                    Продукция = sale.ProductName,
                    Количество = sale.Quantity,
                    Дата_продажи = sale.SaleDate.ToString("dd.MM.yyyy"),
                    Сумма = CalculateSaleAmount(sale.ProductId, sale.Quantity)
                }).ToList();

                dgvHistory.DataSource = null;
                dgvHistory.DataSource = displayData;

                if (dgvHistory.Columns["Id"] != null)
                    dgvHistory.Columns["Id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки истории: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private decimal CalculateSaleAmount(int productId, int quantity)
        {
            var product = DatabaseHelper.QuerySingle<Entities.Product>(
                "SELECT Id, ProductType, Name, Article, MinPrice FROM Products WHERE Id = @p1",
                r => new Entities.Product
                {
                    Id = r.GetInt32(0),
                    Name = r.GetString(2),
                    MinPrice = r.GetDecimal(4)
                }, productId);

            return product != null ? product.MinPrice * quantity : 0;
        }

        private void DgvHistory_SelectionChanged(object sender, EventArgs e)
        {
            btnDeleteSale.Enabled = dgvHistory.CurrentRow != null;

            if (dgvHistory.CurrentRow?.DataBoundItem != null)
            {
                _selectedSale = new PartnerProduct
                {
                    Id = Convert.ToInt32(((dynamic)dgvHistory.CurrentRow.DataBoundItem).Id)
                };
            }
            else
            {
                _selectedSale = null;
            }
        }

        private void BtnAddSale_Click(object sender, EventArgs e)
        {
            var form = new SaleAddForm(_partnerId);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadHistory();
            }
        }

        private void BtnDeleteSale_Click(object sender, EventArgs e)
        {
            if (_selectedSale == null || dgvHistory.CurrentRow == null)
            {
                MessageBox.Show("Выберите продажу для удаления",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var productName = ((dynamic)dgvHistory.CurrentRow.DataBoundItem).Продукция;
            var quantity = ((dynamic)dgvHistory.CurrentRow.DataBoundItem).Количество;
            var date = ((dynamic)dgvHistory.CurrentRow.DataBoundItem).Дата_продажи;

            var result = MessageBox.Show(
                $"Вы действительно хотите удалить продажу?\n\n" +
                $"Продукция: {productName}\n" +
                $"Количество: {quantity}\n" +
                $"Дата: {date}\n\n" +
                $"Это действие нельзя отменить!",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    DatabaseHelper.DeleteSale(_selectedSale.Id);

                    MessageBox.Show("Продажа успешно удалена",
                        "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadHistory();
                    btnDeleteSale.Enabled = false;
                    _selectedSale = null;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}