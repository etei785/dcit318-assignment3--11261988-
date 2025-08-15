using System;
using System.Collections.Generic;
using System.Linq;

namespace Assignment3
{
    public class HealthSystemApp
    {
        private Repository<Patient> _patientRepo = new Repository<Patient>();
        private Repository<Prescription> _prescriptionRepo = new Repository<Prescription>();
        private Dictionary<int, List<Prescription>> _prescriptionMap = new Dictionary<int, List<Prescription>>();

        // Seed sample data
        public void SeedData()
        {
            // Add patients
            _patientRepo.Add(new Patient(1, "Alice", 30, "Female"));
            _patientRepo.Add(new Patient(2, "Bob", 45, "Male"));
            _patientRepo.Add(new Patient(3, "Charlie", 28, "Male"));

            // Add prescriptions
            _prescriptionRepo.Add(new Prescription(1, 1, "Paracetamol", DateTime.Now.AddDays(-3)));
            _prescriptionRepo.Add(new Prescription(2, 1, "Amoxicillin", DateTime.Now.AddDays(-2)));
            _prescriptionRepo.Add(new Prescription(3, 2, "Ibuprofen", DateTime.Now.AddDays(-1)));
            _prescriptionRepo.Add(new Prescription(4, 3, "Cetirizine", DateTime.Now));
            _prescriptionRepo.Add(new Prescription(5, 3, "Vitamin D", DateTime.Now));
        }

        // Build dictionary mapping patientId → prescriptions
        public void BuildPrescriptionMap()
        {
            _prescriptionMap = _prescriptionRepo.GetAll()
                .GroupBy(p => p.PatientId)
                .ToDictionary(g => g.Key, g => g.ToList());
        }

        // Print all patients
        public void PrintAllPatients()
        {
            Console.WriteLine("--- Patients ---");
            foreach (var patient in _patientRepo.GetAll())
            {
                Console.WriteLine($"ID: {patient.Id}, Name: {patient.Name}, Age: {patient.Age}, Gender: {patient.Gender}");
            }
        }

        // Print prescriptions for a specific patient
        public void PrintPrescriptionsForPatient(int patientId)
        {
            Console.WriteLine($"\n--- Prescriptions for Patient ID {patientId} ---");
            if (_prescriptionMap.ContainsKey(patientId))
            {
                foreach (var pres in _prescriptionMap[patientId])
                {
                    Console.WriteLine($"ID: {pres.Id}, Medication: {pres.MedicationName}, Date Issued: {pres.DateIssued.ToShortDateString()}");
                }
            }
            else
            {
                Console.WriteLine("No prescriptions found.");
            }
        }
    }
}
