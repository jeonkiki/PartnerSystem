using PartnerSystem.Entities;
using PartnerSystem.Services;
using System;
using System.Linq;
using System.Windows.Forms;

namespace PartnerSystem.Forms
{
    public partial class PartnerEditForm : Form
    {
        private readonly int? _partnerId;

        public PartnerEditForm(int? partnerId = null)
        {
            _partnerId = partnerId;
            InitializeComponent();
            InitializeForm();
        }

        private void InitializeForm()
        {
            lblTitle.Text = _partnerId.HasValue ? "Редактирование партнера" : "Добавление партнера";

            // Заполняем типы партнеров (уникальные из БД + стандартные)
            var types = DatabaseHelper.GetPartnerTypes();
            var defaultTypes = new[] { "ООО", "ЗАО", "ОАО", "ПАО", "ИП" };
            cmbType.Items.AddRange(defaultTypes.Except(types).Concat(types).Distinct().ToArray());

            // Подписки
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;

            // Загрузка данных при редактировании
            if (_partnerId.HasValue)
                LoadPartnerData(_partnerId.Value);
        }

        private void LoadPartnerData(int id)
        {
            var partner = DatabaseHelper.GetPartnerById(id);
            if (partner == null) return;

            txtName.Text = partner.Name;
            cmbType.Text = partner.PartnerType;
            txtDirector.Text = partner.Director;
            txtEmail.Text = partner.Email;
            txtPhone.Text = partner.Phone;
            txtAddress.Text = partner.Address;
            txtInn.Text = partner.Inn;
            nudRating.Value = partner.Rating;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Валидация обязательных полей
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(cmbType.Text))
            {
                MessageBox.Show("Заполните обязательные поля: Наименование и Тип партнера",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Валидация рейтинга
            if (nudRating.Value < 0 || nudRating.Value > 10)
            {
                MessageBox.Show("Рейтинг должен быть от 0 до 10",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var partner = new Partner
                {
                    Id = _partnerId ?? 0,
                    PartnerType = cmbType.Text,
                    Name = txtName.Text,
                    Director = txtDirector.Text,
                    Email = txtEmail.Text,
                    Phone = txtPhone.Text,
                    Address = txtAddress.Text,
                    Inn = txtInn.Text,
                    Rating = (int)nudRating.Value
                };

                if (_partnerId.HasValue)
                    DatabaseHelper.UpdatePartner(partner);
                else
                    DatabaseHelper.AddPartner(partner);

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