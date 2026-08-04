using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CS_Console_Project
{
    public class Advice_Element
    {
        public string name;//조언 이름
        public int num;
        public double indi;//증감
        public double success_probability;//성공 확률
        public double big_success_probability;//대성공 확률
        public double probability;//뽑을 확률


        public Advice_Element(string _name, int _num, double _indi, double _success_probability, double _big_success_probability, double _probability)
        {
            name = _name;
            num = _num;
            indi = _indi;
            success_probability = _success_probability;
            big_success_probability = _big_success_probability;
            probability = _probability;
        }
    }
}
