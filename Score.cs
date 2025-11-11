using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp35
{
    internal class Score
    {
        private Dictionary<string, int> _scores = new Dictionary<string, int>();

        public Score()
        {
            _scores["Математика"] = 0;
            _scores["Русский"] = 0;
            _scores["Физика"] = 0;
        }
        public int this[string subject]
        {
            get
            {
                if (_scores.ContainsKey(subject))
                {
                    return _scores[subject];
                }
                return 0; 
            }
            set
            {
                if (_scores.ContainsKey(subject))
                {
                    _scores[subject] = value;
                }
            }
        }
        public override string ToString()
        {
            string result = "";
            foreach (var pair in _scores)
            {
                result += $"{pair.Key}: {pair.Value}, ";
            }
            return result.TrimEnd(',', ' ');
        }
    }
}
