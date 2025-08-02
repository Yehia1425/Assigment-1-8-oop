using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment_1_8
{
    public class HiringDate
    {
        #region Properties
        public int Day { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        #endregion

        #region Constructor
        public HiringDate(int day, int month, int year)
        {

            if (day <= 1 || day >= 31 || month <= 1 || month >= 12 || year < 1900)
            {
                Day = 1;
                Month = 1;
                Year = 2000;

                Console.WriteLine("You should InCome Over 2000");

            }

            else
            {
                Day = day;
                Month = month;
                Year = year;
            }

        }

        public HiringDate()
        {
        }

        #endregion

        #region Methods
        public override string ToString()
        {
            return $"Day : {Day}, Month : {Month} , Year : {Year}";
        }

        #endregion
    }
}
