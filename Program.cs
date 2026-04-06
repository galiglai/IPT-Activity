using System;
using System.Collections.Generic;

namespace EmployeeTimeTracking
{
    // ABSTRACT CLASS
    public abstract class TimeCalculator
    {
        public abstract double CalculateHours(DateTime timeIn, DateTime timeOut);
        public abstract string GenerateNote(double totalHours);
    }

    // INHERITANCE
    public class WorkHours : TimeCalculator
    {
        private const double REQUIRED_HOURS = 9.0;

        public override double CalculateHours(DateTime timeIn, DateTime timeOut)
        {
            return (timeOut - timeIn).TotalHours;
        }

        public override string GenerateNote(double totalHours)
        {
            if (Math.Abs(totalHours - REQUIRED_HOURS) < 0.01)
                return "On Time";
            else if (totalHours < REQUIRED_HOURS)
                return $"Early Out. Hours left: {REQUIRED_HOURS - totalHours:F1} hour(s)";
            else
                return $"Overtime. Hours extended: {totalHours - REQUIRED_HOURS:F1} hour(s)";
        }
    }

    // ENCAPSULATION
    public class Employee
    {
        public string EmployeeNumber { get; set; } = "";
        public string EmployeeName { get; set; } = "";
        public string Location { get; set; } = "";
        public DateTime TimeIn { get; set; }
        public DateTime TimeOut { get; set; }
        public double TotalHours { get; set; }
        public string Note { get; set; } = "";
    }

    class Program
    {
        static Dictionary<string, Employee> logs = new Dictionary<string, Employee>();

        static void Main(string[] args)
        {
            Console.Write("Employee Number: ");
            string empNum = Console.ReadLine() ?? "";

            Console.Write("Which office are you located? ");
            string location = (Console.ReadLine() ?? "").Trim().ToLower();

            // VALIDATION
            if (location != "philippines" && location != "united states" && location != "india")
            {
                Console.WriteLine("Invalid location!");
                return;
            }

            Console.Write("Enter Name: ");
            string name = Console.ReadLine() ?? "";

            DateTime timeIn = GetLocalTime(location);

            Console.WriteLine("\nYou clocked in at:");
            Console.WriteLine($"Date: {timeIn:MM/dd/yy}");
            Console.WriteLine($"Time: {timeIn:hh:mm:ss tt}");

            // SAVE RECORD
            Employee emp = new Employee
            {
                EmployeeNumber = empNum,
                EmployeeName = name,
                Location = location,
                TimeIn = timeIn
            };

            logs[empNum] = emp;

            // DISPLAY LOG
            Console.WriteLine("\nEmployee Log:");
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Location: {location}");
            Console.WriteLine($"Time-In: {timeIn:MM/dd/yy hh:mm:ss tt}");

            Console.WriteLine("\nPress ENTER to Time Out...");
            Console.ReadLine();

            DateTime timeOut = GetLocalTime(location);

            WorkHours calc = new WorkHours();
            double totalHours = calc.CalculateHours(timeIn, timeOut);
            string note = calc.GenerateNote(totalHours);

            emp.TimeOut = timeOut;
            emp.TotalHours = totalHours;
            emp.Note = note;

            // FINAL OUTPUT
            Console.WriteLine("\nYou clocked out at:");
            Console.WriteLine($"Date: {timeOut:MM/dd/yy}");
            Console.WriteLine($"Time: {timeOut:hh:mm:ss tt}");

            Console.WriteLine("\nFinal Record:");
            Console.WriteLine($"Employee No: {emp.EmployeeNumber}");
            Console.WriteLine($"Name: {emp.EmployeeName}");
            Console.WriteLine($"Location: {emp.Location}");
            Console.WriteLine($"Time-In: {emp.TimeIn:MM/dd/yy hh:mm:ss tt}");
            Console.WriteLine($"Time-Out: {emp.TimeOut:MM/dd/yy hh:mm:ss tt}");
            Console.WriteLine($"Total Hours: {emp.TotalHours:F2}");
            Console.WriteLine($"Note: {emp.Note}");
        }

        // TIME ZONE HANDLER
        static DateTime GetLocalTime(string location)
        {
            TimeZoneInfo tz;

            switch (location)
            {
                case "philippines":
                    tz = TimeZoneInfo.FindSystemTimeZoneById("Singapore Standard Time");
                    break;

                case "united states":
                    tz = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
                    break;

                case "india":
                    tz = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
                    break;

                default:
                    tz = TimeZoneInfo.Local;
                    break;
            }

            return TimeZoneInfo.ConvertTime(DateTime.UtcNow, tz);
        }
    }
}