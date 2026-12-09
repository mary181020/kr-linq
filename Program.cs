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
        .Select(x => $"{x.Name} — пацієнтів: {x.PatientCount}")
        .ToList();
}

