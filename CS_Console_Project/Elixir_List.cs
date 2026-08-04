using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CS_Console_Project
{
    public class Elixir_List
    {
        //엘릭서 종류
        Elixir_Element[] elixir_array =
        {
#region 엘릭서 종류
            //공용
            new Elixir_Element(ItemType.Every, "힘/민첩/지능", 6.2506),
            new Elixir_Element(ItemType.Every, "공격력", 6.2506),
            new Elixir_Element(ItemType.Every, "무기 공격력", 6.2506),
            new Elixir_Element(ItemType.Every, "탈출의 달인", 6.2506),
            new Elixir_Element(ItemType.Every, "회피의 달인", 6.2506),
            new Elixir_Element(ItemType.Every, "마나", 6.2506),
            new Elixir_Element(ItemType.Every, "생명의 축복", 6.2506),
            new Elixir_Element(ItemType.Every, "자원의 축복", 6.2506),
            new Elixir_Element(ItemType.Every, "방랑자", 6.2506),
            new Elixir_Element(ItemType.Every, "무력화", 6.2506),
            new Elixir_Element(ItemType.Every, "물약 중독", 6.2506),
            new Elixir_Element(ItemType.Every, "폭발물 달인", 6.2506),
            //투구 전용
            new Elixir_Element(ItemType.Helmet, "행운(질서)", 0.5551),
            new Elixir_Element(ItemType.Helmet, "회심(질서)", 0.5551),
            new Elixir_Element(ItemType.Helmet, "달인(질서)", 0.5551),
            new Elixir_Element(ItemType.Helmet, "강맹(질서)", 0.5551),
            new Elixir_Element(ItemType.Helmet, "칼날 방패(질서)", 0.5551),
            new Elixir_Element(ItemType.Helmet, "선봉대(질서)", 0.5551),
            new Elixir_Element(ItemType.Helmet, "선각자(질서)", 0.5551),
            new Elixir_Element(ItemType.Helmet, "진군(질서)", 0.5551),
            new Elixir_Element(ItemType.Helmet, "신념(질서)", 0.5551),
            //어깨 전용
            new Elixir_Element(ItemType.Shoulder, "보스 피해", 1.2501),
            new Elixir_Element(ItemType.Shoulder, "각성기 피해", 1.2501),
            new Elixir_Element(ItemType.Shoulder, "보호막 강화", 1.2501),
            new Elixir_Element(ItemType.Shoulder, "회복 강화", 1.2501),
            //상의 전용
            new Elixir_Element(ItemType.Top, "최대 생명력", 1.2501),
            new Elixir_Element(ItemType.Top, "받는 피해 감소", 1.2501),
            new Elixir_Element(ItemType.Top, "물리 방어력", 1.2501),
            new Elixir_Element(ItemType.Top, "마법 방어력", 1.2501),
            //하의 전용
            new Elixir_Element(ItemType.Bottom, "치명타 피해", 1.2501),
            new Elixir_Element(ItemType.Bottom, "추가 피해", 1.2501),
            new Elixir_Element(ItemType.Bottom, "아이덴티티 획득", 1.2501),
            new Elixir_Element(ItemType.Bottom, "아군 강화", 1.2501),
            //장갑 전용
            new Elixir_Element(ItemType.Glove, "행운(혼돈)", 0.5551),
            new Elixir_Element(ItemType.Glove, "회심(혼돈)", 0.5551),
            new Elixir_Element(ItemType.Glove, "달인(혼돈)", 0.5551),
            new Elixir_Element(ItemType.Glove, "강맹(혼돈)", 0.5551),
            new Elixir_Element(ItemType.Glove, "칼날 방패(혼돈)", 0.5551),
            new Elixir_Element(ItemType.Glove, "선봉대(혼돈)", 0.5551),
            new Elixir_Element(ItemType.Glove, "선각자(혼돈)", 0.5551),
            new Elixir_Element(ItemType.Glove, "진군(혼돈)", 0.5551),
            new Elixir_Element(ItemType.Glove, "신념(혼돈)", 0.5551)
#endregion
        };

        private List<ItemType> selectedItemTypes = new List<ItemType>(); // 선택된 아이템 타입
        private List<Elixir_Element> selectedEveryElixirs = new List<Elixir_Element>(); // 선택된 Every 엘릭서 리스트
        public static List<Elixir_Element> selectedElixirs = new List<Elixir_Element>(); // 저장된 엘릭서 리스트
        public static int maxSelections = 5; // 최대 선택 개수

        public static int choice_num;
        public static int low_num;
        public static int high_num;
        public static int blank_num;
        public static int random_num;
        public static int every_num;

        private Random random = new Random();

        //엘릭서 선택 메서드
        public List<Elixir_Element> PickElixirs()
        {
            if (selectedElixirs.Count >= maxSelections)
            {
                return new List<Elixir_Element>(); // 더 이상 뽑을 수 없음
            }

            //Where: 필터링(조건을 만족하는 항목)
            // => 람다 표현식: 익명 함수를 정의하는 방법으로 LINQ 메서드에서 특정 조건을 정의할 때 주로 사용
            //ToList(): IEnumerable을 List로 변환
            // 사용자가 선택한 itemType을 제외 (Every는 제외 x)
            List<Elixir_Element> availableElixirs = elixir_array
                .Where(e => e.item_type == ItemType.Every || !selectedItemTypes.Contains(e.item_type))
                .ToList();

            // 이미 선택된 Every 엘릭서는 다시 나오지 않도록 필터링
            availableElixirs = availableElixirs
                .Where(e => !(e.item_type == ItemType.Every && selectedEveryElixirs.Contains(e)))
                .ToList();

            if (availableElixirs.Count == 0)
            {
                return new List<Elixir_Element>();
            }
            else
            {
                // 확률 기반으로 3개 선택
                return RandomElixirsProbability(availableElixirs, 3);
            }
        }

        //엘릭서 확률에 의거하여 뽑는 메서드
        private List<Elixir_Element> RandomElixirsProbability(List<Elixir_Element> availableElixirs, int count)
        {
            List<Elixir_Element> picked = new List<Elixir_Element>();

            for (int i = 0; i < count; i++)
            {
                double totalWeight = availableElixirs.Sum(e => e.probability);
                double rand = random.NextDouble() * totalWeight;
                double cumulative = 0;

                // 엘릭서 리스트를 순회하면서 누적치를 증가시키고, 증가된 누적치가 랜덤보다 높아질 경우 해당 엘릭서를 가져온다.
                foreach (Elixir_Element elixir in availableElixirs)
                {
                    cumulative += elixir.probability;
                    if (rand < cumulative)
                    {
                        picked.Add(elixir);
                        availableElixirs.Remove(elixir); // 중복 방지
                        break;
                    }
                }
            }

            return picked;
        }

        //확률에 의거하여 나온 엘릭서 3개 중 선택하는 메서드
        public void ChooseElixir(Elixir_Element chosen)
        {
            //if (selectedElixirs.Count >= maxSelections)
            //{
            //    return;
            //}

            // 선택한 엘릭서 저장
            selectedElixirs.Add(chosen);

            if (chosen.item_type != ItemType.Every)
            {
                selectedItemTypes.Add(chosen.item_type); // 해당 타입을 선택된 타입 목록에 추가
            }
            else
            {
                selectedEveryElixirs.Add(chosen); // Every 타입 엘릭서는 별도로 저장
            }

            // 엘릭서를 선택한 직후 바로 선택된 엘릭서들을 화면에 출력
            ShowSelectedElixirs();
        }

        //엘릭서 선택이 끝났음을 알려주는 메서드
        public bool IsSelectionComplete()
        {
            return selectedElixirs.Count >= maxSelections;
        }

        //선택한 엘릭서를 보여주는 메서드
        public void ShowSelectedElixirs()
        {
            for (int i = 0; i < selectedElixirs.Count; i++)
            {
                //엘릭서 효과
                Console.SetCursorPosition(111, 2 + 5 * i);
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write($"{selectedElixirs[i].name}");
                Console.ResetColor();
                //엘릭서 타입
                Console.SetCursorPosition(132, 2 + 5 * i);
                Console.Write($"{selectedElixirs[i].Change_String()}");
                //엘릭서 수치
                Console.SetCursorPosition(111, 3 + 5 * i);

                if (selectedElixirs[i].figure == -1)
                {
                    Console.SetCursorPosition(111, 3 + 5 * i);
                    Console.ForegroundColor = ConsoleColor.DarkBlue;
                    Console.Write("▨▨▨▨▨▨▨▨▨▨"); // 봉인된 엘릭서는 이와 같이 표시
                    Console.ResetColor();
                }
                else
                {
                    Console.SetCursorPosition(111, 3 + 5 * i);
                    for (int j = 0; j < selectedElixirs[i].figure; j++)
                    {
                        Console.Write("■");
                    }
                    for (int j = 0; j < 10 - selectedElixirs[i].figure; j++)
                    {
                        Console.Write("□");
                    }
                }


                //엘릭서 확률
                Console.SetCursorPosition(98, 3 + 5 * i);
                Console.Write($"확률: {selectedElixirs[i].choice_probability}%");
                //엘릭서 대성공 확률
                Console.SetCursorPosition(127, 4 + 5 * i);
                Console.Write($"대성공 확률: {selectedElixirs[i].criticalProbability}%");

                Console.SetCursorPosition(100, 40);
            }
        }
        //엘릭서 수치 증가
        public void IncreaseElixirFigure()
        {
            //if (selectedElixirs.Count == 0) return;
            Random random = new Random();

            List<Elixir_Element> availableElixirs = selectedElixirs.Where(e => e.figure < 10 && e.figure != -1).ToList();

            double totalWeight = availableElixirs.Sum(e => e.choice_probability);
            double randomValue = random.NextDouble() * totalWeight; // 0 ~ totalWeight 사이 랜덤 값

            double cumulative = 0;
            Elixir_Element selectedElixir = null;

            foreach (Elixir_Element elixir in availableElixirs)
            {
                cumulative += elixir.choice_probability;
                if (randomValue <= cumulative)
                {
                    selectedElixir = elixir;
                    break;
                }
            }

            while(true)
            {
                if (selectedElixir != null && selectedElixir.figure != -1 && selectedElixir.figure != 10)
                {
                    // `criticalProbability`을 기반으로 `figure` 증가
                    bool isCriticalSuccess = random.Next(100) < selectedElixir.criticalProbability;

                    if (isCriticalSuccess)
                    {
                        selectedElixir.figure += 2;
                    }
                    else
                    {
                        selectedElixir.figure += 1;
                    }

                    break;
                }
                else
                {
                    IncreaseElixirFigure();                      
                }
            }
            

            selectedElixir.figure = Math.Min(selectedElixir.figure, 10);
        }
    }
}
