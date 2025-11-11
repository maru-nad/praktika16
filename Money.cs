using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp36
{
    internal class Money
    {
        public int Rubles { get; set; }
        public int Kopecks { get; set; }

        public Money(int rubles, int kopecks)
        {
            Rubles = rubles;
            Kopecks = kopecks;
        }
        public static Money operator +(Money m1, Money m2)
        {
            int totalKopecks = m1.Rubles * 100 + m1.Kopecks + m2.Rubles * 100 + m2.Kopecks;
            return new Money(totalKopecks / 100, totalKopecks % 100);
        }
        public static bool operator ==(Money m1, Money m2)
        {
            if (ReferenceEquals(m1, null) && ReferenceEquals(m2, null))
            {
                return true;
            }

            if (ReferenceEquals(m1, null) || ReferenceEquals(m2, null))
            {
                return false;
            }

            return m1.Rubles == m2.Rubles && m1.Kopecks == m2.Kopecks;
        }
        public static bool operator !=(Money m1, Money m2)
        {
            return !(m1 == m2);
        }
        public override string ToString()
        {
            return $"{Rubles} руб {Kopecks:D2} коп"; 
        }

    }
}
