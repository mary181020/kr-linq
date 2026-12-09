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