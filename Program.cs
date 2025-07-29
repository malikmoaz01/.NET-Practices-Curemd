using System;
using System.Collections.Generic;
using System.IO;

public class Patient
{
    public int Id { get; set; }
    public string Name { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string Gender { get; set; }
    public string ContactNumber { get; set; }
    public string Address { get; set; }

    public override string ToString()
    {
        return $"{Id}, {Name}, {DateOfBirth.ToShortDateString()}, {Gender}, {ContactNumber}, {Address}";
    }
}

public class PatientManager
{
    private List<Patient> patients = new List<Patient>();

    public void AddPatientRecord(Patient record)
    {
        patients.Add(record);
    }

    public List<Patient> GetAllPatients()
    {
        return patients;
    }


    public void updatePatientRecord(Patient updatedRecord)
    {
        var existingPatient = patients.Find(p => p.Id == updatedRecord.Id);

        if (existingPatient != null)
        {
            existingPatient.Name = updatedRecord.Name;
            existingPatient.DateOfBirth = updatedRecord.DateOfBirth;
            existingPatient.Gender = updatedRecord.Gender;
            existingPatient.ContactNumber = updatedRecord.ContactNumber;
            existingPatient.Address = updatedRecord.Address;

            Console.WriteLine($"Patient with ID {updatedRecord.Id} has been updated.");
        }
        else
        {
            Console.WriteLine($"Patient with ID {updatedRecord.Id} not found.");
        }
    }
    public void DeletePatientRecord(Patient record)
    {
        if (record == null)
        {
            Console.WriteLine("Record is null.");
            return;
        }

        var existingPatient = patients.Find(p => p.Id == record.Id);
        if (existingPatient != null)
        {
            patients.Remove(existingPatient);
            Console.WriteLine($"Patient with ID {record.Id} has been removed.");
        }
        else
        {
            Console.WriteLine($"No patient found with ID {record.Id}.");
        }
    }

    public void SavePatientsToFile(string filePath)
    {
        using (StreamWriter writer = new StreamWriter(filePath))
        {
            foreach (var patient in patients)
            {
                writer.WriteLine(patient.ToString());
            }
        }
        //writer.Close();
    }
}

class Program
{
    static void Main()
    {
        PatientManager manager = new PatientManager();
        string filePath = "patients.txt";
        bool exit = false;

        while (!exit)
        {
            Console.WriteLine("\n--- Patient Management Menu ---");
            Console.WriteLine("1. Add Patient");
            Console.WriteLine("2. Update Patient");
            Console.WriteLine("3. Delete Patient");
            Console.WriteLine("4. View All Patients");
            Console.WriteLine("5. Exit");
            Console.Write("Choose an option (1-5): ");
            string input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    Console.WriteLine("\nEnter New Patient Details:");

                    Console.Write("ID: ");
                    int id = int.Parse(Console.ReadLine());

                    Console.Write("Name: ");
                    string name = Console.ReadLine();

                    Console.Write("Date of Birth (yyyy-mm-dd): ");
                    DateTime dob = DateTime.Parse(Console.ReadLine());

                    Console.Write("Gender: ");
                    string gender = Console.ReadLine();

                    Console.Write("Contact Number: ");
                    string contact = Console.ReadLine();

                    Console.Write("Address: ");
                    string address = Console.ReadLine();

                    Patient newPatient = new Patient
                    {
                        Id = id,
                        Name = name,
                        DateOfBirth = dob,
                        Gender = gender,
                        ContactNumber = contact,
                        Address = address
                    };

                    manager.AddPatientRecord(newPatient);
                    manager.SavePatientsToFile(filePath);
                    Console.WriteLine("Patient Added Successfully.");
                    break;

                case "2":
                    Console.WriteLine("\nEnter Updated Patient Details:");

                    Console.Write("ID: ");
                    int updateId = int.Parse(Console.ReadLine());

                    Console.Write("Updated Name: ");
                    string updatedName = Console.ReadLine();

                    Console.Write("Updated Date of Birth (yyyy-mm-dd): ");
                    DateTime updatedDob = DateTime.Parse(Console.ReadLine());

                    Console.Write("Updated Gender: ");
                    string updatedGender = Console.ReadLine();

                    Console.Write("Updated Contact Number: ");
                    string updatedContact = Console.ReadLine();

                    Console.Write("Updated Address: ");
                    string updatedAddress = Console.ReadLine();

                    Patient updatedPatient = new Patient
                    {
                        Id = updateId,
                        Name = updatedName,
                        DateOfBirth = updatedDob,
                        Gender = updatedGender,
                        ContactNumber = updatedContact,
                        Address = updatedAddress
                    };

                    manager.updatePatientRecord(updatedPatient);
                    manager.SavePatientsToFile(filePath);
                    break;

                case "3":
                    Console.Write("Enter the ID of the patient to delete: ");
                    int deleteId = int.Parse(Console.ReadLine());

                    Patient patientToDelete = new Patient { Id = deleteId };

                    manager.DeletePatientRecord(patientToDelete);
                    manager.SavePatientsToFile(filePath);
                    break;

                case "4":
                    var allPatients = manager.GetAllPatients();
                    if (allPatients.Count == 0)
                    {
                        Console.WriteLine("No patients found.");
                    }
                    else
                    {
                        Console.WriteLine("\n--- Patient Records ---");
                        foreach (var patient in allPatients)
                        {
                            Console.WriteLine(patient);
                        }
                    }
                    break;

                case "5":
                    exit = true;
                    Console.WriteLine("Exiting program.");
                    break;

                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }

}
