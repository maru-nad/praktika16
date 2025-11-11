using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp38
{
    internal class Time
    {
        public int Hours { get; set; }
        public int Minutes { get; set; }
        public int Seconds { get; set; }

        public Time(int hours, int minutes, int seconds)
        {
            Hours = hours;
            Minutes = minutes;
            Seconds = seconds;
        }

        public static bool operator >(Time t1, Time t2)
        {
            if (t1.Hours != t2.Hours)
            {
                return t1.Hours > t2.Hours;
            }
            if (t1.Minutes != t2.Minutes)
            {
                return t1.Minutes > t2.Minutes;
            }
            return t1.Seconds > t2.Seconds;
        }

        public static bool operator <(Time t1, Time t2)
        {
            return !(t1 > t2) && (t1 != t2); 
        }

        public static bool operator ==(Time t1, Time t2)
        {
            if (ReferenceEquals(t1, null) && ReferenceEquals(t2, null)) return true;
            if (ReferenceEquals(t1, null) || ReferenceEquals(t2, null)) return false;
            return t1.Hours == t2.Hours && t1.Minutes == t2.Minutes && t1.Seconds == t2.Seconds;
        }

        public static bool operator !=(Time t1, Time t2)
        {
            return !(t1 == t2);
        }
        public int this[int index]
        {
            get
            {
                switch (index)
                {
                    case 0:
                        return Hours;
                    case 1:
                        return Minutes;
                    case 2:
                        return Seconds;
                    default:
                        throw new IndexOutOfRangeException("Индекс должен быть 0, 1 или 2.");
                }
            }
        }
        public override string ToString()
        {
            return $"{Hours:D2}:{Minutes:D2}:{Seconds:D2}";
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }
            Time t = (Time)obj;
            return Hours == t.Hours && Minutes == t.Minutes && Seconds == t.Seconds;
        }
        
    }
}
