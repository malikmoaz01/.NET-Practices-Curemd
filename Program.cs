using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Globalization;

namespace PatientVisitManager
{
    // Enum for visit types
    public enum VisitType
    {
        Consultation,
        FollowUp,
        Emergency,
        CheckUp,
        Surgery
    }

    // Patient Visit class
    public class PatientVisit
    {
        public int Id { get; set; }
        public string PatientName { get; set; }
        public DateTime VisitDate { get; set; }
        public VisitType Type { get; set; }
        public string Description { get; set; }
        public string DoctorName { get; set; }

        public PatientVisit()
        {
            PatientName = "";
            Description = "";
            DoctorName = "";
        }

        public PatientVisit(int id, string patientName, DateTime visitDate, VisitType type, string description, string doctorName)
        {
            Id = id;
            PatientName = patientName;
            VisitDate = visitDate;
            Type = type;
            Description = description;
            DoctorName = doctorName;
        }

        public string ToCsvString()
        {
            return $"{Id},{PatientName},{VisitDate:yyyy-MM-dd},{Type},{Description},{DoctorName}";
        }

        public static PatientVisit FromCsvString(string csvLine)
        {
            var parts = csvLine.Split(',');
            if (parts.Length != 6) throw new FormatException("Invalid CSV format");

            return new PatientVisit
            {
                Id = int.Parse(parts[0]),
                PatientName = parts[1],
                VisitDate = DateTime.ParseExact(parts[2], "yyyy-MM-dd", CultureInfo.InvariantCulture),
                Type = Enum.Parse<VisitType>(parts[3]),
                Description = parts[4],
                DoctorName = parts[5]
            };
        }

        public override string ToString()
        {
            return $"ID: {Id} | Patient: {PatientName} | Date: {VisitDate:yyyy-MM-dd} | Type: {Type} | Doctor: {DoctorName}";
        }
    }

    // Command interface for undo/redo functionality
    public interface ICommand
    {
        void Execute();
        void Undo();
        string Description { get; }
    }

    // Add visit command
    public class AddVisitCommand : ICommand
    {
        private readonly VisitManager _manager;
        private readonly PatientVisit _visit;

        public string Description { get; private set; }

        public AddVisitCommand(VisitManager manager, PatientVisit visit)
        {
            _manager = manager;
            _visit = visit;
            Description = $"Add visit for {visit.PatientName}";
        }

        public void Execute()
        {
            _manager.AddVisitInternal(_visit);
        }

        public void Undo()
        {
            _manager.DeleteVisitInternal(_visit.Id);
        }
    }

    // Update visit command
    public class UpdateVisitCommand : ICommand
    {
        private readonly VisitManager _manager;
        private readonly PatientVisit _oldVisit;
        private readonly PatientVisit _newVisit;

        public string Description { get; private set; }

        public UpdateVisitCommand(VisitManager manager, PatientVisit oldVisit, PatientVisit newVisit)
        {
            _manager = manager;
            _oldVisit = new PatientVisit(oldVisit.Id, oldVisit.PatientName, oldVisit.VisitDate,
                                       oldVisit.Type, oldVisit.Description, oldVisit.DoctorName);
            _newVisit = newVisit;
            Description = $"Update visit for {newVisit.PatientName}";
        }

        public void Execute()
        {
            _manager.UpdateVisitInternal(_newVisit);
        }

        public void Undo()
        {
            _manager.UpdateVisitInternal(_oldVisit);
        }
    }

    // Delete visit command
    public class DeleteVisitCommand : ICommand
    {
        private readonly VisitManager _manager;
        private readonly PatientVisit _visit;

        public string Description { get; private set; }

        public DeleteVisitCommand(VisitManager manager, PatientVisit visit)
        {
            _manager = manager;
            _visit = new PatientVisit(visit.Id, visit.PatientName, visit.VisitDate,
                                    visit.Type, visit.Description, visit.DoctorName);
            Description = $"Delete visit for {visit.PatientName}";
        }

        public void Execute()
        {
            _manager.DeleteVisitInternal(_visit.Id);
        }

        public void Undo()
        {
            _manager.AddVisitInternal(_visit);
        }
    }

    // Visit Manager class
    public class VisitManager
    {
        private readonly List<PatientVisit> _visits;
        private readonly Stack<ICommand> _undoStack;
        private readonly Stack<ICommand> _redoStack;
        private readonly string _dataFile;
        private int _nextId;

        public VisitManager(string dataFile = "visits.csv")
        {
            _visits = new List<PatientVisit>();
            _undoStack = new Stack<ICommand>();
            _redoStack = new Stack<ICommand>();
            _dataFile = dataFile;
            _nextId = 1;
            LoadData();
        }

        public void ExecuteCommand(ICommand command)
        {
            command.Execute();
            _undoStack.Push(command);
            _redoStack.Clear(); // Clear redo stack when new command is executed

            // Limit undo history to 10 actions
            if (_undoStack.Count > 10)
            {
                var tempStack = new Stack<ICommand>();
                for (int i = 0; i < 10; i++)
                {
                    tempStack.Push(_undoStack.Pop());
                }
                _undoStack.Clear();
                while (tempStack.Count > 0)
                {
                    _undoStack.Push(tempStack.Pop());
                }
            }

            SaveData();
            NotificationSystem.ShowNotification($"Action completed: {command.Description}");
        }

        public void Undo()
        {
            if (_undoStack.Count == 0)
            {
                NotificationSystem.ShowNotification("Nothing to undo!");
                return;
            }

            var command = _undoStack.Pop();
            command.Undo();
            _redoStack.Push(command);
            SaveData();
            NotificationSystem.ShowNotification($"Undone: {command.Description}");
        }

        public void Redo()
        {
            if (_redoStack.Count == 0)
            {
                NotificationSystem.ShowNotification("Nothing to redo!");
                return;
            }

            var command = _redoStack.Pop();
            command.Execute();
            _undoStack.Push(command);
            SaveData();
            NotificationSystem.ShowNotification($"Redone: {command.Description}");
        }

        // Internal methods used by commands
        public void AddVisitInternal(PatientVisit visit)
        {
            if (visit.Id == 0)
                visit.Id = _nextId++;
            else if (visit.Id >= _nextId)
                _nextId = visit.Id + 1;

            _visits.Add(visit);
        }

        public void UpdateVisitInternal(PatientVisit visit)
        {
            var index = _visits.FindIndex(v => v.Id == visit.Id);
            if (index >= 0)
            {
                _visits[index] = visit;
            }
        }

        public void DeleteVisitInternal(int id)
        {
            _visits.RemoveAll(v => v.Id == id);
        }

        // Public methods that use commands
        public void AddVisit(PatientVisit visit)
        {
            var command = new AddVisitCommand(this, visit);
            ExecuteCommand(command);
        }

        public void UpdateVisit(PatientVisit visit)
        {
            var oldVisit = _visits.FirstOrDefault(v => v.Id == visit.Id);
            if (oldVisit != null)
            {
                var command = new UpdateVisitCommand(this, oldVisit, visit);
                ExecuteCommand(command);
            }
        }

        public void DeleteVisit(int id)
        {
            var visit = _visits.FirstOrDefault(v => v.Id == id);
            if (visit != null)
            {
                var command = new DeleteVisitCommand(this, visit);
                ExecuteCommand(command);
            }
        }

        public List<PatientVisit> SearchVisits(string searchTerm)
        {
            searchTerm = searchTerm.ToLower();
            return _visits.Where(v =>
                v.PatientName.ToLower().Contains(searchTerm) ||
                v.DoctorName.ToLower().Contains(searchTerm) ||
                v.Type.ToString().ToLower().Contains(searchTerm) ||
                v.VisitDate.ToString("yyyy-MM-dd").Contains(searchTerm)
            ).ToList();
        }

        public PatientVisit GetVisitById(int id)
        {
            return _visits.FirstOrDefault(v => v.Id == id);
        }

        public List<PatientVisit> GetAllVisits()
        {
            return new List<PatientVisit>(_visits);
        }

        public void GenerateMockData()
        {
            var random = new Random();
            var patientNames = new[] { "John Smith", "Emily Johnson", "Michael Brown", "Sarah Davis", "David Wilson",
                                     "Lisa Anderson", "Robert Taylor", "Jennifer Martinez", "William Garcia", "Mary Rodriguez",
                                     "James Lopez", "Patricia Gonzalez", "Christopher Wilson", "Linda Martinez", "Daniel Anderson" };
            var doctorNames = new[] { "Dr. Thompson", "Dr. Williams", "Dr. Johnson", "Dr. Brown", "Dr. Davis",
                                    "Dr. Miller", "Dr. Wilson", "Dr. Moore", "Dr. Taylor", "Dr. Anderson" };
            var descriptions = new[] { "Routine checkup", "Follow-up appointment", "Emergency visit", "Consultation for symptoms",
                                     "Annual physical", "Blood pressure check", "Lab results review", "Medication adjustment",
                                     "Preventive care", "Specialist referral", "Vaccination", "Health screening" };

            var visitTypes = Enum.GetValues<VisitType>();

            for (int i = 0; i < 400; i++) 
            {
                var visit = new PatientVisit
                {
                    Id = _nextId++,
                    PatientName = patientNames[random.Next(patientNames.Length)],
                    VisitDate = DateTime.Now.AddDays(-random.Next(365)),
                    Type = (VisitType)visitTypes.GetValue(random.Next(visitTypes.Length)),
                    Description = descriptions[random.Next(descriptions.Length)],
                    DoctorName = doctorNames[random.Next(doctorNames.Length)]
                };

                _visits.Add(visit);
            }

            SaveData();
            NotificationSystem.ShowNotification($"Generated {400} mock visit records!");
        }

        private void LoadData()
        {
            try
            {
                if (File.Exists(_dataFile))
                {
                    var lines = File.ReadAllLines(_dataFile);
                    foreach (var line in lines.Skip(1)) 
                    {
                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            var visit = PatientVisit.FromCsvString(line);
                            _visits.Add(visit);
                            if (visit.Id >= _nextId)
                                _nextId = visit.Id + 1;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                NotificationSystem.ShowNotification($"Error loading data: {ex.Message}");
            }
        }

        private void SaveData()
        {
            try
            {
                var lines = new List<string> { "Id,PatientName,VisitDate,Type,Description,DoctorName" };
                lines.AddRange(_visits.Select(v => v.ToCsvString()));
                File.WriteAllLines(_dataFile, lines);
            }
            catch (Exception ex)
            {
                NotificationSystem.ShowNotification($"Error saving data: {ex.Message}");
            }
        }
    }
     
    public static class NotificationSystem
    {
        public static void ShowNotification(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[NOTIFICATION] {message}");
            Console.ResetColor();
        }

        public static void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[ERROR] {message}");
            Console.ResetColor();
        }
    }
     
    public class ReportGenerator
    {
        private readonly VisitManager _visitManager;

        public ReportGenerator(VisitManager visitManager)
        {
            _visitManager = visitManager;
        }

        public void GenerateVisitSummary(int visitId)
        {
            var visit = _visitManager.GetVisitById(visitId);
            if (visit == null)
            {
                NotificationSystem.ShowError("Visit not found!");
                return;
            }

            Console.WriteLine("\n=== VISIT SUMMARY ===");
            Console.WriteLine($"Visit ID: {visit.Id}");
            Console.WriteLine($"Patient Name: {visit.PatientName}");
            Console.WriteLine($"Visit Date: {visit.VisitDate:yyyy-MM-dd}");
            Console.WriteLine($"Visit Type: {visit.Type}");
            Console.WriteLine($"Doctor: {visit.DoctorName}");
            Console.WriteLine($"Description: {visit.Description}");
            Console.WriteLine("====================\n");
        }

        public void GenerateVisitTypeReport()
        {
            var visits = _visitManager.GetAllVisits();
            var typeGroups = visits.GroupBy(v => v.Type)
                                  .Select(g => new { Type = g.Key, Count = g.Count() })
                                  .OrderByDescending(x => x.Count);

            Console.WriteLine("\n=== VISITS BY TYPE ===");
            foreach (var group in typeGroups)
            {
                Console.WriteLine($"{group.Type}: {group.Count} visits");
            }
            Console.WriteLine($"Total Visits: {visits.Count}");
            Console.WriteLine("======================\n");
        }

        public void GenerateWeeklyReport()
        {
            var visits = _visitManager.GetAllVisits();
            var startOfWeek = DateTime.Now.Date.AddDays(-(int)DateTime.Now.DayOfWeek);
            var endOfWeek = startOfWeek.AddDays(7);

            var weeklyVisits = visits.Where(v => v.VisitDate >= startOfWeek && v.VisitDate < endOfWeek)
                                   .OrderBy(v => v.VisitDate);

            Console.WriteLine($"\n=== WEEKLY REPORT ({startOfWeek:yyyy-MM-dd} to {endOfWeek.AddDays(-1):yyyy-MM-dd}) ===");

            if (!weeklyVisits.Any())
            {
                Console.WriteLine("No visits found for this week.");
            }
            else
            {
                var dailyGroups = weeklyVisits.GroupBy(v => v.VisitDate.Date)
                                            .OrderBy(g => g.Key);

                foreach (var dayGroup in dailyGroups)
                {
                    Console.WriteLine($"\n{dayGroup.Key:yyyy-MM-dd} ({dayGroup.Key.DayOfWeek}): {dayGroup.Count()} visits");
                    foreach (var visit in dayGroup.Take(5)) 
                    {
                        Console.WriteLine($"  - {visit.PatientName} ({visit.Type})");
                    }
                    if (dayGroup.Count() > 5)
                    {
                        Console.WriteLine($"  ... and {dayGroup.Count() - 5} more");
                    }
                }

                Console.WriteLine($"\nTotal weekly visits: {weeklyVisits.Count()}");
            }
            Console.WriteLine("=======================================\n");
        }
    }

    public class Program
    {
        private static VisitManager _visitManager;
        private static ReportGenerator _reportGenerator;

        public static void Main(string[] args)
        {
            _visitManager = new VisitManager();
            _reportGenerator = new ReportGenerator(_visitManager);

            Console.WriteLine("=== PATIENT VISIT MANAGER ===");
            Console.WriteLine("Welcome to the Clinic Management System\n");

            while (true)
            {
                ShowMainMenu();
                var choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            AddNewVisit();
                            break;
                        case "2":
                            UpdateVisit();
                            break;
                        case "3":
                            DeleteVisit();
                            break;
                        case "4":
                            SearchVisits();
                            break;
                        case "5":
                            ShowReportMenu();
                            break;
                        case "6":
                            _visitManager.Undo();
                            break;
                        case "7":
                            _visitManager.Redo();
                            break;
                        case "8":
                            _visitManager.GenerateMockData();
                            break;
                        case "9":
                            ListAllVisits();
                            break;
                        case "0":
                            Console.WriteLine("Thank you for using Patient Visit Manager!");
                            return;
                        default:
                            NotificationSystem.ShowError("Invalid choice! Please try again.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    NotificationSystem.ShowError($"An error occurred: {ex.Message}");
                }

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                Console.Clear();
            }
        }

        private static void ShowMainMenu()
        {
            Console.WriteLine("=== MAIN MENU ===");
            Console.WriteLine("1. Add New Visit");
            Console.WriteLine("2. Update Visit");
            Console.WriteLine("3. Delete Visit");
            Console.WriteLine("4. Search Visits");
            Console.WriteLine("5. Reports");
            Console.WriteLine("6. Undo Last Action");
            Console.WriteLine("7. Redo Last Action");
            Console.WriteLine("8. Generate Mock Data");
            Console.WriteLine("9. List All Visits");
            Console.WriteLine("0. Exit");
            Console.Write("\nEnter your choice: ");
        }

        private static void AddNewVisit()
        {
            Console.WriteLine("\n=== ADD NEW VISIT ===");

            var visit = new PatientVisit();

            Console.Write("Patient Name: ");
            visit.PatientName = Console.ReadLine() ?? "";

            Console.Write("Visit Date (yyyy-mm-dd) or press Enter for today: ");
            var dateInput = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(dateInput))
            {
                visit.VisitDate = DateTime.Now.Date;
            }
            else
            {
                if (!DateTime.TryParseExact(dateInput, "yyyy-MM-dd", null, DateTimeStyles.None, out DateTime parsedDate))
                {
                    NotificationSystem.ShowError("Invalid date format!");
                    return;
                }
                visit.VisitDate = parsedDate;
            }

            Console.WriteLine("Visit Types:");
            var visitTypes = Enum.GetValues<VisitType>();
            for (int i = 0; i < visitTypes.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {visitTypes[i]}");
            }
            Console.Write("Select visit type (1-5): ");
            if (int.TryParse(Console.ReadLine(), out int typeChoice) && typeChoice >= 1 && typeChoice <= visitTypes.Length)
            {
                visit.Type = (VisitType)visitTypes.GetValue(typeChoice - 1);
            }
            else
            {
                NotificationSystem.ShowError("Invalid visit type!");
                return;
            }

            Console.Write("Description/Notes: ");
            visit.Description = Console.ReadLine() ?? "";

            Console.Write("Doctor Name (optional): ");
            visit.DoctorName = Console.ReadLine() ?? "";

            _visitManager.AddVisit(visit);
        }

        private static void UpdateVisit()
        {
            Console.WriteLine("\n=== UPDATE VISIT ===");
            Console.Write("Enter Visit ID to update: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                NotificationSystem.ShowError("Invalid ID!");
                return;
            }

            var visit = _visitManager.GetVisitById(id);
            if (visit == null)
            {
                NotificationSystem.ShowError("Visit not found!");
                return;
            }

            Console.WriteLine($"Current visit: {visit}");
            Console.WriteLine("Enter new values (press Enter to keep current value):");

            Console.Write($"Patient Name [{visit.PatientName}]: ");
            var newName = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newName))
                visit.PatientName = newName;

            Console.Write($"Visit Date [{visit.VisitDate:yyyy-MM-dd}]: ");
            var newDate = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newDate))
            {
                if (DateTime.TryParseExact(newDate, "yyyy-MM-dd", null, DateTimeStyles.None, out DateTime parsedDate))
                    visit.VisitDate = parsedDate;
            }

            Console.Write($"Description [{visit.Description}]: ");
            var newDesc = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newDesc))
                visit.Description = newDesc;

            Console.Write($"Doctor Name [{visit.DoctorName}]: ");
            var newDoctor = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newDoctor))
                visit.DoctorName = newDoctor;

            _visitManager.UpdateVisit(visit);
        }

        private static void DeleteVisit()
        {
            Console.WriteLine("\n=== DELETE VISIT ===");
            Console.Write("Enter Visit ID to delete: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                NotificationSystem.ShowError("Invalid ID!");
                return;
            }

            var visit = _visitManager.GetVisitById(id);
            if (visit == null)
            {
                NotificationSystem.ShowError("Visit not found!");
                return;
            }

            Console.WriteLine($"Visit to delete: {visit}");
            Console.Write("Are you sure? (y/N): ");
            var confirm = Console.ReadLine();

            if (confirm?.ToLower() == "y")
            {
                _visitManager.DeleteVisit(id);
            }
            else
            {
                NotificationSystem.ShowNotification("Delete operation cancelled.");
            }
        }

        private static void SearchVisits()
        {
            Console.WriteLine("\n=== SEARCH VISITS ===");
            Console.Write("Enter search term (patient name, doctor name, date, or visit type): ");
            var searchTerm = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                NotificationSystem.ShowError("Search term cannot be empty!");
                return;
            }

            var results = _visitManager.SearchVisits(searchTerm);

            if (results.Count == 0)
            {
                NotificationSystem.ShowNotification("No visits found matching your search.");
                return;
            }

            Console.WriteLine($"\nFound {results.Count} matching visits:");
            Console.WriteLine(new string('-', 80));

            foreach (var visit in results.Take(20)) 
            {
                Console.WriteLine(visit);
            }

            if (results.Count > 20)
            {
                Console.WriteLine($"... and {results.Count - 20} more results");
            }
        }

        private static void ListAllVisits()
        {
            Console.WriteLine("\n=== ALL VISITS ===");
            var visits = _visitManager.GetAllVisits().OrderByDescending(v => v.VisitDate).Take(50);

            if (!visits.Any())
            {
                NotificationSystem.ShowNotification("No visits found.");
                return;
            }

            Console.WriteLine("Recent visits (showing last 50):");
            Console.WriteLine(new string('-', 80));

            foreach (var visit in visits)
            {
                Console.WriteLine(visit);
            }
        }

        private static void ShowReportMenu()
        {
            Console.WriteLine("\n=== REPORTS MENU ===");
            Console.WriteLine("1. Individual Visit Summary");
            Console.WriteLine("2. Visits by Type Report");
            Console.WriteLine("3. Weekly Report");
            Console.WriteLine("0. Back to Main Menu");
            Console.Write("\nEnter your choice: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Enter Visit ID: ");
                    if (int.TryParse(Console.ReadLine(), out int id))
                    {
                        _reportGenerator.GenerateVisitSummary(id);
                    }
                    else
                    {
                        NotificationSystem.ShowError("Invalid ID!");
                    }
                    break;
                case "2":
                    _reportGenerator.GenerateVisitTypeReport();
                    break;
                case "3":
                    _reportGenerator.GenerateWeeklyReport();
                    break;
                case "0":
                    return;
                default:
                    NotificationSystem.ShowError("Invalid choice!");
                    break;
            }
        }
    }
}