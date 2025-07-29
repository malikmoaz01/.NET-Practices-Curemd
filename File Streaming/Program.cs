//using System;
//using System.Collections.Generic;
//using System.IO;

//public class Patient
//{
//    public int Id { get; set; }
//    public string Name { get; set; }
//    public DateTime DateOfBirth { get; set; }
//    public string Gender { get; set; }
//    public string ContactNumber { get; set; }
//    public string Address { get; set; }

//    public override string ToString()
//    {
//        return $"{Id}, {Name}, {DateOfBirth.ToShortDateString()}, {Gender}, {ContactNumber}, {Address}";
//    }
//}

//public class PatientManager
//{
//    private List<Patient> patients = new List<Patient>();

//    public void AddPatientRecord(Patient record)
//    {
//        patients.Add(record);
//    }

//    public List<Patient> GetAllPatients()
//    {
//        return patients;
//    }


//    public void updatePatientRecord(Patient record)
//    {

//    }
//    public void SavePatientsToFile(string filePath)
//    {
//        using (StreamWriter writer = new StreamWriter(filePath))
//        {
//            foreach (var patient in patients)
//            {
//                writer.WriteLine(patient.ToString());
//            }
//        }
//        //writer.Close();
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        PatientManager manager = new PatientManager();

//        Console.WriteLine("Enter Patient Details:");

//        Console.Write("ID: ");
//        int id = int.Parse(Console.ReadLine());

//        Console.Write("Name: ");
//        string name = Console.ReadLine();

//        Console.Write("Date of Birth (yyyy-mm-dd): ");
//        DateTime dob = DateTime.Parse(Console.ReadLine());

//        Console.Write("Gender: ");
//        string gender = Console.ReadLine();

//        Console.Write("Contact Number: ");
//        string contact = Console.ReadLine();

//        Console.Write("Address: ");
//        string address = Console.ReadLine();

//        Patient patient = new Patient
//        {
//            Id = id,
//            Name = name,
//            DateOfBirth = dob,
//            Gender = gender,
//            ContactNumber = contact,
//            Address = address
//        };


//        manager.AddPatientRecord(patient);

//        string filePath = "patients.txt";
//        manager.SavePatientsToFile(filePath);

//        Console.WriteLine("\nPatient record saved successfully to 'patients.txt'.");
//    }
//}
using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    public static void Main()
    {
        string filepath = "file.txt";
        string[] lines = { "I am learning c sharp in bootcamp.",
        "This is for File Handling ." };
        File.WriteAllLines(filepath, lines);
        Console.WriteLine("Lines Written Successfully\n");

        string[] readines = File.ReadAllLines(filepath);
        Console.WriteLine("Reading File\n");

        foreach (string rl in readines)
        {
            Console.WriteLine(rl);
        }

    }
}
