using Hospital.DAL;
using Hospital.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.BLL
{
    public class PatientService
    {
        private readonly IPatientRepository _repository = new PatientRepository();

        public List<PatientDto> GetAllPatients()
        {
            return _repository.GetAll().Select(p => new PatientDto
            {
                Snils = p.Snils,
                Fio = p.Fio,
                Pol = p.Pol,
                Birthdate = p.Birthdate,
                StreetId = p.Streetid,
                StreetName = p.Street?.Name,
                Workplace = p.Workplace,
                Polis = p.Polis,
                CardNum = p.CardNum,
                FlatNum = p.FlatNum,
                HouseNum = p.HouseNum
            }).ToList();
        }
        public List<StreetDto> GetAllStreets()
        {
            return _repository.GetAllStreets()
                .Select(s => new StreetDto
                {
                    Id = s.Id,
                    Name = s.Name
                }).ToList();
        }
        public void AddPatient(PatientDto dto)
        {
            // 1. Вызов бизнес-функции проверки СНИЛС
            if (!SnilsValidator.IsValid(dto.Snils, out string error))
                throw new ArgumentException(error);

            // 2. Бизнес-правило: проверка уникальности
            if (_repository.GetBySnils(dto.Snils) != null)
                throw new InvalidOperationException("Пациент с таким СНИЛС уже зарегистрирован.");

            // 3. Маппинг DTO -> Entity и сохранение через DAL
            var entity = new Patient
            {
                Snils = dto.Snils,
                Fio = dto.Fio,
                Pol = dto.Pol,
                Birthdate = dto.Birthdate,
                Streetid = dto.StreetId,
                Workplace = dto.Workplace,
                Polis = dto.Polis,
                CardNum = dto.CardNum,
                FlatNum = dto.FlatNum,
                HouseNum = dto.HouseNum
            };

            _repository.Add(entity);
        }

        public void UpdatePatient(PatientDto dto)
        {
            var entity = _repository.GetBySnils(dto.Snils)
                ?? throw new KeyNotFoundException("Пациент не найден.");

            entity.Fio = dto.Fio;
            entity.Pol = dto.Pol;
            entity.Birthdate = dto.Birthdate;
            entity.Streetid = dto.StreetId;
            entity.Workplace = dto.Workplace;
            entity.Polis = dto.Polis;
            entity.CardNum = dto.CardNum;
            entity.FlatNum = dto.FlatNum;
            entity.HouseNum = dto.HouseNum;

            _repository.Update(entity);
        }

        public void DeletePatient(string snils) => _repository.Delete(snils);
    }
}
