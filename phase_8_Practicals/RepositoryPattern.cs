using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace phase_8_Practicals
{
    public interface IEmployeeRepository
    {
        List<string> GetEmployees();
    }

    public class EmployeeRepository : IEmployeeRepository
    {
        public List<string> GetEmployees()
        {
            return new List<string>
            {
                "Rahul",
                "Priya",
                "Amit"
            };
        }
    }

    public class RepositoryPattern
    {
        public static void Run()
        {
            IEmployeeRepository repo =
                new EmployeeRepository();

            foreach (var employee in repo.GetEmployees())
            {
                Console.WriteLine(employee);
            }
        }
    }
}
