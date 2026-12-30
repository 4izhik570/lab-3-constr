using Hospital.BLL;

namespace Hospital.PL;

public partial class Form1 : Form
{
    // Обращаемся ТОЛЬКО к сервису из BLL
    private readonly PatientService _service = new PatientService();

    public Form1()
    {
        InitializeComponent();
        LoadPatients();
    }

    private void LoadPatients()
    {
        dgvPatients.DataSource = _service.GetAllPatients();
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        var editForm = new PatientEditForm(_service, new PatientDto(), true);
        if (editForm.ShowDialog() == DialogResult.OK)
        {
            LoadPatients();
        }
    }

    private void btnEdit_Click(object sender, EventArgs e)
    {
        if (dgvPatients.CurrentRow?.DataBoundItem is PatientDto selectedPatient)
        {
            // Создаём копию, чтобы не менять объект в таблице до сохранения
           var dtoCopy = new PatientDto
           {
               Snils = selectedPatient.Snils,
               Fio = selectedPatient.Fio,
               Pol = selectedPatient.Pol,
               Birthdate = selectedPatient.Birthdate,
               StreetId = selectedPatient.StreetId,
               StreetName = selectedPatient.StreetName,
               Workplace = selectedPatient.Workplace,
               Polis = selectedPatient.Polis,
               CardNum = selectedPatient.CardNum,
               FlatNum = selectedPatient.FlatNum,
               HouseNum = selectedPatient.HouseNum
           };

            var editForm = new PatientEditForm(_service, dtoCopy, false);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadPatients();
            }
        }
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (dgvPatients.CurrentRow?.DataBoundItem is PatientDto selectedPatient)
        {
            if (MessageBox.Show($"Удалить пациента {selectedPatient.Fio}?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _service.DeletePatient(selectedPatient.Snils);
                LoadPatients();
            }
        }
    }
}
