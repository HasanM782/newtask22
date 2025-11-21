using enumstructertasks.EmployeeList;
using enumstructertasks.Exceptions;
using OOPtask.WeaponMag;
using System.Diagnostics.Metrics;
#region Employee List

Employee[] employees = new Employee[]
{
    new Employee("John", "Doe", new DateTime(1990, 5, 24), 2500),
    new Employee("Jane", "Smith", new DateTime(1985, 10, 12), 2000),
    new Employee("Alice", "Johnson", new DateTime(1992, 3, 8), 2200),
    new Employee("Bob", "Brown", new DateTime(1988, 7, 19),1800)
};

static int GetEmployeeCount(Employee[] employees, DateTime start, DateTime end, double minSalary)
{
    int count = 0;
    foreach (var employee in employees)
    {
        if (employee.Birthday >= start && employee.Birthday <= end && employee.Salary >= minSalary)
        {
            Console.WriteLine($"{employee.Name} {employee.Surname}");
            count++;
        }
    }
    return count;
}
DateTime start = new DateTime(1985, 1, 1);
DateTime end = new DateTime(1990, 12, 31);
int result = GetEmployeeCount(employees, start, end, 2000);


#endregion
#region Hotel Reservation System
// Hotel Reservation System

namespace HotelReservationSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Hotel hotel = new Hotel("Hilton");

            Room r1 = new Room("Standard Room", 50, 2);
            Room r2 = new Room("Deluxe Room", 80, 3);
            Room r3 = new Room("King Suite", 120, 4);

            hotel.AddRoom(r1);
            hotel.AddRoom(r2);
            hotel.AddRoom(r3);

            for (int i = 0; i < 3; i++)
                Console.WriteLine(hotel[i]);

            try
            {
                hotel.Reserve(2);
                hotel.Reserve(2);
            }
            catch (NotAvailableException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (NotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }

            try
            {
                hotel.Reserve(99);
            }
            catch (NotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }

            try
            {
                hotel.Reserve(null);
            }
            catch (NotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}

#endregion
// Weapon Magazine System


namespace OOPtask.WeaponMag
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Weapon weapon = new Weapon(30, 3, false);

            bool run = true;

            while (run)
            {
                Console.WriteLine("\n0 - Info");
                Console.WriteLine("1 - Shoot");
                Console.WriteLine("2 - Fire");
                Console.WriteLine("3 - GetRemainBulletCount");
                Console.WriteLine("4 - Reload");
                Console.WriteLine("5 - ChangeFireMode");
                Console.WriteLine("6 - Exit");
                Console.WriteLine("7 - Edit");
                Console.Write("Choose: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "0":
                        Console.WriteLine($"Capacity: {weapon.MagCapacity}, Bullets: {weapon.BulletsCount}, EmptyTime: {weapon.MagEmptyTime}, Mode: {(weapon.FireMode ? "Automatic" : "Single")}");
                        break;

                    case "1":
                        weapon.Shoot();
                        break;

                    case "2":
                        weapon.Fire();
                        break;

                    case "3":
                        Console.WriteLine("Remaining to full: " + weapon.GetRemainBulletCount());
                        break;

                    case "4":
                        weapon.Reload();
                        break;

                    case "5":
                        weapon.ChangeFireMode();
                        break;

                    case "6":
                        run = false;
                        break;

                    case "7":
                        Console.Write("T / S / D: ");
                        string edit = Console.ReadLine().ToUpper();

                        if (edit == "T")
                        {
                            Console.Write("New capacity: ");
                            int t = int.Parse(Console.ReadLine());
                            weapon.EditCapacity(t);
                        }
                        else if (edit == "S")
                        {
                            Console.Write("New bullets: ");
                            int s = int.Parse(Console.ReadLine());
                            weapon.EditBullets(s);
                        }
                        else if (edit == "D")
                        {
                            Console.Write("New empty time: ");
                            double d = double.Parse(Console.ReadLine());
                            weapon.EditEmptyTime(d);
                        }
                        break;
                }
            }
        }
    }
}


