using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CS_Console_Project
{
    class Advice_List : Elixir_List
    {
        //조언 종류
        public static List<Advice_Element> advice_array = new List<Advice_Element>
        {
        #region 조언 종류
                new Advice_Element($"이번 연성에서 {selectedElixirs[0].name} 효과의 연성 확률 50% 상승", 0, 0, 50, 0, 0.7998),
                new Advice_Element($"이번 연성에서 {selectedElixirs[1].name} 효과의 연성 확률 50% 상승", 1, 0, 50, 0, 0.7998),
                new Advice_Element($"이번 연성에서 {selectedElixirs[2].name} 효과의 연성 확률 50% 상승", 2, 0, 50, 0, 0.7998),
                new Advice_Element($"이번 연성에서 {selectedElixirs[3].name} 효과의 연성 확률 50% 상승", 3, 0, 50, 0, 0.7998),
                new Advice_Element($"이번 연성에서 {selectedElixirs[4].name} 효과의 연성 확률 50% 상승", 4, 0, 50, 0, 0.7998),
                new Advice_Element($"이번 연성에서 선택한 효과의 연성 확률 50% 상승", choice_num, 0, 50, 0, 0.301),
                ///////////Element///////////////////////////////////////////////////////////////////////////////////////////////////
                new Advice_Element($"남은 모든 연성에서 {selectedElixirs[0].name} 효과의 연성 확률 10% 상승", 0, 0, 10, 0, 1.1197),
                new Advice_Element($"남은 모든 연성에서 {selectedElixirs[1].name} 효과의 연성 확률 10% 상승", 1, 0, 10, 0, 1.1197),
                new Advice_Element($"남은 모든 연성에서 {selectedElixirs[2].name} 효과의 연성 확률 10% 상승", 2, 0, 10, 0, 1.1197),
                new Advice_Element($"남은 모든 연성에서 {selectedElixirs[3].name} 효과의 연성 확률 10% 상승", 3, 0, 10, 0, 1.1197),
                new Advice_Element($"남은 모든 연성에서 {selectedElixirs[4].name} 효과의 연성 확률 10% 상승", 4, 0, 10, 0, 1.1197),
                new Advice_Element($"남은 모든 연성에서 선택한 효과의 연성 확률 10% 상승", choice_num, 0, 10, 0, 0.4214),
                new Advice_Element($"남은 모든 연성에서 {selectedElixirs[0].name} 효과의 연성 확률 20% 상승", 0, 0, 20, 0, 0.4799),
                new Advice_Element($"남은 모든 연성에서 {selectedElixirs[1].name} 효과의 연성 확률 20% 상승", 1, 0, 20, 0, 0.4799),
                new Advice_Element($"남은 모든 연성에서 {selectedElixirs[2].name} 효과의 연성 확률 20% 상승", 2, 0, 20, 0, 0.4799),
                new Advice_Element($"남은 모든 연성에서 {selectedElixirs[3].name} 효과의 연성 확률 20% 상승", 3, 0, 20, 0, 0.4799),
                new Advice_Element($"남은 모든 연성에서 {selectedElixirs[4].name} 효과의 연성 확률 20% 상승", 4, 0, 20, 0, 0.4799),
                new Advice_Element($"남은 모든 연성에서 선택한 효과의 연성 확률 20% 상승", choice_num, 0, 20, 0, 0.1806),
                ///////////Element///////////////////////////////////////////////////////////////////////////////////////////////////
                new Advice_Element($"남은 모든 연성에서 {selectedElixirs[0].name} 효과의 연성 확률 10% 하락", 0, 0, -10, 0, 1.1197),
                new Advice_Element($"남은 모든 연성에서 {selectedElixirs[1].name} 효과의 연성 확률 10% 하락", 1, 0, -10, 0, 1.1197),
                new Advice_Element($"남은 모든 연성에서 {selectedElixirs[2].name} 효과의 연성 확률 10% 하락", 2, 0, -10, 0, 1.1197),
                new Advice_Element($"남은 모든 연성에서 {selectedElixirs[3].name} 효과의 연성 확률 10% 하락", 3, 0, -10, 0, 1.1197),
                new Advice_Element($"남은 모든 연성에서 {selectedElixirs[4].name} 효과의 연성 확률 10% 하락", 4, 0, -10, 0, 1.1197),
                new Advice_Element($"남은 모든 연성에서 선택한 효과의 연성 확률 10% 하락", choice_num, 0, 10, 0, 0.4214),
                new Advice_Element($"남은 모든 연성에서 {selectedElixirs[0].name} 효과의 연성 확률 20% 하락", 0, 0, -20, 0, 0.4799),
                new Advice_Element($"남은 모든 연성에서 {selectedElixirs[1].name} 효과의 연성 확률 20% 하락", 1, 0, -20, 0, 0.4799),
                new Advice_Element($"남은 모든 연성에서 {selectedElixirs[2].name} 효과의 연성 확률 20% 하락", 2, 0, -20, 0, 0.4799),
                new Advice_Element($"남은 모든 연성에서 {selectedElixirs[3].name} 효과의 연성 확률 20% 하락", 3, 0, -20, 0, 0.4799),
                new Advice_Element($"남은 모든 연성에서 {selectedElixirs[4].name} 효과의 연성 확률 20% 하락", 4, 0, -20, 0, 0.4799),
                new Advice_Element($"남은 모든 연성에서 선택한 효과의 연성 확률 20% 하락", choice_num, 0, 20, 0, 0.1806),
                ///////////Element///////////////////////////////////////////////////////////////////////////////////////////////////
                new Advice_Element($"남은 모든 연성에서 {selectedElixirs[0].name} 효과의 연성 대성공 확률 15% 상승", 0, 0, 0, 15, 1.3043),
                new Advice_Element($"남은 모든 연성에서 {selectedElixirs[1].name} 효과의 연성 대성공 확률 15% 상승", 1, 0, 0, 15, 1.3043),
                new Advice_Element($"남은 모든 연성에서 {selectedElixirs[2].name} 효과의 연성 대성공 확률 15% 상승", 2, 0, 0, 15, 1.3043),
                new Advice_Element($"남은 모든 연성에서 {selectedElixirs[3].name} 효과의 연성 대성공 확률 15% 상승", 3, 0, 0, 15, 1.3043),
                new Advice_Element($"남은 모든 연성에서 {selectedElixirs[4].name} 효과의 연성 대성공 확률 15% 상승", 4, 0, 0, 15, 1.3043),
                new Advice_Element($"남은 모든 연성에서 선택한 효과의 연성 대성공 확률 15% 상승", choice_num, 0, 0, 15, 0.4909),
                new Advice_Element($"남은 모든 연성에서 {selectedElixirs[0].name} 효과의 연성 대성공 확률 30% 상승", 0, 0, 0, 30, 0.913),
                new Advice_Element($"남은 모든 연성에서 {selectedElixirs[1].name} 효과의 연성 대성공 확률 30% 상승", 1, 0, 0, 30, 0.913),
                new Advice_Element($"남은 모든 연성에서 {selectedElixirs[2].name} 효과의 연성 대성공 확률 30% 상승", 2, 0, 0, 30, 0.913),
                new Advice_Element($"남은 모든 연성에서 {selectedElixirs[3].name} 효과의 연성 대성공 확률 30% 상승", 3, 0, 0, 30, 0.913),
                new Advice_Element($"남은 모든 연성에서 {selectedElixirs[4].name} 효과의 연성 대성공 확률 30% 상승", 4, 0, 0, 30, 0.913),
                new Advice_Element($"남은 모든 연성에서 선택한 효과의 연성 대성공 확률 30% 상승", choice_num, 0, 0, 30, 0.3436),
                new Advice_Element($"남은 모든 연성에서 {selectedElixirs[0].name} 효과의 연성 대성공 확률 45% 상승", 0, 0, 0, 45, 0.3913),
                new Advice_Element($"남은 모든 연성에서 {selectedElixirs[1].name} 효과의 연성 대성공 확률 45% 상승", 1, 0, 0, 45, 0.3913),
                new Advice_Element($"남은 모든 연성에서 {selectedElixirs[2].name} 효과의 연성 대성공 확률 45% 상승", 2, 0, 0, 45, 0.3913),
                new Advice_Element($"남은 모든 연성에서 {selectedElixirs[3].name} 효과의 연성 대성공 확률 45% 상승", 3, 0, 0, 45, 0.3913),
                new Advice_Element($"남은 모든 연성에서 {selectedElixirs[4].name} 효과의 연성 대성공 확률 45% 상승", 4, 0, 0, 45, 0.3913),
                new Advice_Element($"남은 모든 연성에서 선택한 효과의 연성 대성공 확률 45% 상승", choice_num, 0, 0, 45, 0.1473),
                new Advice_Element($"남은 모든 연성에서 모든 효과의 연성 대성공 확률 10% 상승", every_num, 0, 0, 10, 1.2375),
                new Advice_Element($"남은 모든 연성에서 모든 효과의 연성 대성공 확률 20% 상승", every_num, 0, 0, 20, 0.8663),
                new Advice_Element($"남은 모든 연성에서 모든 효과의 연성 대성공 확률 30% 상승", every_num, 0, 0, 30, 0.3713),
                ///////////Element///////////////////////////////////////////////////////////////////////////////////////////////////
                new Advice_Element($"이번 연성에서 {selectedElixirs[0].name} 효과 연성", 0, 0, 100, 0, 0.9114),
                new Advice_Element($"이번 연성에서 {selectedElixirs[1].name} 효과 연성", 1, 0, 100, 0, 0.9114),
                new Advice_Element($"이번 연성에서 {selectedElixirs[2].name} 효과 연성", 2, 0, 100, 0, 0.9114),
                new Advice_Element($"이번 연성에서 {selectedElixirs[3].name} 효과 연성", 3, 0, 100, 0, 0.9114),
                new Advice_Element($"이번 연성에서 {selectedElixirs[4].name} 효과 연성", 4, 0, 100, 0, 0.9114),
                new Advice_Element($"이번 연성에서 선택한 효과 연성", choice_num, 0, 100, 0, 0.343),
                new Advice_Element($"이번 연성에서 {selectedElixirs[0].name} 효과 2단계 연성", 0, 0, 100, 0, 0.3906),
                new Advice_Element($"이번 연성에서 {selectedElixirs[1].name} 효과 2단계 연성", 1, 0, 100, 0, 0.3906),
                new Advice_Element($"이번 연성에서 {selectedElixirs[2].name} 효과 2단계 연성", 2, 0, 100, 0, 0.3906),
                new Advice_Element($"이번 연성에서 {selectedElixirs[3].name} 효과 2단계 연성", 3, 0, 100, 0, 0.3906),
                new Advice_Element($"이번 연성에서 {selectedElixirs[4].name} 효과 2단계 연성", 4, 0, 100, 0, 0.3906),
                new Advice_Element($"이번 연성에서 선택한 효과 2단계 연성", choice_num, 0, 100, 0, 0.147),
                ///////////Element///////////////////////////////////////////////////////////////////////////////////////////////////
                new Advice_Element($"이번 연성에서 기회를 소모하지 않고 연성", blank_num, 0, 0, 0, 0.6),
                ///////////Element///////////////////////////////////////////////////////////////////////////////////////////////////
                new Advice_Element($"{selectedElixirs[0].name} 효과의 단계 [0 ~ +2]만큼 상승", 0, 0, 100, 0, 0.6975),
                new Advice_Element($"{selectedElixirs[1].name} 효과의 단계 [0 ~ +2]만큼 상승", 1, 0, 100, 0, 0.6975),
                new Advice_Element($"{selectedElixirs[2].name} 효과의 단계 [0 ~ +2]만큼 상승", 2, 0, 100, 0, 0.6975),
                new Advice_Element($"{selectedElixirs[3].name} 효과의 단계 [0 ~ +2]만큼 상승", 3, 0, 100, 0, 0.6975),
                new Advice_Element($"{selectedElixirs[4].name} 효과의 단계 [0 ~ +2]만큼 상승", 4, 0, 100, 0, 0.6975),
                new Advice_Element($"선택한 효과의 단계 [0 ~ +2]만큼 상승", choice_num, 0, 100, 0, 0.2625),
                new Advice_Element($"{selectedElixirs[0].name} 효과의 단계 [0 ~ +3]만큼 상승", 0, 0, 100, 0, 0.4883),
                new Advice_Element($"{selectedElixirs[1].name} 효과의 단계 [0 ~ +3]만큼 상승", 1, 0, 100, 0, 0.4883),
                new Advice_Element($"{selectedElixirs[2].name} 효과의 단계 [0 ~ +3]만큼 상승", 2, 0, 100, 0, 0.4883),
                new Advice_Element($"{selectedElixirs[3].name} 효과의 단계 [0 ~ +3]만큼 상승", 3, 0, 100, 0, 0.4883),
                new Advice_Element($"{selectedElixirs[4].name} 효과의 단계 [0 ~ +3]만큼 상승", 4, 0, 100, 0, 0.4883),
                new Advice_Element($"선택한 효과의 단계 [0 ~ +3]만큼 상승", choice_num, 0, 100, 0, 0.1838),
                new Advice_Element($"{selectedElixirs[0].name} 효과의 단계 [0 ~ +4]만큼 상승", 0, 0, 100, 0, 0.2093),
                new Advice_Element($"{selectedElixirs[1].name} 효과의 단계 [0 ~ +4]만큼 상승", 1, 0, 100, 0, 0.2093),
                new Advice_Element($"{selectedElixirs[2].name} 효과의 단계 [0 ~ +4]만큼 상승", 2, 0, 100, 0, 0.2093),
                new Advice_Element($"{selectedElixirs[3].name} 효과의 단계 [0 ~ +4]만큼 상승", 3, 0, 100, 0, 0.2093),
                new Advice_Element($"{selectedElixirs[4].name} 효과의 단계 [0 ~ +4]만큼 상승", 4, 0, 100, 0, 0.2093),
                new Advice_Element($"선택한 효과의 단계 [0 ~ +4]만큼 상승", choice_num, 0, 100, 0, 0.07875),
                ///////////Element///////////////////////////////////////////////////////////////////////////////////////////////////
                new Advice_Element($"{selectedElixirs[0].name} 효과의 단계 25% 확률로 3 상승", 0, 0, 0, 0, 0.9791),
                new Advice_Element($"{selectedElixirs[1].name} 효과의 단계 25% 확률로 3 상승", 1, 0, 0, 0, 0.9791),
                new Advice_Element($"{selectedElixirs[2].name} 효과의 단계 25% 확률로 3 상승", 2, 0, 0, 0, 0.9791),
                new Advice_Element($"{selectedElixirs[3].name} 효과의 단계 25% 확률로 3 상승", 3, 0, 0, 0, 0.9791),
                new Advice_Element($"{selectedElixirs[4].name} 효과의 단계 25% 확률로 3 상승", 4, 0, 0, 0, 0.9791),
                new Advice_Element($"선택한 효과의 단계 25% 확률로 3 상승", choice_num, 0, 100, 0, 0.3685),
                new Advice_Element($"{selectedElixirs[0].name} 효과의 단계 25% 확률로 4 상승", 0, 0, 0, 0, 0.4196),
                new Advice_Element($"{selectedElixirs[1].name} 효과의 단계 25% 확률로 4 상승", 1, 0, 0, 0, 0.4196),
                new Advice_Element($"{selectedElixirs[2].name} 효과의 단계 25% 확률로 4 상승", 2, 0, 0, 0, 0.4196),
                new Advice_Element($"{selectedElixirs[3].name} 효과의 단계 25% 확률로 4 상승", 3, 0, 0, 0, 0.4196),
                new Advice_Element($"{selectedElixirs[4].name} 효과의 단계 25% 확률로 4 상승", 4, 0, 0, 0, 0.4196),
                new Advice_Element($"선택한 효과의 단계 25% 확률로 4 상승", choice_num, 0, 100, 0, 0.1579),
                new Advice_Element($"{selectedElixirs[0].name} 효과의 단계 50% 확률로 2 상승", 0, 0, 0, 0, 0.7037),
                new Advice_Element($"{selectedElixirs[1].name} 효과의 단계 50% 확률로 2 상승", 1, 0, 0, 0, 0.7037),
                new Advice_Element($"{selectedElixirs[2].name} 효과의 단계 50% 확률로 2 상승", 2, 0, 0, 0, 0.7037),
                new Advice_Element($"{selectedElixirs[3].name} 효과의 단계 50% 확률로 2 상승", 3, 0, 0, 0, 0.7037),
                new Advice_Element($"{selectedElixirs[4].name} 효과의 단계 50% 확률로 2 상승", 4, 0, 0, 0, 0.7037),
                new Advice_Element($"선택한 효과의 단계 50% 확률로 2 상승", choice_num, 0, 100, 0, 0.2648),
                new Advice_Element($"{selectedElixirs[0].name} 효과의 단계 50% 확률로 3 상승", 0, 0, 0, 0, 0.3016),
                new Advice_Element($"{selectedElixirs[1].name} 효과의 단계 50% 확률로 3 상승", 1, 0, 0, 0, 0.3016),
                new Advice_Element($"{selectedElixirs[2].name} 효과의 단계 50% 확률로 3 상승", 2, 0, 0, 0, 0.3016),
                new Advice_Element($"{selectedElixirs[3].name} 효과의 단계 50% 확률로 3 상승", 3, 0, 0, 0, 0.3016),
                new Advice_Element($"{selectedElixirs[4].name} 효과의 단계 50% 확률로 3 상승", 4, 0, 0, 0, 0.3016),
                new Advice_Element($"선택한 효과의 단계 50% 확률로 3 상승", choice_num, 0, 100, 0, 0.1135),
                new Advice_Element($"{selectedElixirs[0].name} 효과의 단계 75% 확률로 1 상승", 0, 0, 0, 0, 0.7037),
                new Advice_Element($"{selectedElixirs[1].name} 효과의 단계 75% 확률로 1 상승", 1, 0, 0, 0, 0.7037),
                new Advice_Element($"{selectedElixirs[2].name} 효과의 단계 75% 확률로 1 상승", 2, 0, 0, 0, 0.7037),
                new Advice_Element($"{selectedElixirs[3].name} 효과의 단계 75% 확률로 1 상승", 3, 0, 0, 0, 0.7037),
                new Advice_Element($"{selectedElixirs[4].name} 효과의 단계 75% 확률로 1 상승", 4, 0, 0, 0, 0.7037),
                new Advice_Element($"선택한 효과의 단계 75% 확률로 1 상승", choice_num, 0, 100, 0, 0.2648),
                new Advice_Element($"{selectedElixirs[0].name} 효과의 단계 75% 확률로 2 상승", 0, 0, 0, 0, 0.3016),
                new Advice_Element($"{selectedElixirs[1].name} 효과의 단계 75% 확률로 2 상승", 1, 0, 0, 0, 0.3016),
                new Advice_Element($"{selectedElixirs[2].name} 효과의 단계 75% 확률로 2 상승", 2, 0, 0, 0, 0.3016),
                new Advice_Element($"{selectedElixirs[3].name} 효과의 단계 75% 확률로 2 상승", 3, 0, 0, 0, 0.3016),
                new Advice_Element($"{selectedElixirs[4].name} 효과의 단계 75% 확률로 2 상승", 4, 0, 0, 0, 0.3016),
                new Advice_Element($"선택한 효과의 단계 75% 확률로 2 상승", choice_num, 0, 100, 0, 0.1135),
                ///////////Element///////////////////////////////////////////////////////////////////////////////////////////////////
                new Advice_Element($"임의의 효과 1개의 단계 1 상승", random_num, 0, 100, 0, 0.94),
                new Advice_Element($"임의의 효과 1개의 단계 2 상승", random_num, 0, 100, 0, 0.658),
                new Advice_Element($"임의의 효과 1개의 단계 3 상승", random_num, 0, 100, 0, 0.282),
                new Advice_Element($"최하 단계 효과 단계 1 상승", low_num, 0, 100, 0, 0.94),
                new Advice_Element($"최하 단계 효과 단계 2 상승", low_num, 0, 100, 0, 0.658),
                new Advice_Element($"최하 단계 효과 단계 3 상승", low_num, 0, 100, 0, 0.282),
                new Advice_Element($"최고 단계 효과 단계 1 상승", high_num, 0, 100, 0, 0.705),
                new Advice_Element($"최고 단계 효과 단계 2 상승", high_num, 0, 100, 0, 0.4935),
                new Advice_Element($"최고 단계 효과 단계 3 상승", high_num, 0, 100, 0, 0.2115),
                ///////////Element///////////////////////////////////////////////////////////////////////////////////////////////////
                new Advice_Element($"모든 효과의 단계 뒤섞기", high_num, 0, 100, 0, 1),
                new Advice_Element($"모든 효과의 단계 재분배", high_num, 0, 100, 0, 1.2),
                new Advice_Element($"모든 효과의 단계를 위로 1 슬롯 씩 이동 (첫번째 효과의 단계는 마지막 효과로 이동)", high_num, 0, 100, 0, 1),
                new Advice_Element($"모든 효과의 단계를 아래로 1 슬롯 씩 이동 (마지막 효과의 단계는 첫번째 효과로 이동)", high_num, 0, 100, 0, 1),
                ///////////Element///////////////////////////////////////////////////////////////////////////////////////////////////
                new Advice_Element($"{selectedElixirs[0].name} 효과와 {selectedElixirs[1].name} 효과의 단계 교환", 0, 0, 0, 0, 0.8),
                new Advice_Element($"{selectedElixirs[0].name} 효과와 {selectedElixirs[2].name} 효과의 단계 교환", 0, 0, 0, 0, 0.8),
                new Advice_Element($"{selectedElixirs[0].name} 효과와 {selectedElixirs[3].name} 효과의 단계 교환", 0, 0, 0, 0, 0.8),
                new Advice_Element($"{selectedElixirs[0].name} 효과와 {selectedElixirs[4].name} 효과의 단계 교환", 0, 0, 0, 0, 0.8),
                new Advice_Element($"{selectedElixirs[1].name} 효과와 {selectedElixirs[2].name} 효과의 단계 교환", 0, 0, 0, 0, 0.8),
                new Advice_Element($"{selectedElixirs[1].name} 효과와 {selectedElixirs[3].name} 효과의 단계 교환", 0, 0, 0, 0, 0.8),
                new Advice_Element($"{selectedElixirs[1].name} 효과와 {selectedElixirs[4].name} 효과의 단계 교환", 0, 0, 0, 0, 0.8),
                new Advice_Element($"{selectedElixirs[2].name} 효과와 {selectedElixirs[3].name} 효과의 단계 교환", 0, 0, 0, 0, 0.8),
                new Advice_Element($"{selectedElixirs[2].name} 효과와 {selectedElixirs[4].name} 효과의 단계 교환", 0, 0, 0, 0, 0.8),
                new Advice_Element($"{selectedElixirs[3].name} 효과와 {selectedElixirs[4].name} 효과의 단계 교환", 0, 0, 0, 0, 0.8),
                ///////////Element///////////////////////////////////////////////////////////////////////////////////////////////////
                new Advice_Element($"이번에 연성되는 효과는 2단계 상승", high_num, 0, 100, 0, 0.85),
                new Advice_Element($"이번에 연성되는 효과는 3단계 상승", high_num, 0, 100, 0, 0.595),
                new Advice_Element($"이번에 연성되는 효과는 4단계 상승", high_num, 0, 100, 0, 0.255),
                ///////////Element///////////////////////////////////////////////////////////////////////////////////////////////////
                new Advice_Element($"이번에 연성에 한해 2개의 효과 동시에 연성", high_num, 0, 100, 0, 0.85),
                new Advice_Element($"이번에 연성에 한해 3개의 효과 동시에 연성", high_num, 0, 100, 0, 0.595),
                new Advice_Element($"이번에 연성에 한해 4개의 효과 동시에 연성", high_num, 0, 100, 0, 0.255),
                new Advice_Element($"다른 조언 보기 횟수 1회 증가", high_num, 0, 100, 0, 1.4),
                new Advice_Element($"다른 조언 보기 횟수 2회 증가", high_num, 0, 100, 0, 0.6),
                new Advice_Element($"이번 연성에 한해 비용 100% 감소", high_num, 0, 100, 0, 4.06),
                new Advice_Element($"이후 모든 연성에서 비용 50% 감소", high_num, 0, 100, 0, 1.74)
        #endregion
        };

        static Elixir_List elixirList = new Elixir_List();

        //조언을 선택하여 적용하는 메서드
        public static void ApplyAdvice()
        {
            // 랜덤한 3개의 조언 선택
            List<Advice_Element> pickedAdvice = Advice_List.PickRandomAdvice();

            if(Program.advice_Reroll < 1)
            {
                Console.SetCursorPosition(100, 37);
                Console.WriteLine("※교환 기회를 전부 소진하였습니다.");
            }

            Console.SetCursorPosition(8, 37);
            Console.WriteLine("선택할 조언을 고르세요:");

            for (int i = 0; i < pickedAdvice.Count; i++)
            {
                Console.SetCursorPosition(8, 38 + i);
                Console.WriteLine($"{i + 1}. {pickedAdvice[i].name}");
            }

            int choice;
            while (true)
            {
                Console.SetCursorPosition(100, 39);
                Console.Write("번호 입력: ");
                string input = Console.ReadLine();

                if(Program.advice_Reroll > 0)
                {
                    if (int.TryParse(input, out choice) && choice >= 1 && choice <= pickedAdvice.Count || choice == 4)
                    {
                        break;
                    }
                }
                else
                {
                    if (int.TryParse(input, out choice) && choice >= 1 && choice <= pickedAdvice.Count)
                    {
                        break;
                    }
                }
                

                Console.SetCursorPosition(111, 39);
                Console.Write(new string(' ', 10));

                Console.SetCursorPosition(100, 38);
                Console.WriteLine("올바른 번호를 입력하세요.");
            }

            if (choice == 4)
            {
                Console.SetCursorPosition(3, 37);
                Console.Write(new string(' ', 140));
                Console.SetCursorPosition(3, 38);
                Console.Write(new string(' ', 140));
                Console.SetCursorPosition(3, 39);
                Console.Write(new string(' ', 140));
                Console.SetCursorPosition(3, 40);
                Console.Write(new string(' ', 140));

                Program.advice_Reroll--;

                Console.SetCursorPosition(109, 29);
                Console.Write(new string(' ', 30));

                Console.SetCursorPosition(109, 29);
                Console.Write($"◎ 조언 교환(숫자 4를 입력): {Program.advice_Reroll}회");

                ApplyAdvice();
            }
            else
            {
                Advice_Element selectedAdvice = pickedAdvice[choice - 1];

                if (selectedAdvice != null)
                {
                    // ApplyAdviceEffect 메소드를 통해 조언 효과 적용
                    ApplyAdviceEffect(selectedAdvice);
                }
            }
        }

        //조언 확률에 의거하여 뽑는 메서드
        public static List<Advice_Element> PickRandomAdvice()
        {
            Random random = new Random();
            List<Advice_Element> weightedList = new List<Advice_Element>();
            List<Advice_Element> notOverlap = new List<Advice_Element>();  // 중복 방지를 위한 리스트


            // 각 조언의 확률을 반영하여 리스트에 추가
            foreach (var advice in advice_array)
            {
                int weight = (int)(advice.probability * 100);
                for (int i = 0; i < weight; i++)
                {
                    weightedList.Add(advice);
                }
            }

            // 가중치를 반영하여 랜덤으로 3개 선택
            List<Advice_Element> shuffled = new List<Advice_Element>(weightedList);
            shuffled.Sort((a, b) => random.Next(-1, 2)); // 랜덤 섞기

            foreach (var advice in shuffled)
            {
                if (notOverlap.Count == 3) break;

                if (!notOverlap.Contains(advice))// 중복 방지
                {
                    notOverlap.Add(advice);
                }
            }

            return notOverlap;
        }

#region 조언 효과 적용
        public static void ApplyAdviceEffect(Advice_Element advice)
        {
            int Opportunities = Program.opportunities;

            double[] temp = new double[5];

            if (advice.name.Contains("이번 연성") && !(advice.name.Contains("선택한")) && advice.name.Contains("연성 확률"))
            {           
                for(int i = 0; i < selectedElixirs.Count; i++)
                {
                    temp[i] = selectedElixirs[i].choice_probability;
                }

                int selectedElixerIndex = advice.num;  // 선택된 엘릭서 인덱스
                selectedElixirs[selectedElixerIndex].choice_probability += advice.success_probability;  // 확률 증가

                // 나머지 엘릭서들의 확률을 균등하게 배분
                double remainingProbability = (100 - (selectedElixirs[selectedElixerIndex].choice_probability)) / 4;
                for (int i = 0; i < selectedElixirs.Count; i++)
                {
                    if (i != selectedElixerIndex)
                    {
                        selectedElixirs[i].choice_probability = remainingProbability;
                    }
                }

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();

                for (int i = 0; i < selectedElixirs.Count; i++)
                {
                    selectedElixirs[i].choice_probability = temp[i];
                }
            }

            else if (advice.name.Contains("이번 연성") && advice.name.Contains("선택한") && advice.name.Contains("연성 확률"))
            {
                for (int i = 0; i < selectedElixirs.Count; i++)
                {
                    temp[i] = selectedElixirs[i].choice_probability;
                }

                Console.SetCursorPosition(100, 39);
                Console.Write(new string(' ', 30));

                Console.SetCursorPosition(100, 38);
                Console.Write("(위에서 부터 1번)");          
                Console.SetCursorPosition(100, 39);
                Console.Write("엘릭서 번호 선택: ");

                int choice;
                while (true)
                {
                    //Console.Write("번호 입력: ");
                    string input = Console.ReadLine();
                    int.TryParse(input, out choice);
                    if (choice >= 1 && choice <= selectedElixirs.Count)
                    {
                        break;
                    }
                    Console.SetCursorPosition(3, 39);
                    Console.Write(new string(' ', 130));

                    Console.SetCursorPosition(100, 39);
                    Console.Write("올바른 번호를 입력하세요: ");
                }

                int selectedElixerIndex = choice - 1;
                selectedElixirs[selectedElixerIndex].choice_probability += advice.success_probability;  // 확률 증가

                // 나머지 엘릭서들의 확률을 균등하게 배분
                double remainingProbability = (100 - (selectedElixirs[selectedElixerIndex].choice_probability)) / 4;
                for (int i = 0; i < selectedElixirs.Count; i++)
                {
                    if (i != selectedElixerIndex)
                    {
                        selectedElixirs[i].choice_probability = remainingProbability;
                    }
                }
                

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();

                for (int i = 0; i < selectedElixirs.Count; i++)
                {
                    selectedElixirs[i].choice_probability = temp[i];
                }
            }

            else if (advice.name.Contains("남은 모든") && !(advice.name.Contains("선택한")) && advice.name.Contains("연성 확률"))
            {
                int selectedElixerIndex = advice.num;  // 선택된 엘릭서 인덱스
                selectedElixirs[selectedElixerIndex].choice_probability += advice.success_probability;  // 확률 증가

                // 나머지 엘릭서들의 확률을 균등하게 배분
                double remainingProbability = (100 - (selectedElixirs[selectedElixerIndex].choice_probability)) / 4;
                for (int i = 0; i < selectedElixirs.Count; i++)
                {
                    if (i != selectedElixerIndex)
                    {
                        selectedElixirs[i].choice_probability = remainingProbability;
                    }
                }

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains("남은 모든") && advice.name.Contains("선택한") && advice.name.Contains("연성 확률"))
            {
                Console.SetCursorPosition(100, 39);
                Console.Write(new string(' ', 30));

                Console.SetCursorPosition(100, 38);
                Console.Write("(위에서 부터 1번)");
                Console.SetCursorPosition(100, 39);
                Console.Write("엘릭서 번호 선택: ");

                int choice;
                while (true)
                {
                    //Console.Write("번호 입력: ");
                    string input = Console.ReadLine();
                    int.TryParse(input, out choice);
                    if (choice >= 1 && choice <= selectedElixirs.Count)
                    {
                        break;
                    }
                    Console.SetCursorPosition(3, 39);
                    Console.Write(new string(' ', 130));

                    Console.SetCursorPosition(100, 39);
                    Console.Write("올바른 번호를 입력하세요: ");
                }

                int selectedElixerIndex = choice - 1;
                selectedElixirs[selectedElixerIndex].choice_probability += advice.success_probability;  // 확률 증가

                // 나머지 엘릭서들의 확률을 균등하게 배분
                double remainingProbability = (100 - (selectedElixirs[selectedElixerIndex].choice_probability)) / 4;
                for (int i = 0; i < selectedElixirs.Count; i++)
                {
                    if (i != selectedElixerIndex)
                    {
                        selectedElixirs[i].choice_probability = remainingProbability;
                    }
                }
                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains("남은 모든") && !advice.name.Contains("모든 효과의") && !advice.name.Contains("선택한") && advice.name.Contains("연성 대성공 확률"))
            {
                int selectedElixerIndex = advice.num;  // 선택된 엘릭서 인덱스
                selectedElixirs[selectedElixerIndex].criticalProbability += advice.big_success_probability;  // 확률 증가

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains("남은 모든") && advice.name.Contains("선택한") && advice.name.Contains("연성 대성공 확률"))
            {
                Console.SetCursorPosition(100, 39);
                Console.Write(new string(' ', 30));

                Console.SetCursorPosition(100, 38);
                Console.Write("(위에서 부터 1번)");
                Console.SetCursorPosition(100, 39);
                Console.Write("엘릭서 번호 선택: ");

                int choice;
                while (true)
                {
                    //Console.Write("번호 입력: ");
                    string input = Console.ReadLine();
                    int.TryParse(input, out choice);
                    if (choice >= 1 && choice <= selectedElixirs.Count)
                    {
                        break;
                    }
                    Console.SetCursorPosition(3, 39);
                    Console.Write(new string(' ', 130));

                    Console.SetCursorPosition(100, 39);
                    Console.Write("올바른 번호를 입력하세요: ");
                }

                int selectedElixerIndex = choice - 1;
                selectedElixirs[selectedElixerIndex].criticalProbability += advice.big_success_probability;  // 확률 증가

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains("남은 모든") && advice.name.Contains("모든 효과의") && advice.name.Contains("연성 대성공 확률"))
            {
                for(int i = 0; i < 5; i++) 
                {
                    selectedElixirs[i].criticalProbability += advice.big_success_probability;  // 확률 증가
                }

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains("이번 연성") && !advice.name.Contains("선택한") && advice.name.Contains("효과 연성"))
            {
                for (int i = 0; i < selectedElixirs.Count; i++)
                {
                    temp[i] = selectedElixirs[i].choice_probability;
                }

                int selectedElixerIndex = advice.num;  // 선택된 엘릭서 인덱스
                selectedElixirs[selectedElixerIndex].choice_probability = advice.success_probability;  // 확률 증가

                for (int i = 0; i < selectedElixirs.Count; i++)
                {
                    if (i != selectedElixerIndex)
                    {
                        selectedElixirs[i].choice_probability = 0;
                    }
                }

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();

                for (int i = 0; i < selectedElixirs.Count; i++)
                {
                    selectedElixirs[i].choice_probability = temp[i];
                }
            }

            else if (advice.name.Contains("이번 연성") && advice.name.Contains("선택한") && advice.name.Contains("효과 연성"))
            {
                for (int i = 0; i < selectedElixirs.Count; i++)
                {
                    temp[i] = selectedElixirs[i].choice_probability;
                }

                Console.SetCursorPosition(100, 39);
                Console.Write(new string(' ', 30));

                Console.SetCursorPosition(100, 38);
                Console.Write("(위에서 부터 1번)");
                Console.SetCursorPosition(100, 39);
                Console.Write("엘릭서 번호 선택: ");

                int choice;
                while (true)
                {
                    //Console.Write("번호 입력: ");
                    string input = Console.ReadLine();
                    int.TryParse(input, out choice);
                    if (choice >= 1 && choice <= selectedElixirs.Count)
                    {
                        break;
                    }
                    Console.SetCursorPosition(3, 39);
                    Console.Write(new string(' ', 130));

                    Console.SetCursorPosition(100, 39);
                    Console.Write("올바른 번호를 입력하세요: ");
                }

                int selectedElixerIndex = choice - 1;
                selectedElixirs[selectedElixerIndex].choice_probability = advice.success_probability;  // 확률 증가

                for (int i = 0; i < selectedElixirs.Count; i++)
                {
                    if (i != selectedElixerIndex)
                    {
                        selectedElixirs[i].choice_probability = 0;
                    }
                }

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();

                for (int i = 0; i < selectedElixirs.Count; i++)
                {
                    selectedElixirs[i].choice_probability = temp[i];
                }
            }

            else if (advice.name.Contains("이번 연성") && !advice.name.Contains("선택한") && advice.name.Contains("효과 2단계 연성"))
            {
                for (int i = 0; i < selectedElixirs.Count; i++)
                {
                    temp[i] = selectedElixirs[i].choice_probability;
                }

                int selectedElixerIndex = advice.num;  // 선택된 엘릭서 인덱스
                selectedElixirs[selectedElixerIndex].choice_probability = advice.success_probability;  // 확률 증가

                for (int i = 0; i < selectedElixirs.Count; i++)
                {
                    if (i != selectedElixerIndex)
                    {
                        selectedElixirs[i].choice_probability = 0;
                    }
                }

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
                elixirList.IncreaseElixirFigure();

                for (int i = 0; i < selectedElixirs.Count; i++)
                {
                    selectedElixirs[i].choice_probability = temp[i];
                }
            }

            else if (advice.name.Contains("이번 연성") && advice.name.Contains("선택한") && advice.name.Contains("효과 2단계 연성"))
            {
                for (int i = 0; i < selectedElixirs.Count; i++)
                {
                    temp[i] = selectedElixirs[i].choice_probability;
                }

                Console.SetCursorPosition(100, 39);
                Console.Write(new string(' ', 30));

                Console.SetCursorPosition(100, 38);
                Console.Write("(위에서 부터 1번)");
                Console.SetCursorPosition(100, 39);
                Console.Write("엘릭서 번호 선택: ");

                int choice;
                while (true)
                {
                    //Console.Write("번호 입력: ");
                    string input = Console.ReadLine();
                    int.TryParse(input, out choice);
                    if (choice >= 1 && choice <= selectedElixirs.Count)
                    {
                        break;
                    }
                    Console.SetCursorPosition(3, 39);
                    Console.Write(new string(' ', 130));

                    Console.SetCursorPosition(100, 39);
                    Console.Write("올바른 번호를 입력하세요: ");
                }

                int selectedElixerIndex = choice - 1;
                selectedElixirs[selectedElixerIndex].criticalProbability = advice.big_success_probability;  // 확률 증가

                for (int i = 0; i < selectedElixirs.Count; i++)
                {
                    if (i != selectedElixerIndex)
                    {
                        selectedElixirs[i].choice_probability = 0;
                    }
                }

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
                elixirList.IncreaseElixirFigure();

                for (int i = 0; i < selectedElixirs.Count; i++)
                {
                    selectedElixirs[i].choice_probability = temp[i];
                }
            }

            else if (advice.name.Contains("이번 연성") && advice.name.Contains("기회를 소모하지 않고 연성"))
            {
                Program.opportunities++;
                elixirList.IncreaseElixirFigure();
            }

            else if (!advice.name.Contains("선택한") && advice.name.Contains("효과의 단계") && advice.name.Contains("[0 ~ +2]만큼"))
            {
                Random random = new Random();

                int rand_num = random.Next(3);

                int selectedElixerIndex = advice.num; // 선택된 엘릭서 인덱스
                selectedElixirs[selectedElixerIndex].figure += rand_num;

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains("선택한 효과의 단계") && advice.name.Contains("[0 ~ +2]만큼"))
            {
                Random random = new Random();

                int rand_num = random.Next(3);

                Console.SetCursorPosition(100, 39);
                Console.Write(new string(' ', 30));

                Console.SetCursorPosition(100, 38);
                Console.Write("(위에서 부터 1번)");
                Console.SetCursorPosition(100, 39);
                Console.Write("엘릭서 번호 선택: ");

                int choice;
                while (true)
                {
                    //Console.Write("번호 입력: ");
                    string input = Console.ReadLine();
                    int.TryParse(input, out choice);
                    if (choice >= 1 && choice <= selectedElixirs.Count)
                    {
                        break;
                    }
                    Console.SetCursorPosition(3, 39);
                    Console.Write(new string(' ', 130));

                    Console.SetCursorPosition(100, 39);
                    Console.Write("올바른 번호를 입력하세요: ");
                }

                int selectedElixerIndex = choice - 1;

                selectedElixirs[selectedElixerIndex].figure += rand_num;

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (!advice.name.Contains("선택한") && advice.name.Contains("효과의 단계") && advice.name.Contains("[0 ~ +3]만큼"))
            {
                Random random = new Random();

                int rand_num = random.Next(4);

                int selectedElixerIndex = advice.num; // 선택된 엘릭서 인덱스
                selectedElixirs[selectedElixerIndex].figure += rand_num;

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains("선택한 효과의 단계") && advice.name.Contains("[0 ~ +3]만큼"))
            {
                Random random = new Random();

                int rand_num = random.Next(4);

                Console.SetCursorPosition(100, 39);
                Console.Write(new string(' ', 30));

                Console.SetCursorPosition(100, 38);
                Console.Write("(위에서 부터 1번)");
                Console.SetCursorPosition(100, 39);
                Console.Write("엘릭서 번호 선택: ");

                int choice;
                while (true)
                {
                    //Console.Write("번호 입력: ");
                    string input = Console.ReadLine();
                    int.TryParse(input, out choice);
                    if (choice >= 1 && choice <= selectedElixirs.Count)
                    {
                        break;
                    }
                    Console.SetCursorPosition(3, 39);
                    Console.Write(new string(' ', 130));

                    Console.SetCursorPosition(100, 39);
                    Console.Write("올바른 번호를 입력하세요: ");
                }

                int selectedElixerIndex = choice - 1;

                selectedElixirs[selectedElixerIndex].figure += rand_num;

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (!advice.name.Contains("선택한") && advice.name.Contains("효과의 단계") && advice.name.Contains("[0 ~ +4]만큼"))
            {
                Random random = new Random();

                int rand_num = random.Next(5);

                int selectedElixerIndex = advice.num; // 선택된 엘릭서 인덱스
                selectedElixirs[selectedElixerIndex].figure += rand_num;

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains("선택한 효과의 단계") && advice.name.Contains("[0 ~ +4]만큼"))
            {
                Random random = new Random();

                int rand_num = random.Next(5);

                Console.SetCursorPosition(100, 39);
                Console.Write(new string(' ', 30));

                Console.SetCursorPosition(100, 38);
                Console.Write("(위에서 부터 1번)");
                Console.SetCursorPosition(100, 39);
                Console.Write("엘릭서 번호 선택: ");

                int choice;
                while (true)
                {
                    //Console.Write("번호 입력: ");
                    string input = Console.ReadLine();
                    int.TryParse(input, out choice);
                    if (choice >= 1 && choice <= selectedElixirs.Count)
                    {
                        break;
                    }
                    Console.SetCursorPosition(3, 39);
                    Console.Write(new string(' ', 130));

                    Console.SetCursorPosition(100, 39);
                    Console.Write("올바른 번호를 입력하세요: ");
                }

                int selectedElixerIndex = choice - 1;

                selectedElixirs[selectedElixerIndex].figure += rand_num;

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (!advice.name.Contains("선택한") && advice.name.Contains("효과의 단계") && advice.name.Contains("25% 확률로") && advice.name.Contains("3 상승"))
            {
                Random random = new Random();

                bool isTwentyFive = random.Next(100) < 25;

                if(isTwentyFive)
                {
                    int selectedElixerIndex = advice.num; // 선택된 엘릭서 인덱스
                    selectedElixirs[selectedElixerIndex].figure += 3;
                }

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains("선택한") && advice.name.Contains("25% 확률로") && advice.name.Contains("3 상승"))
            {
                Random random = new Random();

                bool isTwentyFive = random.Next(100) < 25;

                Console.SetCursorPosition(100, 39);
                Console.Write(new string(' ', 30));

                Console.SetCursorPosition(100, 38);
                Console.Write("(위에서 부터 1번)");
                Console.SetCursorPosition(100, 39);
                Console.Write("엘릭서 번호 선택: ");

                int choice;
                while (true)
                {
                    //Console.Write("번호 입력: ");
                    string input = Console.ReadLine();
                    int.TryParse(input, out choice);
                    if (choice >= 1 && choice <= selectedElixirs.Count)
                    {
                        break;
                    }
                    Console.SetCursorPosition(3, 39);
                    Console.Write(new string(' ', 130));

                    Console.SetCursorPosition(100, 39);
                    Console.Write("올바른 번호를 입력하세요: ");
                }

                int selectedElixerIndex = choice - 1;

                if (isTwentyFive)
                {                  
                    selectedElixirs[selectedElixerIndex].figure += 3;
                }

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (!advice.name.Contains("선택한") && advice.name.Contains("효과의 단계") && advice.name.Contains("25% 확률로") && advice.name.Contains("4 상승"))
            {
                Random random = new Random();

                bool isTwentyFive = random.Next(100) < 25;

                if (isTwentyFive)
                {
                    int selectedElixerIndex = advice.num; // 선택된 엘릭서 인덱스
                    selectedElixirs[selectedElixerIndex].figure += 4;
                }

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains("선택한") && advice.name.Contains("25% 확률로") && advice.name.Contains("4 상승"))
            {
                Random random = new Random();

                bool isTwentyFive = random.Next(100) < 25;

                Console.SetCursorPosition(100, 39);
                Console.Write(new string(' ', 30));

                Console.SetCursorPosition(100, 38);
                Console.Write("(위에서 부터 1번)");
                Console.SetCursorPosition(100, 39);
                Console.Write("엘릭서 번호 선택: ");

                int choice;
                while (true)
                {
                    //Console.Write("번호 입력: ");
                    string input = Console.ReadLine();
                    int.TryParse(input, out choice);
                    if (choice >= 1 && choice <= selectedElixirs.Count)
                    {
                        break;
                    }
                    Console.SetCursorPosition(3, 39);
                    Console.Write(new string(' ', 130));

                    Console.SetCursorPosition(100, 39);
                    Console.Write("올바른 번호를 입력하세요: ");
                }

                int selectedElixerIndex = choice - 1;

                if (isTwentyFive)
                {
                    selectedElixirs[selectedElixerIndex].figure += 4;
                }

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (!advice.name.Contains("선택한") && advice.name.Contains("효과의 단계") && advice.name.Contains("50% 확률로") && advice.name.Contains("2 상승"))
            {
                Random random = new Random();

                bool isFifty = random.Next(100) < 50;

                if (isFifty)
                {
                    int selectedElixerIndex = advice.num; // 선택된 엘릭서 인덱스
                    selectedElixirs[selectedElixerIndex].figure += 2;
                }

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains("선택한") && advice.name.Contains("50% 확률로") && advice.name.Contains("2 상승"))
            {
                Random random = new Random();

                bool isFifty = random.Next(100) < 50;

                Console.SetCursorPosition(100, 39);
                Console.Write(new string(' ', 30));

                Console.SetCursorPosition(100, 38);
                Console.Write("(위에서 부터 1번)");
                Console.SetCursorPosition(100, 39);
                Console.Write("엘릭서 번호 선택: ");

                int choice;
                while (true)
                {
                    //Console.Write("번호 입력: ");
                    string input = Console.ReadLine();
                    int.TryParse(input, out choice);
                    if (choice >= 1 && choice <= selectedElixirs.Count)
                    {
                        break;
                    }
                    Console.SetCursorPosition(3, 39);
                    Console.Write(new string(' ', 130));

                    Console.SetCursorPosition(100, 39);
                    Console.Write("올바른 번호를 입력하세요: ");
                }

                int selectedElixerIndex = choice - 1;

                if (isFifty)
                {
                    selectedElixirs[selectedElixerIndex].figure += 2;
                }

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (!advice.name.Contains("선택한") && advice.name.Contains("효과의 단계") && advice.name.Contains("50% 확률로") && advice.name.Contains("3 상승"))
            {
                Random random = new Random();

                bool isFifty = random.Next(100) < 50;

                if (isFifty)
                {
                    int selectedElixerIndex = advice.num; // 선택된 엘릭서 인덱스
                    selectedElixirs[selectedElixerIndex].figure += 3;
                }

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains("선택한") && advice.name.Contains("50% 확률로") && advice.name.Contains("3 상승"))
            {
                Random random = new Random();

                bool isFifty = random.Next(100) < 50;

                Console.SetCursorPosition(100, 39);
                Console.Write(new string(' ', 30));

                Console.SetCursorPosition(100, 38);
                Console.Write("(위에서 부터 1번)");
                Console.SetCursorPosition(100, 39);
                Console.Write("엘릭서 번호 선택: ");

                int choice;
                while (true)
                {
                    //Console.Write("번호 입력: ");
                    string input = Console.ReadLine();
                    int.TryParse(input, out choice);
                    if (choice >= 1 && choice <= selectedElixirs.Count)
                    {
                        break;
                    }
                    Console.SetCursorPosition(3, 39);
                    Console.Write(new string(' ', 130));

                    Console.SetCursorPosition(100, 39);
                    Console.Write("올바른 번호를 입력하세요: ");
                }

                int selectedElixerIndex = choice - 1;

                if (isFifty)
                {
                    selectedElixirs[selectedElixerIndex].figure += 3;
                }

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (!advice.name.Contains("선택한") && advice.name.Contains("효과의 단계") && advice.name.Contains("75% 확률로") && advice.name.Contains("1 상승"))
            {
                Random random = new Random();

                bool isSeventyFive = random.Next(100) < 75;

                if (isSeventyFive)
                {
                    int selectedElixerIndex = advice.num; // 선택된 엘릭서 인덱스
                    selectedElixirs[selectedElixerIndex].figure += 1;
                }

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains("선택한") && advice.name.Contains("75% 확률로") && advice.name.Contains("1 상승"))
            {
                Random random = new Random();

                bool isSeventyFive = random.Next(100) < 75;

                Console.SetCursorPosition(100, 39);
                Console.Write(new string(' ', 30));

                Console.SetCursorPosition(100, 38);
                Console.Write("(위에서 부터 1번)");
                Console.SetCursorPosition(100, 39);
                Console.Write("엘릭서 번호 선택: ");

                int choice;
                while (true)
                {
                    //Console.Write("번호 입력: ");
                    string input = Console.ReadLine();
                    int.TryParse(input, out choice);
                    if (choice >= 1 && choice <= selectedElixirs.Count)
                    {
                        break;
                    }
                    Console.SetCursorPosition(3, 39);
                    Console.Write(new string(' ', 130));

                    Console.SetCursorPosition(100, 39);
                    Console.Write("올바른 번호를 입력하세요: ");
                }

                int selectedElixerIndex = choice - 1;

                if (isSeventyFive)
                {
                    selectedElixirs[selectedElixerIndex].figure += 1;
                }

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (!advice.name.Contains("선택한") && advice.name.Contains("효과의 단계") && advice.name.Contains("75% 확률로") && advice.name.Contains("2 상승"))
            {
                Random random = new Random();

                bool isSeventyFive = random.Next(100) < 75;

                if (isSeventyFive)
                {
                    int selectedElixerIndex = advice.num; // 선택된 엘릭서 인덱스
                    selectedElixirs[selectedElixerIndex].figure += 2;
                }

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains("선택한") && advice.name.Contains("75% 확률로") && advice.name.Contains("2 상승"))
            {
                Random random = new Random();

                bool isSeventyFive = random.Next(100) < 75;

                Console.SetCursorPosition(100, 39);
                Console.Write(new string(' ', 30));

                Console.SetCursorPosition(100, 38);
                Console.Write("(위에서 부터 1번)");
                Console.SetCursorPosition(100, 39);
                Console.Write("엘릭서 번호 선택: ");

                int choice;
                while (true)
                {
                    //Console.Write("번호 입력: ");
                    string input = Console.ReadLine();
                    int.TryParse(input, out choice);
                    if (choice >= 1 && choice <= selectedElixirs.Count)
                    {
                        break;
                    }
                    Console.SetCursorPosition(3, 39);
                    Console.Write(new string(' ', 130));

                    Console.SetCursorPosition(100, 39);
                    Console.Write("올바른 번호를 입력하세요: ");
                }

                int selectedElixerIndex = choice - 1;

                if (isSeventyFive)
                {
                    selectedElixirs[selectedElixerIndex].figure += 2;
                }

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains("임의의 효과") && advice.name.Contains("1 상승"))
            {
                Random random = new Random();

                int isRandomChoice = random.Next(5);

                selectedElixirs[isRandomChoice].figure += 1;

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains("임의의 효과") && advice.name.Contains("2 상승"))
            {
                Random random = new Random();

                int isRandomChoice = random.Next(5);

                selectedElixirs[isRandomChoice].figure += 2;

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains("임의의 효과") && advice.name.Contains("3 상승"))
            {
                Random random = new Random();

                int isRandomChoice = random.Next(5);

                selectedElixirs[isRandomChoice].figure += 3;

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains("최하 단계 효과") && advice.name.Contains("1 상승"))
            {
                //Min(): 리스트에서 가장 낮은 값을 찾음
                int minFigure = selectedElixirs.Min(e => e.figure);
                List<Elixir_Element> lowFigureElixirs = selectedElixirs.Where(e => e.figure == minFigure).ToList();

                for(int i = 0; i < lowFigureElixirs.Count; i++) 
                {
                    lowFigureElixirs[i].figure += 1;
                }

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains("최하 단계 효과") && advice.name.Contains("2 상승"))
            {
                //Min(): 리스트에서 가장 낮은 값을 찾음
                int minFigure = selectedElixirs.Min(e => e.figure);
                List<Elixir_Element> lowFigureElixirs = selectedElixirs.Where(e => e.figure == minFigure).ToList();

                for (int i = 0; i < lowFigureElixirs.Count; i++)
                {
                    lowFigureElixirs[i].figure += 2;
                }

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains("최하 단계 효과") && advice.name.Contains("3 상승"))
            {
                //Min(): 리스트에서 가장 낮은 값을 찾음
                int minFigure = selectedElixirs.Min(e => e.figure);
                List<Elixir_Element> lowFigureElixirs = selectedElixirs.Where(e => e.figure == minFigure).ToList();

                for (int i = 0; i < lowFigureElixirs.Count; i++)
                {
                    lowFigureElixirs[i].figure += 3;
                }

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains("최고 단계 효과") && advice.name.Contains("1 상승"))
            {
                //Max(): 리스트에서 가장 높은 값을 찾음
                int maxFigure = selectedElixirs.Max(e => e.figure);
                List<Elixir_Element> highFigureElixirs = selectedElixirs.Where(e => e.figure == maxFigure).ToList();

                for (int i = 0; i < highFigureElixirs.Count; i++)
                {
                    highFigureElixirs[i].figure += 1;
                }

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains("최고 단계 효과") && advice.name.Contains("2 상승"))
            {
                //Max(): 리스트에서 가장 높은 값을 찾음
                int maxFigure = selectedElixirs.Max(e => e.figure);
                List<Elixir_Element> highFigureElixirs = selectedElixirs.Where(e => e.figure == maxFigure).ToList();

                for (int i = 0; i < highFigureElixirs.Count; i++)
                {
                    highFigureElixirs[i].figure += 2;
                }

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains("최고 단계 효과") && advice.name.Contains("3 상승"))
            {
                //Max(): 리스트에서 가장 높은 값을 찾음
                int maxFigure = selectedElixirs.Max(e => e.figure);
                List<Elixir_Element> highFigureElixirs = selectedElixirs.Where(e => e.figure == maxFigure).ToList();

                for (int i = 0; i < highFigureElixirs.Count; i++)
                {
                    highFigureElixirs[i].figure += 3;
                }

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains("모든 효과의 단계 뒤섞기"))
            {
                Random random = new Random();

                //Select: 컬렉션(List, 배열 등)의 요소를 변환하는 역할 즉, 특정 속성만 추출하거나, 데이터를 변형할 때 주로 사용
                List<int> figures = selectedElixirs.Select(e => e.figure).ToList();

                //섞는 메서드
                void Shuffle<T>(List<T> list)
                {
                    for (int i = list.Count - 1; i > 0; i--)
                    {
                        int j = random.Next(i + 1);
                        (list[i], list[j]) = (list[j], list[i]);
                    }
                }

                Shuffle(figures);

                //섞인 값을 selectedElixirs에 할당
                for (int i = 0; i < selectedElixirs.Count; i++)
                {
                    selectedElixirs[i].figure = figures[i];
                }

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains("모든 효과의 단계 재분배"))
            {
                Random random = new Random();

                int totalFigure = 0;

                for(int i = 0; i < selectedElixirs.Count; i++)
                {
                    totalFigure += selectedElixirs[i].figure;
                }

                //새로운 figure 값 분배할 리스트 생성
                List<int> newFigures = new List<int>();

                //남은 총량을 유지하며 랜덤 값 분배
                int total = totalFigure;
                for (int i = 0; i < selectedElixirs.Count - 1; i++)
                {
                    int ran_figure = random.Next(0, total + 1); // 최소 0부터 배정 가능
                    newFigures.Add(ran_figure);
                    total -= ran_figure;
                }

                //마지막은 남은 값 할당
                newFigures.Add(total);

                //figure 값 적용
                for (int i = 0; i < selectedElixirs.Count; i++)
                {
                    selectedElixirs[i].figure = newFigures[i];
                }

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains("단계를 위로 1 슬롯 씩 이동"))
            {
                int temporarily = selectedElixirs[0].figure;

                selectedElixirs[0].figure = selectedElixirs[1].figure;
                selectedElixirs[1].figure = selectedElixirs[2].figure;
                selectedElixirs[2].figure = selectedElixirs[3].figure;
                selectedElixirs[3].figure = selectedElixirs[4].figure;
                selectedElixirs[4].figure = temporarily;

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains("단계를 아래로 1 슬롯 씩 이동"))
            {
                int temporarily = selectedElixirs[4].figure;

                selectedElixirs[4].figure = selectedElixirs[3].figure;
                selectedElixirs[3].figure = selectedElixirs[2].figure;
                selectedElixirs[2].figure = selectedElixirs[1].figure;
                selectedElixirs[1].figure = selectedElixirs[0].figure;
                selectedElixirs[0].figure = temporarily;

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains($"{selectedElixirs[0].name} 효과와 {selectedElixirs[1].name} 효과의 단계 교환"))
            {
                int temporarily = selectedElixirs[0].figure;

                selectedElixirs[0].figure = selectedElixirs[1].figure;
                selectedElixirs[1].figure = temporarily;

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains($"{selectedElixirs[0].name} 효과와 {selectedElixirs[2].name} 효과의 단계 교환"))
            {
                int temporarily = selectedElixirs[0].figure;

                selectedElixirs[0].figure = selectedElixirs[2].figure;
                selectedElixirs[2].figure = temporarily;

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains($"{selectedElixirs[0].name} 효과와 {selectedElixirs[3].name} 효과의 단계 교환"))
            {
                int temporarily = selectedElixirs[0].figure;

                selectedElixirs[0].figure = selectedElixirs[3].figure;
                selectedElixirs[3].figure = temporarily;

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains($"{selectedElixirs[0].name} 효과와 {selectedElixirs[4].name} 효과의 단계 교환"))
            {
                int temporarily = selectedElixirs[0].figure;

                selectedElixirs[0].figure = selectedElixirs[4].figure;
                selectedElixirs[4].figure = temporarily;

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains($"{selectedElixirs[1].name} 효과와 {selectedElixirs[2].name} 효과의 단계 교환"))
            {
                int temporarily = selectedElixirs[1].figure;

                selectedElixirs[1].figure = selectedElixirs[2].figure;
                selectedElixirs[2].figure = temporarily;

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains($"{selectedElixirs[1].name} 효과와 {selectedElixirs[3].name} 효과의 단계 교환"))
            {
                int temporarily = selectedElixirs[1].figure;

                selectedElixirs[1].figure = selectedElixirs[3].figure;
                selectedElixirs[3].figure = temporarily;

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains($"{selectedElixirs[1].name} 효과와 {selectedElixirs[4].name} 효과의 단계 교환"))
            {
                int temporarily = selectedElixirs[1].figure;

                selectedElixirs[1].figure = selectedElixirs[4].figure;
                selectedElixirs[4].figure = temporarily;

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains($"{selectedElixirs[2].name} 효과와 {selectedElixirs[3].name} 효과의 단계 교환"))
            {
                int temporarily = selectedElixirs[2].figure;

                selectedElixirs[2].figure = selectedElixirs[3].figure;
                selectedElixirs[3].figure = temporarily;

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains($"{selectedElixirs[2].name} 효과와 {selectedElixirs[4].name} 효과의 단계 교환"))
            {
                int temporarily = selectedElixirs[2].figure;

                selectedElixirs[2].figure = selectedElixirs[4].figure;
                selectedElixirs[4].figure = temporarily;

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains($"{selectedElixirs[3].name} 효과와 {selectedElixirs[4].name} 효과의 단계 교환"))
            {
                int temporarily = selectedElixirs[3].figure;

                selectedElixirs[3].figure = selectedElixirs[4].figure;
                selectedElixirs[4].figure = temporarily;

                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains("이번에 연성되는") && advice.name.Contains("2단계"))
            {
                Random random = new Random();

                int isRandomChoice = random.Next(5);

                selectedElixirs[isRandomChoice].figure += 2;
            }

            else if (advice.name.Contains("이번에 연성되는") && advice.name.Contains("3단계"))
            {
                Random random = new Random();

                int isRandomChoice = random.Next(5);

                selectedElixirs[isRandomChoice].figure += 3;
            }

            else if (advice.name.Contains("이번에 연성되는") && advice.name.Contains("4단계"))
            {
                Random random = new Random();

                int isRandomChoice = random.Next(5);

                selectedElixirs[isRandomChoice].figure += 4;
            }

            else if (advice.name.Contains("이번에 연성에 한해") && advice.name.Contains("2개의"))
            {
                Random random = new Random();

                int randomIndex1 = random.Next(5);

                int randomIndex2;
                do
                {
                    randomIndex2 = random.Next(5);
                } while (randomIndex2 == randomIndex1);

                selectedElixirs[randomIndex1].figure += 1;
                selectedElixirs[randomIndex2].figure += 1;
            }

            else if (advice.name.Contains("이번에 연성에 한해") && advice.name.Contains("3개의"))
            {
                Random random = new Random();

                int randomIndex1 = random.Next(5);

                int randomIndex2;
                do
                {
                    randomIndex2 = random.Next(5);
                } while (randomIndex2 == randomIndex1);

                int randomIndex3;
                do
                {
                    randomIndex3 = random.Next(5);
                } while (randomIndex3 == randomIndex2 && randomIndex3 == randomIndex1 && randomIndex2 == randomIndex1);

                selectedElixirs[randomIndex1].figure += 1;
                selectedElixirs[randomIndex2].figure += 1;
                selectedElixirs[randomIndex3].figure += 1;
            }

            else if (advice.name.Contains("이번에 연성에 한해") && advice.name.Contains("4개의"))
            {
                Random random = new Random();

                int randomIndex1 = random.Next(5);

                int randomIndex2;
                do
                {
                    randomIndex2 = random.Next(5);
                } while (randomIndex2 == randomIndex1);

                int randomIndex3;
                do
                {
                    randomIndex3 = random.Next(5);
                } while (randomIndex3 == randomIndex2 && randomIndex3 == randomIndex1 && randomIndex2 == randomIndex1);

                int randomIndex4;
                do
                {
                    randomIndex4 = random.Next(5);
                } while (randomIndex4 == randomIndex3 && randomIndex4 == randomIndex2 && randomIndex4 == randomIndex1 && randomIndex3 == randomIndex2 && randomIndex3 == randomIndex1 && randomIndex2 == randomIndex1);

                selectedElixirs[randomIndex1].figure += 1;
                selectedElixirs[randomIndex2].figure += 1;
                selectedElixirs[randomIndex3].figure += 1;
                selectedElixirs[randomIndex4].figure += 1;
            }

            else if (advice.name.Contains("조언 보기 횟수") && advice.name.Contains("1회"))
            {
                Program.advice_Reroll += 1;
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains("조언 보기 횟수") && advice.name.Contains("2회"))
            {
                Program.advice_Reroll += 2;
                elixirList.IncreaseElixirFigure();
            }

            else if (advice.name.Contains("이번 연성에 한해") && advice.name.Contains("100% 감소"))
            {
                Program.gold += Program.spend_gold;

                elixirList.IncreaseElixirFigure();

            }

            else if (advice.name.Contains("이후 모든 연성에서") && advice.name.Contains("50% 감소"))
            {
                Program.spend_gold = Program.spend_gold/2;

                elixirList.IncreaseElixirFigure();
            }

            
            for(int i = 0; i < selectedElixirs.Count; i++) 
            {
                if (selectedElixirs[i].criticalProbability > 100)
                {
                    selectedElixirs[i].criticalProbability = 100;
                }
            }
        }
        #endregion
        
    }
}
