using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HashPasswords;
using Valov_PR23101_HashPassword.Models;

namespace Valov_PR23101_HashPassword
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var context = Helper.GetContext();
            Employees employee = new Employees();
            employee.ID = context.Employees.OrderByDescending(x => x.ID).ToList()[0].ID + 1;

            Console.Write("Введите фамилию сотрудника: ");
            employee.Surname = Console.ReadLine();

            Console.Write("\nВведите имя сотрудника: ");
            employee.Name = Console.ReadLine();

            Console.Write("\nВведите отчество сотрудника: ");
            var patronymic = Console.ReadLine();
            if (patronymic == "")
                employee.Patronymic = null;
            else
                employee.Patronymic = patronymic;

            Console.WriteLine("Должности:");
            foreach(var position in context.Positions.OrderBy(x => x.ID).ToList())
                Console.WriteLine("{0,3} {1}",position.ID, position.Title);
            Console.Write("\nВведите название должности: ");
            var positionRead = Console.ReadLine();
            var positionID = context.Positions.Where(x => x.Title == positionRead).ToList()[0].ID;
            employee.PositionID = positionID;

            Console.WriteLine("Департаменты:");
            foreach (var department in context.Departments.OrderBy(x => x.ID).ToList())
                Console.WriteLine("{0,3} {1}", department.ID, department.Name);
            Console.Write("\nВведите название департамента: ");
            var departmentRead = Console.ReadLine();
            var departmentID = context.Departments.Where(x => x.Name == departmentRead).ToList()[0].ID;
            employee.DepartmentID = departmentID;

            Console.WriteLine("Введите дату принятия на работу:");
            Console.WriteLine("Введите год: ");
            var year = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("\nВведите месяц: ");
            var mounth = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("\nВведите день: ");
            var day = Convert.ToInt32(Console.ReadLine());
            DateTime HireDate = new DateTime(year, mounth, day);
            employee.HireDate = HireDate;

            Console.Write("Введите номер телефона: ");
            employee.Phone = Console.ReadLine();

            Console.Write("Сейчас этот сотрудник активен? да/нет: ");
            if (Console.ReadLine() == "да")
                employee.IsActive = true;
            else
                employee.IsActive = false;

            Console.Write("Введите почту: ");
            employee.Email = Console.ReadLine();

            Console.Write("Введите пароль: ");
            employee.Password = Hash.PasswordToHash(Console.ReadLine());

            Helper.CreateEmployee(employee);
        }
    }
}
