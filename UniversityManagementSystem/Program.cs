using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Private_University
{

    class Tester
    {
        private static Student[] students = new Student[3000];  // Students array
        private static Tutor[] tutors = new Tutor[100];         // Tutors array
        private static int student_count = 0;                   // Students number
        private static int tutor_count = 0;                     // Tutors number
        static void Main(string[] args)
        {
            Add_Sample_Students();
            Add_Sample_Tutors();

            while (true)
            {
                Console.WriteLine("\n========== University System ==========");
                Console.WriteLine("a. Print active registerd students count");
                Console.WriteLine("b. Print scholarship students count");
                Console.WriteLine("c. Read student ID and print his courses");
                Console.WriteLine("d. Top 10 students in Year 2");
                Console.WriteLine("e. Register new student");
                Console.WriteLine("f. Register new tutor");
                Console.WriteLine("g. Print the monthly income for a tutor");
                Console.WriteLine("x. Exit");
                Console.WriteLine();
                Console.Write("Choose what to do: ");

                string choice = Console.ReadLine();

                switch (choice.ToLower())
                {
                    case "a":
                        Print_Total_Students();
                        break;
                    case "b":
                        Print_Scholarship_Students();
                        break;
                    case "c":
                        Print_Student_passed_courses();
                        break;
                    case "d":
                        Print_Top10_Year2();
                        break;
                    case "e":
                        Register_New_Student();
                        break;
                    case "f":
                        Add_New_Tutor();
                        break;
                    case "g":
                        Print_Tutor_Salary();
                        break;
                    case "x":
                        return;
                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }

        }

        static void Add_Student(Student student)
        {
            if (student_count < students.Length)
            {
                students[student_count] = student;
                student_count++;
            }
            else
            {
                Console.WriteLine("Sorry. The university reached the limit of students. ");
            }
        }
        static void Add_Tutor(Tutor tutor)
        {
            if (tutor_count < tutors.Length)
            {
                tutors[tutor_count] = tutor;
                tutor_count++;
            }
            else
            {
                Console.WriteLine("Sorry. The university reached the limit of tutors. ");
            }
        }
        static void Print_Total_Students() //a
        {
            Console.WriteLine("Active registerd students: " + student_count);
        }
        static void Print_Scholarship_Students() //b
        {
            int count = 0;
            for (int i = 0; i < student_count; i++)
            {
                if (students[i].Is_Scholarship())
                {
                    count++;
                }
            }
            Console.WriteLine("Scholarship students count: " + count);
        }
        static void Print_Student_passed_courses() // c
        {
            try
            { 
            Console.Write("Enter Student ID : ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Enter Student Last Name : ");
            string lastName = Console.ReadLine();
            Console.WriteLine();

            Student found = null;
            for (int i = 0; i < student_count; i++)
            {
                if (students[i].Get_id() == id && students[i].Get_lastname() == lastName)
                {
                    found = students[i];
                    break;
                }

            }
            if (found != null)
            {
                string[] courses = found.Get_passed_courses();

                Console.WriteLine("Passed courses for " + found.Get_fullname() + ": ");

                if (courses.Length == 0)
                {
                    Console.WriteLine("No courses found");
                }
                else
                {
                    for (int i = 0; i < courses.Length; i++)
                    {
                        Console.WriteLine((i + 1) + ". " + courses[i]);
                    }
                }
            }
            else
            {
                Console.WriteLine("Couldn't found this student!");
            }


            }
            catch (System.FormatException e)
            {
                Console.WriteLine("Enter only a number! " + e.Message);
            }

        }
        static void Print_Top10_Year2() //d
        {
            try
            {
                Console.Write("Enter the number of courses: ");
                int courses_count = int.Parse(Console.ReadLine());

                Student[] filteredStudents = new Student[student_count];
                int count = 0;

                // counting the students number with the entered number of courses
                for (int i = 0; i < student_count; i++)
                {
                    if (students[i].Get_Current_Year() == 2 &&
                        students[i].Get_passed_courses().Length == courses_count)
                    {
                        filteredStudents[count] = students[i];
                        count++;
                    }
                }

                if (count == 0)
                {
                    Console.WriteLine("No students in year 2 passed in just a " + courses_count + " courses");
                    return;
                }

                // sorting by the GPA
                for (int i = 0; i < count - 1; i++)
                {
                    for (int j = i + 1; j < count; j++)
                    {
                        if (filteredStudents[i].Get_GPA() < filteredStudents[j].Get_GPA())
                        {
                            Student temp = filteredStudents[i];
                            filteredStudents[i] = filteredStudents[j];
                            filteredStudents[j] = temp;
                        }
                    }
                }

                // print top 10
                Console.WriteLine("Top 10 students in year 2 with " + courses_count + " courses):");
                int topCount = Math.Min(10, count);

                for (int i = 0; i < topCount; i++)
                {
                    Console.WriteLine((i + 1) + ". " + filteredStudents[i].Get_fullname() + " - GPA: " + filteredStudents[i].Get_GPA());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Invalid value! " + ex.Message);
            }
        }
        static void Register_New_Student() //e
        {
            try
            {
                Console.WriteLine("=== Regiter new student ===");

                // inserting the main data for a student
                Console.Write("Enter ID: ");
                int id = int.Parse(Console.ReadLine());

                Console.Write("Enter First name: ");
                string firstname = Console.ReadLine();

                Console.Write("Enter Last Name: ");
                string lastname = Console.ReadLine();

                Console.Write("Enter Birh date: ");
                string birth_date = Console.ReadLine();

                Console.Write("Enter Specialty: ");
                string specialty = Console.ReadLine();
                
                double average = 5;
                do
                {
                    Console.Write("Enter GPA (0.0-4.0): ");
                    average = double.Parse(Console.ReadLine());
                }
                while (!(average >= 0 && average <= 4)); 

                Console.Write("Enter Register date: ");
                string regDate = Console.ReadLine();

                Console.Write("Enter expected Graduation date: ");
                string gradDate = Console.ReadLine();

                Console.Write("Enter Studying year: ");
                int year = int.Parse(Console.ReadLine());

                Console.Write("Enter the Count of passed courses: ");
                int courses_count = int.Parse(Console.ReadLine());

                string[] passed_courses = new string[courses_count];
                for (int i = 0; i < courses_count; i++)
                {
                    Console.Write("Enter the course" + (i + 1) + ": ");
                    passed_courses[i] = Console.ReadLine();
                }

                // student type
                string type_Choice = "";

                do
                {
                    Console.WriteLine("Choose student type:");
                    Console.WriteLine("1. Scholarship");
                    Console.WriteLine("2. Paying");
                    type_Choice = Console.ReadLine();
                } while (type_Choice != "1" && type_Choice != "2");


                Student new_Student;

                if (type_Choice == "1")
                {
                    new_Student = new Scholarship_Student(id, firstname, lastname, birth_date,
                        specialty, average, regDate, gradDate, year, passed_courses);
                    Console.WriteLine("Scholarship student Registration Done");

                }
                else
                {
                    new_Student = new Paying_Student(id, firstname, lastname, birth_date,
                        specialty, average, regDate, gradDate, year, passed_courses);
                    Console.WriteLine("Paying student Registration Done");
                }

                Add_Student(new_Student);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Registration faild: " + ex.Message);
            }
        }
        static void Add_New_Tutor() //f
        {
            try
            {
                Console.WriteLine("=== Register new tutor ===");

                // insert main tutor data
                Console.Write("Enter ID: ");
                int id = int.Parse(Console.ReadLine());

                Console.Write("Enter First name: ");
                string firstname = Console.ReadLine();

                Console.Write("Enter Last Name: ");
                string lastname = Console.ReadLine();

                Console.Write("Enter Birth date: ");
                string birth_date = Console.ReadLine();

                Console.Write("Enter the count of courses: ");
                int courses_count = int.Parse(Console.ReadLine());

                string[] courses = new string[courses_count];
                for (int i = 0; i < courses_count; i++)
                {
                    Console.Write("Enter course " + (i + 1) + ": ");
                    courses[i] = Console.ReadLine();
                }

                // tutor type
                string type_Choice = "";
                do
                {
                    Console.WriteLine("Choose tutor type:");
                    Console.WriteLine("1. Hourly tutor");
                    Console.WriteLine("2. Monthly tutor");
                    type_Choice = Console.ReadLine();
                } while (type_Choice != "1" && type_Choice != "2");

                Tutor new_Tutor;
                if (type_Choice == "1")
                {
                    Console.Write("Enter worked hours: ");
                    int hours = int.Parse(Console.ReadLine());

                    new_Tutor = new Hourly_Tutor(id, firstname, lastname, birth_date, courses, hours);
                    Console.WriteLine("Hourly Tutor added successfully!");
                }
                else
                {
                    Console.Write("Enter worked hours: ");
                    int hours = int.Parse(Console.ReadLine());

                    Console.Write("Enter monthly salary: ");
                    int salary = int.Parse(Console.ReadLine());

                    new_Tutor = new Monthly_Tutor(id, firstname, lastname, birth_date, courses, hours, salary);
                    Console.WriteLine("Monthly Tutor added successfully!");
                }

                Add_Tutor(new_Tutor);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
        static void Print_Tutor_Salary() //g
        {
            try
            {
                Console.Write("Enter tutor ID: ");
                int id = int.Parse(Console.ReadLine());

                Tutor found_tutor = null;
                for (int i = 0; i < tutor_count; i++)
                {
                    if (tutors[i].Get_id() == id)
                    {
                        found_tutor = tutors[i];
                        break;
                    }
                }

                if (found_tutor != null)
                {
                    double salary = found_tutor.Calculate_Salary();
                    Console.WriteLine("Tutor: " + found_tutor.Get_fullname() + " - Monthly income: " + salary + " SYP");
                }
                else
                {
                    Console.WriteLine("No tutor found!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed: " + ex.Message);
            }
        }
        static void Add_Sample_Students()
        {
            Student[] sample_students = {

        // 12 students with 6 courses
        new Scholarship_Student(1001, "Osama", "Baaj", "2005-07-18", "BAIT", 3.8, "2023-09-01", "2027-06-30", 2,
            new string[] { "IPG204", "IIS303", "BMN202", "INT202", "IWB202", "GHS101" }),

        new Paying_Student(1002, "Seba", "Naema", "2002-08-20", "BAIT", 3.6, "2023-09-01", "2027-06-30", 2,
            new string[] { "IPG204", "BMN202", "INT202", "IWB202", "GHS101", "IIS303" }),

        new Scholarship_Student(1003, "Islam", "AlKurdi", "2002-03-10", "BAIT", 3.4, "2023-09-01", "2027-06-30", 2,
            new string[] { "IIS303", "BMN202", "INT202", "IWB202", "IPG204", "GHS101" }),

        new Paying_Student(1004, "Jesse", "Pinkman", "2000-11-05", "ITE", 3.2, "2023-09-01", "2027-06-30", 2,
            new string[] { "IPG204", "IIS303", "BMN202", "INT202", "IWB202", "GHS101" }),

        new Scholarship_Student(1005, "Walter", "White", "2000-07-30", "ITE", 3.0, "2023-09-01", "2027-06-30", 2,
            new string[] { "IIS303", "INT202", "IWB202", "GHS101", "BMN202", "IPG204" }),

        new Paying_Student(1006, "Gustavo", "Fring", "2001-01-25", "BACT", 2.8, "2023-09-01", "2027-06-30", 2,
            new string[] { "IPG204", "BMN202", "IWB202", "GHS101", "IIS303", "INT202" }),

        new Scholarship_Student(1007, "Saul", "Goodman", "2000-09-12", "BACT", 2.6, "2023-09-01", "2027-06-30", 2,
            new string[] { "IIS303", "INT202", "GHS101", "IPG204", "IWB202", "BMN202" }),

        new Paying_Student(1008, "Hank", "Schrader", "2001-04-18", "TIC", 2.4, "2023-09-01", "2027-06-30", 2,
            new string[] { "IPG204", "BMN202", "INT202", "IWB202", "IIS303", "GHS101" }),

        new Scholarship_Student(1009, "Robert", "Baratheon", "2000-12-08", "TIC", 2.2, "2023-09-01", "2027-06-30", 2,
            new string[] { "IIS303", "INT202", "IWB202", "GHS101", "IPG204", "BMN202" }),

        new Paying_Student(1010, "Hector", "Salamanca", "2001-02-14", "TIC", 2.0, "2023-09-01", "2027-06-30", 2,
            new string[] { "IPG204", "BMN202", "GHS101", "INT202", "IWB202", "IIS303" }),

        new Scholarship_Student(1011, "John", "Snow", "2000-06-22", "BAIT", 1.8, "2023-09-01", "2027-06-30", 2,
            new string[] { "IIS303", "INT202", "IWB202", "GHS101", "BMN202", "IPG204" }),

        new Paying_Student(1012, "Robert", "Baratheon", "2001-07-07", "BACT", 1.6, "2023-09-01", "2027-06-30", 2,
            new string[] { "IPG204", "BMN202", "INT202", "IWB202", "IIS303", "GHS101" }),

        // 3 students with 4 courses
        new Scholarship_Student(1013, "Ned", "Stark", "2000-10-30", "ITE", 1.4, "2023-09-01", "2027-06-30", 2,
            new string[] { "IPG204", "IIS303", "BMN202", "INT202" }),

        new Paying_Student(1014, "Arya", "Stark", "2001-05-19", "ITE", 1.2, "2023-09-01", "2027-06-30", 2,
            new string[] { "IIS303", "INT202", "IWB202", "GHS101" }),

        new Scholarship_Student(1015, "Jaime", "Lannister", "2000-08-03", "TIC", 1.0, "2023-09-01", "2027-06-30", 2,
            new string[] { "BMN202", "INT202", "IWB202", "GHS101" })
    };

            foreach (Student student in sample_students)
            {
                Add_Student(student);
            }

            Console.WriteLine("15 sample students were added (12 with 6 courses, 3 with 4 courses) . from ID 1001 to 1015");
        }
        static void Add_Sample_Tutors()
        {
            Tutor[] sample_tutors = {
        new Hourly_Tutor(8001, "Dr. Ammar", "Abuazzam", "1980-05-15",
            new string[] { "IPG204", "IIS303" }, 40),

        new Monthly_Tutor(8002, "Dr. Mazen", "Khoder", "1975-08-20",
            new string[] { "BMN202", "INT202", "IWB202" }, 10, 500000),

        new Hourly_Tutor(8003, "Mr. Ibrahim", "Alhallak", "1985-03-10",
            new string[] { "GHS101" }, 30),

        new Monthly_Tutor(8004, "Eng. Sahar", "Abd Al Salam", "1978-11-25",
            new string[] { "INT202", "IIS303" }, 15, 750000)
    };

            foreach (Tutor tutor in sample_tutors)
            {
                Add_Tutor(tutor);
            }

            Console.WriteLine("4 sample tutors were added. from ID 8001 to 8004");
        }
    }

    abstract class Person // The First Grand Father . Abstract to make it useless alone
    {
        protected int id;
        protected string firstname;
        protected string lastname;
        protected string birth_date;

        public Person(int id, string firstname, string lastname, string birth_date) // For insert data
        {
            if (id <= 0)
                throw new ArgumentException("Invalid ID. Enter a positive number ");  // exeption in case the user enters a non positive number

            if (string.IsNullOrEmpty(firstname))
                throw new ArgumentException("First name cannot be empty! ");


            if (string.IsNullOrEmpty(lastname))
                throw new ArgumentException("Last name cannot be empty! ");


            if (string.IsNullOrEmpty(birth_date))
                throw new ArgumentException("Birth date cannot be empty! ");

            this.id = id;
            this.firstname = firstname;
            this.lastname = lastname;
            this.birth_date = birth_date;
        }

        public int Get_id() { return id; } // to get id
        public string Get_firstname() { return firstname; } // to get first name
        public string Get_lastname() { return lastname; }
        public string Get_fullname() { return firstname + " " + lastname; }
        public string Get_birth_date() { return birth_date; }

        public virtual string Get_Info() // to the the whole info
        {
            return "ID: " + id + ", Name: " + firstname + " " + lastname + ", Birth Date: " + birth_date;
        }
    }

    class Student : Person
    {
        // Student data:
        private string specialty;
        private double gpa;
        private string registration_date;
        private string graduation_date;
        private int current_year;
        private string[] passed_courses; 

        public Student(int id, string firstname, string lastname, string birth_date,
            string specialty, double gpa, string registration_date,
            string graduation_date, int current_year, string[] passed_courses) : base(id, firstname, lastname, birth_date)
        {
            if (string.IsNullOrEmpty(specialty))
                throw new ArgumentException("Specialty cannot be empty! ");

            if (gpa < 0.0 || gpa > 4.0)
                throw new ArgumentException("GPA must be between 0.0 and 4.0! ");

            if (current_year <= 0)
                throw new ArgumentException("Current year must be positive! ");

            if (string.IsNullOrEmpty(registration_date))
                throw new ArgumentException("Registration date cannot be empty! ");

            this.specialty = specialty;
            this.gpa = gpa;
            this.registration_date = registration_date;
            this.graduation_date = graduation_date;
            this.current_year = current_year;
            this.passed_courses = passed_courses;
        }


        public string Get_Specialty() { return specialty; }
        public double Get_GPA() { return gpa; }
        public string Get_Registration_Date() { return registration_date; }
        public string Get_Graduation_Date() { return graduation_date; }
        public int Get_Current_Year() { return current_year; }

        public override string Get_Info() // this for getting the whole data for student version
        {
            return base.Get_Info() + ", Specialty: " + specialty + ", GPA: " + gpa.ToString("0.00") + ", Year: " + current_year;
        }
        public string[] Get_passed_courses() { return passed_courses; }
        public virtual bool Is_Scholarship() // to know if this student is scholarship or not (we will need this bool later)
        {
            return false;
        }
    }

    class Scholarship_Student : Student
    {
        public Scholarship_Student(int id, string firstname, string lastname, string birth_date,
            string specialty, double gpa, string registration_date,
            string graduation_date, int current_year, string[] passed_courses)
            : base(id, firstname, lastname, birth_date, specialty, gpa,
                  registration_date, graduation_date, current_year, passed_courses)
        {
        }

        public double Calculate_Fees() { return 0; } // because the student has scholarship
        public override string Get_Info()
        {
            return base.Get_Info() + " Scholarship - Fees: " + Calculate_Fees() + " SYP";
        }
        public override bool Is_Scholarship()
        {
            return true;
        }
    }

    class Paying_Student : Student
    {
        public Paying_Student(int id, string firstname, string lastname, string birth_date,
            string specialty, double gpa, string registration_date,
            string graduation_date, int current_year, string[] passed_courses)
            : base(id, firstname, lastname, birth_date, specialty, gpa,
                  registration_date, graduation_date, current_year, passed_courses)
        {
        }

        public double Calculate_Fees() 
        {
            double base_fee = 4000000;
            double transportation_fee = 1000000;

            if (Get_Current_Year() == 1)
                return base_fee + transportation_fee;
            else
                return (base_fee * Math.Pow(1.09, Get_Current_Year() - 1)) + transportation_fee;
        }

        public override string Get_Info()
        {
            return base.Get_Info() + " Paying - Fees: " + Calculate_Fees() + " SYP ";
        }
        public override bool Is_Scholarship()
        {
            return false;
        }
    }

    class Tutor : Person
    {
        private string[] courses; // what the tutor teaches

        public Tutor(int id, string firstname, string lastname,
            string birth_date, string[] courses) : base(id, firstname, lastname, birth_date)
        {
            if (courses == null || courses.Length == 0)
                throw new ArgumentException("Tutor must have at least one course! ");

            this.courses = courses;
        }
        public string[] Get_Courses() { return courses; }

        public override string Get_Info()
        {
            string total_courses = "";
            for (int i = 0; i < courses.Length; i++)
            {
                total_courses += courses[i];
                if (i < courses.Length - 1)
                    total_courses += ", ";
            }

            return base.Get_Info() + ", Courses: " + total_courses;
        }
        public virtual bool Is_Hourly() // just like is_Scholarship way
        {
            return false;
        }

        public virtual double Calculate_Salary()
        {
            return 0;
        }
    }

    class Hourly_Tutor : Tutor
    {
        private int hours_worked;
        public Hourly_Tutor(int id, string firstname, string lastname,
            string birth_date, string[] courses, int hours_worked)
            : base(id, firstname, lastname, birth_date, courses)
        {
            if (hours_worked < 0)
                throw new ArgumentException("Hours worked cannot be a negative value! ");

            this.hours_worked = hours_worked;
        }

        public override double Calculate_Salary()
        {
            return hours_worked * 25000;
        }
        public override bool Is_Hourly()
        {
            return true;
        }
        public override string Get_Info()
        {
            return base.Get_Info() + " Hourly - Salary: " + Calculate_Salary() + " SYP ";
        }
    }

    class Monthly_Tutor : Hourly_Tutor
    {
        private int Monthly_Salary;
        public Monthly_Tutor(int id, string firstname, string lastname,
            string birth_date, string[] courses, int hours_worked, int Monthly_Salary)
            : base(id, firstname, lastname, birth_date, courses, hours_worked)
        {
            if (Monthly_Salary < 0)
                throw new ArgumentException("Monthly salary cannot be a negative value! ");

            this.Monthly_Salary = Monthly_Salary;
        }

        public override double Calculate_Salary()
        {
            return base.Calculate_Salary() + Monthly_Salary;
        }
        public override bool Is_Hourly()
        {
            return false;
        }
        public override string Get_Info()
        {
            return base.Get_Info() + " Monthly - Salary: " + Calculate_Salary() + " SYP";
        }
    }
}