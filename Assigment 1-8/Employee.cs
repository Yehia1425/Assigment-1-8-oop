using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment_1_8
{
    public class Employee
    {
        #region Attrbuites
        private string? gender;

        #endregion

        #region Properties
        public int Id { get; set; }
        public string? Name { get; set; }
        public Security Securitylevel { get; set; }
        public double Salary { get; set; }
        public DateTime Hiredate { get; set; }


        public string Gender
        {
            get { return gender; }
            set
            {
                if (value == "M" || value == "F")
                {
                    gender = value;
                }
                else
                {
                    gender = "M";
                    Console.WriteLine("You Must Gender M , F");
                }
            }
        }
        #endregion

        #region constructor

        public Employee( int id, string name, Security securitylevel, double salary, DateTime hiringDate, string gender)
        {
            Id = id;
            Name = name;
            Gender = gender;
            Salary = salary;
            Hiredate = hiringDate;
            Securitylevel = securitylevel;
        }

            #endregion

        #region Medthod
        public override string ToString()
        {
            return $"Id : {Id}\nName : {Name}\nSecurity : {Securitylevel}\nSalary : {Salary}\nHiredate : {Hiredate}\nGender : {gender}";
        }
        #endregion

    }
}
