namespace Company_HR_Payroll_Management
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee e1 = new Employee(1, "AliAhmed", 5000, DateTime.Now);
            Employee e2 = new Employee(2, "SaraMohamed", 6000, DateTime.Now);

            Manager m1 = new Manager(3, "OmarKhaled", 10000, DateTime.Now, 2000);
            m1.AddTeamMember(e1);
            m1.AddTeamMember(e2);

            Console.WriteLine("Employees Info:");
            e1.DisplayInfo();
         ;

            Console.WriteLine("\nManager Info:");
            m1.DisplayInfo();

            Console.WriteLine("\n--- Totals ---");
            Console.WriteLine($"Total Employees: {Employee.TotalEmployees}");
            Console.WriteLine($"Total Payroll: {Employee.TotalPayroll}");

        }
    }


    public class Person
    {
        int Id;
        string Name;


        public Person() { }
        public Person(int id , string name) { 
            _Id = id;
            _Name = name;
        }

        public int _Id {
            get { return Id; }
            set { 
                if (value > 0 )
                {
                    Id = value;
                }
                else
                {
                    Console.WriteLine(" please enter a number > 0 .");
                }
                
            }
        }

        public string _Name
        {
            get { return Name; }
            set {
                if(!string.IsNullOrWhiteSpace(value))
                {
                    Name = value;
                }
                else
                {
                    Console.WriteLine("please enter a valid name .");
                }
                 
            }

        }
        protected void DisplayInfo()
        {
           
            Console.WriteLine($"ID : {_Id}");
            Console.WriteLine($"Name : {_Name} ");
        }

        protected void DisplayInfo(bool showId)
        {
            if (showId) {
                Console.WriteLine($"ID : {_Id}");
                Console.WriteLine($"Name : {_Name} ");
            }
            else
            {
                Console.WriteLine($"Name : {_Name} ");
            }

        }

    }


    public class Employee : Person
    {
       protected double BaseSalary;
        DateTime HireDate;

        public static int TotalEmployees { get; private set; }
        public static double TotalPayroll { get; private set; }

        public Employee() { }
        public Employee(int id, string name, double salary, DateTime date)
            : base(id, name)
        {
          
            BaseSalary = salary;
            HireDate = date;

            TotalEmployees++; ;
            TotalPayroll += salary;

        }



        public void DisplayInfo()
        {
            
            Console.WriteLine($" id : {_Id}  name : {_Name} Salary : {BaseSalary}");
           
        }
    }

    public class Manager : Employee
    {
        double Bonus;
        List<Employee> TeamMembers;

        public Manager(int id, string fullName, double salary, DateTime hireDate, double bonus)
             : base(id, fullName, salary, hireDate)
        {
            Bonus = bonus;
            TeamMembers = new List<Employee>();
            
        }
         public  double GetTotalSalary()
        {
            return BaseSalary+Bonus;
        }
        public void AddTeamMember(Employee e) { 
            TeamMembers.Add(e);
        }
        void DisplayInfo()
        {
            Console.WriteLine(" manager info");
            Console.WriteLine($"Id : {_Id} \n  Name : {_Name} \n  Salary {BaseSalary} \n  Bonus :{Bonus} " +
                $" TotalSalary : {BaseSalary+Bonus}  teamsize : {TeamMembers.Count}" );
            Console.WriteLine($"Team Size: {TeamMembers.Count}");
            foreach (var emp in TeamMembers)
            {
                Console.WriteLine($"   - {emp._Name} (ID: {emp._Id})");
            }

        }

    }
}
