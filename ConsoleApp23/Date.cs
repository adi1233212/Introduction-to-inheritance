using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp23
{
    internal class Date
    {

        private int day;
        private int month;
        private int year;
        public Date(int day, int month, int year)
        {
            this.day = day;
            this.month = month;
            this.year = year;
        }
        public void SetYear(int yearToSet)
        {
            this.year = yearToSet;
        }
        public void SetMonth(int monthToSet)
        {
            this.month = monthToSet;
        }
        public void SetDay(int dayToSet)
        {
            this.day = dayToSet;
        }
        public int GetYear()
        {
            return this.year;
        }
        public int GetMonth()
        {
            return this.month;
        }
        public int GetDay()
        {
            return this.day;
        }

        public int CompareTo(Date other)
        {
            if (this.year != other.GetYear())
            {
                return this.year - other.GetYear();
            }

            if (this.month != other.GetMonth())
            {
                return this.month - other.GetMonth();
            }

            return this.day - other.GetDay();
        }
        public override String ToString()
        {
            return this.day + " " + this.month + " " + this.year;


        }

    }
}
