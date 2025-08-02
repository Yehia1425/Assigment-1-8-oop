namespace Assigment_1_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //Employee Emp01 = new Employee(1, "Yehia Mostafa" , Security.Developer , 255555 , DateTime.Now,"M");
            //Console.WriteLine(Emp01); // Thats A right Example

            //Employee Emp02 = new Employee(2, "Seif Mostafa", Security.Guest, 15000, DateTime.Now, "Y");
            //Console.WriteLine(Emp02); // Thats A Wrong Example 
            #endregion

            #region Q2
            //HiringDate hiringDate = new HiringDate(14, 2, 2005);
            //Console.WriteLine(hiringDate);
            #endregion


            #region Q3

            Employee[] Emp01A = new Employee[3];


            Emp01A[0] = new Employee(1, "Yehia Mostafa", Security.Developer, 20000, new DateTime(2005,2,14), "M");
            Emp01A[1] = new Employee(1, "Ziad Mostafa", Security.Guest, 1500, new DateTime(2011, 6, 6), "M");
            Emp01A[2] = new Employee(1, "Seif Mostafa", Security.Secretary, 1200, new DateTime(2019, 12, 11), "F");
           


            foreach (var emp in Emp01A) {
                Console.WriteLine(emp);
            }

            #endregion

        }
    }
}
