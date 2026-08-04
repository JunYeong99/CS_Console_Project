using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CS_Console_Project
{
    public class SealdAdvice_Element
    {
        public string name;//조언 이름
        public int num;
        public double probability;//뽑을 확률

        public SealdAdvice_Element(string _name, int _num, double _probability)
        {
            name = _name;
            num = _num;
            probability = _probability;
        }
    }
}
