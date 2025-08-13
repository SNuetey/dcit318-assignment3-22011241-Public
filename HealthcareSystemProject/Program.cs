using System;
using HealthcareSystem.App;

namespace HealthcareSystem
{
    class Program
    {
        static void Main()
        {
            var app = new HealthSystemApp();

            app.SeedData();
            app.BuildPrescriptionMap();

            app.PrintAllPatients();

            // Show prescriptions for patient with ID 3
            app.PrintPrescriptionsForPatient(3);
        }
    }
}
