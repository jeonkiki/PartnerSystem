using PartnerSystem.Entities;
using PartnerSystem.Services;
using System;
using System.Linq;
using System.Windows.Forms;

namespace PartnerSystem.Forms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            LoadPartners();

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnHistory.Click += BtnHistory_Click;
            btnDelete.Click += BtnDelete_Click;
            dgvPartners.DoubleClick += (s, e) => BtnEdit_Click(s, e);
        }

        private void LoadPartners()
        {
            try
            {
                var partners = DatabaseHelper.GetAllPartners();
                dgvPartners.DataSource = partners.Select(p => new
                {
                    p.Id,
                    Наименование = p.Name,
                    Тип = p.PartnerType,
                    Директор = p.Director,
                    Телефон = p.Phone,
                    Рейтинг = p.Rating,
                    Скидка = p.Discount
                }).ToList();

                // Скрыть ID из отображения
                if (dgvPartners.Columns["Id"] != null)
                    dgvPartners.Columns["Id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            var form = new PartnerEditForm();
            if (form.ShowDialog() == DialogResult.OK)
                LoadPartners();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvPartners.CurrentRow?.DataBoundItem == null) return;

            var id = Convert.ToInt32(((dynamic)dgvPartners.CurrentRow.DataBoundItem).Id);
            var form = new PartnerEditForm(id);
            if (form.ShowDialog() == DialogResult.OK)
                LoadPartners();
        }

        private void BtnHistory_Click(object sender, EventArgs e)
        {
            if (dgvPartners.CurrentRow?.DataBoundItem == null)
            {
                MessageBox.Show("Выберите партнера для просмотра истории",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var id = Convert.ToInt32(((dynamic)dgvPartners.CurrentRow.DataBoundItem).Id);
            var name = ((dynamic)dgvPartners.CurrentRow.DataBoundItem).Наименование;
            var form = new SalesHistoryForm(id, name);
            form.ShowDialog();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPartners.CurrentRow?.DataBoundItem == null) return;

            var id = Convert.ToInt32(((dynamic)dgvPartners.CurrentRow.DataBoundItem).Id);
            var name = ((dynamic)dgvPartners.CurrentRow.DataBoundItem).Наименование;

            var result = MessageBox.Show($"Удалить партнера \"{name}\"?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    DatabaseHelper.DeletePartner(id);
                    LoadPartners();
                    MessageBox.Show("Партнер удален", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}