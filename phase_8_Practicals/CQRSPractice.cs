using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace phase_8_Practicals
{
    public class GetEmployeesQuery
    {
        public void Execute()
        {
            Console.WriteLine(
                "Fetching Employees...");
        }
    }

    public class CreateEmployeeCommand
    {
        public void Execute()
        {
            Console.WriteLine(
                "Employee Created");
        }
    }

    public class CQRSPractice
    {
        public static void Run()
        {
            var query =
                new GetEmployeesQuery();

            query.Execute();

            var command =
                new CreateEmployeeCommand();

            command.Execute();
        }
    }
}
