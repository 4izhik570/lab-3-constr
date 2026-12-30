using Hospital.BLL;
using Hospital.DAL.Models;

namespace Hospital.PL;

public partial class PatientEditForm : Form
{
    private readonly PatientService _service;
    private readonly PatientDto _dto;
    private readonly bool _isNew;

    public PatientEditForm(PatientService service, PatientDto dto, bool isNew)
    {
        InitializeComponent();
        _service = service;
        _dto = dto;
        _isNew = isNew;

        // Загружаем улицы через сервис
        cmbStreet.DataSource = _service.GetAllStreets();
        cmbStreet.DisplayMember = "Name";
        cmbStreet.ValueMember = "Id";

        txtSnils.Enabled = isNew;

        // Заполняем поля из DTO
        txtSnils.Text = _dto.Snils;
        txtFio.Text = _dto.Fio;
        txtPol.Text = _dto.Pol;
        txtHouse.Text = _dto.HouseNum;
        txtWorkplace.Text = _dto.Workplace;
        txtCard.Text = _dto.CardNum;
        txtFlat.Text = _dto.FlatNum;
        txtPolis.Text = _dto.Polis?.ToString();

        if (_dto.Birthdate.HasValue)
            dtpBirth.Value = _dto.Birthdate.Value.ToDateTime(TimeOnly.MinValue);

        if (_dto.StreetId.HasValue)
            cmbStreet.SelectedValue = _dto.StreetId.Value;
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtSnils.Text) || string.IsNullOrWhiteSpace(txtFio.Text))
        {
            MessageBox.Show("Заполните СНИЛС и ФИО!");
            return;
        }

        // Заполняем DTO из полей формы
        _dto.Snils = txtSnils.Text.Trim();
        _dto.Fio = txtFio.Text.Trim();
        _dto.Pol = txtPol.Text.Trim();
        _dto.HouseNum = txtHouse.Text.Trim();
        _dto.Birthdate = DateOnly.FromDateTime(dtpBirth.Value);
        _dto.StreetId = cmbStreet.SelectedValue as int?;
        _dto.FlatNum = txtFlat.Text.Trim();
        _dto.CardNum = txtCard.Text.Trim();
        _dto.Workplace = txtWorkplace.Text.Trim();
        _dto.Polis = long.TryParse(txtPolis.Text.Trim(), out var polis) ? polis : null;

        try
        {
            if (_isNew)
                _service.AddPatient(_dto);
            else
                _service.UpdatePatient(_dto);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }
}
