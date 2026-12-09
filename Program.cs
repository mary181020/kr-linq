using System;
using System.Collections.Generic;
using System.Linq;
using kr3linq;

Console.OutputEncoding = System.Text.Encoding.UTF8;
using var db = new ClinicContext();
string specialty = "терапевт";

var doctors = DoctorSpeciality(db, specialty);
foreach (var item in doctors)
{
    Console.WriteLine(item);
}
List<string> DoctorSpeciality (ClinicContext db, string specialty)
{
    return db.Doctors
        .Where(d => d.Specialty == specialty)
        .Select(d => new
        {
            d.Name,
            PatientCount = db.Appointments
                .Where(a => a.DoctorId == d.Id)
                .Select(a => a.PatientId)
                .Distinct()
                .Count()
        })
        .OrderBy(x => x.PatientCount)
        .ThenBy(x => x.Name)
        .Select(x => $"{x.Name} - {x.PatientCount} пацієнтів")
        .ToList();
}
static Dictionary<string, int> BirthPatient(ClinicContext db, short minBirthYear)
{
    var items = db.Patients
        .Where(p => p.BirthYear > minBirthYear)
        .Select(p => new
        {
            p.Name,
            p.BirthYear,
            Count = db.Appointments.Count(a => a.PatientId == p.Id)
        })
        .ToList();

    return items
        .GroupBy(x => $"{x.Name} ({x.BirthYear})")
        .ToDictionary(g => g.Key, g => g.Sum(x => x.Count));
}


short minBirthYear = 1996;

Dictionary<string, int> patientsVisits = BirthPatient(db, minBirthYear);
foreach (var pair in patientsVisits)
{
    Console.WriteLine($"{pair.Key}: {pair.Value} візит(ів)");
}
static List<string> GetDoctorsCostStats(ClinicContext db)
{
    var stats = db.Doctors
        .Select(d => new
        {
            d.Name,
            PaidCosts = db.Appointments
                .Where(a => a.DoctorId == d.Id && a.Cost != null)
                .Select(a => a.Cost!.Value)
                .ToList()
        })
        .ToList();

    return stats.Select(x => x.PaidCosts.Count > 0
        ? $"{x.Name} | сума: {x.PaidCosts.Sum()} | сер: {x.PaidCosts.Average():F2} | мін: {x.PaidCosts.Min()} | макс: {x.PaidCosts.Max()}"
        : $"{x.Name} | оплачених прийомів немає")
        .ToList();
}

var result = GetDoctorsCostStats(db);
foreach (var line in result)
{
    Console.WriteLine(line);
}

static List<string> AllPeople(ClinicContext db)
{
    var allNames = db.Doctors
        .Select(d => d.Name)
        .Union(db.Patients.Select(p => p.Name))
        .ToList();

    return allNames
        .Select(fullName => new
        {
            FullName = fullName,
            Parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries)
        })
        .OrderBy(x => x.Parts.Length > 0 ? x.Parts[0] : "")
        .ThenBy(x => x.Parts.Length > 1 ? x.Parts[1] : "")
        .ThenBy(x => x.Parts.Length > 2 ? x.Parts[2] : "")
        .Select(x => x.FullName)
        .ToList();
}
var allPeople = AllPeople(db);
Console.WriteLine("лікарі та пацієнти за алфавітом:");
foreach (var person in allPeople)
{
    Console.WriteLine(" - " + person);
}

static List<string> PatientsVisits(ClinicContext db)
{
    var data = db.Patients
        .Select(p => new
        {
            p.Name,
            p.BirthYear,
            Dates = db.Appointments
                .Where(a => a.PatientId == p.Id) 
                .Select(a => a.AppointmentDate)
                .ToList()
        })
        .ToList();

    return data.Select(x => x.Dates.Count > 0
        ? $"{x.Name} ({x.BirthYear}) | перший: {x.Dates.Min():yyyy-MM-dd HH:mm} | останній: {x.Dates.Max():yyyy-MM-dd HH:mm}"
        : $"{x.Name} ({x.BirthYear}) | візитів немає")
        .ToList();
}

var patientVisits = PatientsVisits(db);
foreach (var patient in patientVisits)
{
    Console.WriteLine(patient);
}

// Статистика по місяцях
static List<string> mouthlystats (ClinicContext db)
{
    var appointments = db.Appointments
        .Select(a => new
        {
            a.AppointmentDate,
            a.Cost
        })
        .ToList();

    return appointments
        .GroupBy(a => new { a.AppointmentDate.Year, a.AppointmentDate.Month })
        .Select(g => new
        {
            g.Key.Year,
            g.Key.Month,
            AppointmentsCount = g.Count(),
            TotalCost = g.Sum(x => x.Cost ?? 0m)
        })
        .OrderByDescending(x => x.TotalCost)
        .ThenByDescending(x => x.Year)
        .ThenByDescending(x => x.Month)
        .Select(x => $"{x.Year}-{x.Month:D2} | прийомів: {x.AppointmentsCount} | сума: {x.TotalCost}")
        .ToList();
}

static List<string> GetPatientsBySpecialtyCombo(
    ClinicContext db,
    string therapistSpecialty = "терапевт",
    string surgeonSpecialty = "хірург",
    string ophthalmologistSpecialty = "офтальмолог")
{
    var visitedSpecialties =
        from a in db.Appointments
        join d in db.Doctors on a.DoctorId equals d.Id
        select new
        {
            a.PatientId,
            d.Specialty
        };

    var matchingPatientIds = db.Patients
        .Select(p => p.Id)
        .Where(pid =>
            visitedSpecialties.Any(v => v.PatientId == pid && v.Specialty == therapistSpecialty) &&
            visitedSpecialties.Any(v => v.PatientId == pid && v.Specialty == surgeonSpecialty) &&
            !visitedSpecialties.Any(v => v.PatientId == pid && v.Specialty == ophthalmologistSpecialty))
        .ToList();

    return db.Patients
        .Where(p => matchingPatientIds.Contains(p.Id))
        .OrderBy(p => p.Name)
        .ThenBy(p => p.BirthYear)
        .Select(p => $"{p.Name} ({p.BirthYear})")
        .ToList();
}

var comboPatients = GetPatientsBySpecialtyCombo(db);
Console.WriteLine("Пацієнти (терапевт + хірург, але не офтальмолог):");
foreach (var p in comboPatients)
{
    Console.WriteLine(" - " + p);
}