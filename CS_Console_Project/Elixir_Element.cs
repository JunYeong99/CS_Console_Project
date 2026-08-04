using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CS_Console_Project
{
    //엘릭서 부위
    public enum ItemType
    {
        Every,
        Helmet,
        Shoulder,
        Top,
        Bottom,
        Glove
    }

    public class Elixir_Element
    {
        public ItemType item_type;//부위
        public string name;//효과 이름
        public double probability;//확률
        public double choice_probability;//5개 중 선택될 확률
        public double criticalProbability; // 대성공 확률
        public int figure;//강화 수치

        public Elixir_Element(ItemType i_type, string _name, double _probability)
        {
            item_type = i_type;
            name = _name;
            probability = _probability;
            choice_probability = 20;
            criticalProbability = 10;
            figure = 0;
        }

        public string Change_String()
        {
            string ItemType_text = string.Empty;
            switch (item_type)
            {
                case ItemType.Every:
                    ItemType_text = "공용";
                    break;
                case ItemType.Helmet:
                    ItemType_text = "투구 전용";
                    break;
                case ItemType.Shoulder:
                    ItemType_text = "어깨 전용";
                    break;
                case ItemType.Top:
                    ItemType_text = "상의 전용";
                    break;
                case ItemType.Bottom:
                    ItemType_text = "하의 전용";
                    break;
                case ItemType.Glove:
                    ItemType_text = "장갑 전용";
                    break;
            }

            return ItemType_text;
        }
    }
}
