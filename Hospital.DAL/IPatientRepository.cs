using Hospital.DAL.Models;
namespace Hospital.DAL;

public interface IPatientRepository
{
    List<Patient> GetAll();
    List<Street> GetAllStreets();
    Patient? GetBySnils(string snils);
    void Add(Patient patient);
    void Update(Patient patient);
    void Delete(string snils);
}
