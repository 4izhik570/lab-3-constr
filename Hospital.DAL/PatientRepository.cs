using Microsoft.EntityFrameworkCore;
using Hospital.DAL.Models;

namespace Hospital.DAL;

public class PatientRepository : IPatientRepository
{
    public List<Patient> GetAll()
    {
        using var db = new HospitalContext();
        return db.Patients.Include(p => p.Street).ToList();
    }
    public List<Street> GetAllStreets()
    {
        using var db = new HospitalContext();
        return db.Streets.OrderBy(s => s.Name).ToList();
    }
    public Patient? GetBySnils(string snils)
    {
        using var db = new HospitalContext();
        return db.Patients.AsNoTracking().FirstOrDefault(p => p.Snils == snils);
    }

    public void Add(Patient patient)
    {
        using var db = new HospitalContext();
        db.Patients.Add(patient);
        db.SaveChanges();
    }

    public void Update(Patient patient)
    {
        using var db = new HospitalContext();
        var existing = db.Patients.Find(patient.Snils);
        if (existing == null) return;

        existing.Fio = patient.Fio;
        existing.Pol = patient.Pol;
        existing.Birthdate = patient.Birthdate;
        existing.Streetid = patient.Streetid;
        existing.Workplace = patient.Workplace;
        existing.Polis = patient.Polis;
        existing.CardNum = patient.CardNum;
        existing.FlatNum = patient.FlatNum;
        existing.HouseNum = patient.HouseNum;

        db.SaveChanges();
    }

    public void Delete(string snils)
    {
        using var db = new HospitalContext();
        var entity = db.Patients.Find(snils);
        if (entity != null)
        {
            db.Patients.Remove(entity);
            db.SaveChanges();
        }
    }
}
