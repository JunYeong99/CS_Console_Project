using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CS_Console_Project
{
    class SealedAdvice_List: Elixir_List
    {
        public static List<SealdAdvice_Element> sealedadvice_array = new List<SealdAdvice_Element>
        {
                new SealdAdvice_Element($"{selectedElixirs[0].name} 효과 봉인", 0, 18.6),
                new SealdAdvice_Element($"{selectedElixirs[1].name} 효과 봉인", 1, 18.6),
                new SealdAdvice_Element($"{selectedElixirs[2].name} 효과 봉인", 2, 18.6),
                new SealdAdvice_Element($"{selectedElixirs[3].name} 효과 봉인", 3, 18.6),
                new SealdAdvice_Element($"{selectedElixirs[4].name} 효과 봉인", 4, 18.6),
                new SealdAdvice_Element($"선택한 효과 봉인 후, 이번 연성에 한해 2개의 효과 동시 연성", choice_num, 2.3333),
                new SealdAdvice_Element($"선택한 효과 봉인 후, 다른 효과 1개의 단계를 1상승", choice_num, 2.3333),
                new SealdAdvice_Element($"선택한 효과 봉인 후, 최하 단계 효과 1개의 단계를 1상승", low_num, 2.3333)
        };

        private static List<SealdAdvice_Element> selectedSealedAdvice = new List<SealdAdvice_Element>();
        static Elixir_List elixirList = new Elixir_List();

        //조언을 선택하여 적용하는 메서드
        public static void ApplySealedAdvice()
        {
            // 랜덤한 3개의 조언 선택
            List<SealdAdvice_Element> pickedSealedAdvice = SealedAdvice_List.PickRandomSealedAdvice();

            if (Program.advice_Reroll < 1)
            {
                Console.SetCursorPosition(100, 37);
                Console.WriteLine("※교환 기회를 전부 소진하였습니다.");
            }

            Console.SetCursorPosition(8, 37);
            Console.WriteLine("선택할 조언을 고르세요:");

            for (int i = 0; i < pickedSealedAdvice.Count; i++)
            {
                Console.SetCursorPosition(8, 38 + i);
                Console.WriteLine($"{i + 1}. {pickedSealedAdvice[i].name}");
            }

            int choice;
            while (true)
            {
                Console.SetCursorPosition(100, 39);
                Console.Write("번호 입력: ");
                string input = Console.ReadLine();
                if (Program.advice_Reroll > 0)
                {
                    if (int.TryParse(input, out choice) && choice >= 1 && choice <= pickedSealedAdvice.Count || choice == 4)
                    {
                        break;
                    }
                }
                else
                {
                    if (int.TryParse(input, out choice) && choice >= 1 && choice <= pickedSealedAdvice.Count)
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

                ApplySealedAdvice();
            }
            else
            {
                SealdAdvice_Element selectedAdvice = pickedSealedAdvice[choice - 1];

                if (selectedAdvice != null)
                {
                    ApplySealedAdvice(selectedAdvice);
                    selectedSealedAdvice.Add(selectedAdvice);
                }
            }
        }

        //조언 확률에 의거하여 뽑는 메서드
        public static List<SealdAdvice_Element> PickRandomSealedAdvice()
        {
            Random random = new Random();
            List<SealdAdvice_Element> weightedList = new List<SealdAdvice_Element>();
            List<SealdAdvice_Element> notOverlap = new List<SealdAdvice_Element>();  // 중복 방지를 위한 리스트
            


            // 각 조언의 확률을 반영하여 리스트에 추가
            foreach (var sealedadvice in sealedadvice_array)
            {
                int weight = (int)(sealedadvice.probability * 100);
                for (int i = 0; i < weight; i++)
                {
                    weightedList.Add(sealedadvice);
                }
            }

            // 가중치를 반영하여 랜덤으로 3개 선택
            List<SealdAdvice_Element> shuffled = new List<SealdAdvice_Element>(weightedList);
            shuffled.Sort((a, b) => random.Next(-1, 2)); // 랜덤 섞기

            foreach (var sealedadvice in shuffled)
            {
                if (notOverlap.Count == 3) break;

                if (!notOverlap.Contains(sealedadvice) && !selectedSealedAdvice.Contains(sealedadvice))
                {
                    notOverlap.Add(sealedadvice);
                }
            }

            return notOverlap;
        }

        public static void ApplySealedAdvice(SealdAdvice_Element sealadvice)
        {
            if (sealadvice.name.Contains("효과 봉인") && !sealadvice.name.Contains("2개의 효과 동시") && !sealadvice.name.Contains("다른 효과 1개의 단계를") && !sealadvice.name.Contains("최하 단계 효과"))
            {
                int selectedElixerIndex = sealadvice.num;  // 선택된 엘릭서 인덱스

                selectedElixirs[selectedElixerIndex].figure = -1;

                List<Elixir_Element> availableElixirs = selectedElixirs
                    .Where((e, index) => index != selectedElixerIndex && e.figure != -1)  // 봉인된 엘릭서는 제외
                    .ToList();

                Clean();
                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                elixirList.IncreaseElixirFigure();
            }

            else if (sealadvice.name.Contains("2개의 효과 동시"))
            {
                Console.SetCursorPosition(100, 39);
                Console.Write(new string(' ', 30));

                Console.SetCursorPosition(100, 36);
                Console.Write("이미 봉인된 번호 선택 시 랜덤으로 선택");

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
              
                Random random = new Random();

                List<Elixir_Element> availableElixirs = selectedElixirs
                    .Where((e, index) => index != selectedElixerIndex)  // 해당 인덱스를 제외
                    .ToList();

                //만약 선택된 번호가 이미 봉인된 번호라면 랜덤으로 선택
                if (selectedElixirs[selectedElixerIndex].figure == -1)
                {
                    selectedElixerIndex = random.Next(selectedElixirs.Count());
                }

                selectedElixirs[selectedElixerIndex].figure = -1;

                int randomIndex1 = random.Next(availableElixirs.Count);

                while (true)
                {
                    if (selectedElixirs[randomIndex1].figure == -1 || selectedElixirs[randomIndex1].figure == 10)
                    {
                        randomIndex1 = random.Next(availableElixirs.Count);
                    }
                    else
                    {
                        break;
                    }
                }

                int randomIndex2;

                randomIndex2 = random.Next(availableElixirs.Count);

                while (true)
                {
                    if (selectedElixirs[randomIndex1].figure == -1 || selectedElixirs[randomIndex1].figure == 10 || randomIndex2 == randomIndex1)
                    {
                        randomIndex2 = random.Next(availableElixirs.Count);
                    }
                    else
                    {
                        break;
                    }
                }

                Clean();
                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                selectedElixirs[randomIndex1].figure += 1;
                selectedElixirs[randomIndex2].figure += 1;
            }

            else if (sealadvice.name.Contains("다른 효과 1개의 단계를"))
            {
                Console.SetCursorPosition(100, 39);
                Console.Write(new string(' ', 30));

                Console.SetCursorPosition(100, 36);
                Console.Write("이미 봉인된 번호 선택 시 랜덤으로 선택");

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

                Random random = new Random();

                //만약 선택된 번호가 이미 봉인된 번호라면 랜덤으로 선택
                if (selectedElixirs[selectedElixerIndex].figure == -1)
                {
                    selectedElixerIndex = random.Next(selectedElixirs.Count());
                }

                selectedElixirs[selectedElixerIndex].figure = -1;

                List<Elixir_Element> availableElixirs = selectedElixirs
                    .Where((e, index) => index != selectedElixerIndex)  // 해당 인덱스를 제외
                    .ToList();
                
                int isRandomChoice = random.Next(availableElixirs.Count);

                while(true)
                {
                    if (selectedElixirs[isRandomChoice].figure == -1 || selectedElixirs[isRandomChoice].figure == 10)
                    {
                        isRandomChoice = random.Next(availableElixirs.Count);
                    }
                    else
                    { 
                        break;
                    }
                }
                
                Clean();
                elixirList.ShowSelectedElixirs();
                Console.ReadKey();
                selectedElixirs[isRandomChoice].figure += 1;
            }

            else if (sealadvice.name.Contains("최하 단계 효과"))
            {
                Console.SetCursorPosition(100, 39);
                Console.Write(new string(' ', 30));

                Console.SetCursorPosition(100, 36);
                Console.Write("이미 봉인된 번호 선택 시 랜덤으로 선택");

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

                Random random = new Random();

                //만약 선택된 번호가 이미 봉인된 번호라면 랜덤으로 선택
                if (selectedElixirs[selectedElixerIndex].figure == -1)
                {
                    selectedElixerIndex = random.Next(selectedElixirs.Count());
                }

                selectedElixirs[selectedElixerIndex].figure = -1;

                List<Elixir_Element> availableElixirs = selectedElixirs
                    .Where((e, index) => index != selectedElixerIndex)  // 해당 인덱스를 제외
                    .ToList();

                int minFigure = availableElixirs.Min(e => e.figure);

                List<Elixir_Element> lowFigureElixirs = availableElixirs.Where(e => e.figure == minFigure && e.figure > 0).ToList();

                Clean();
                elixirList.ShowSelectedElixirs();
                Console.ReadKey();

                for (int i = 0; i < lowFigureElixirs.Count; i++)
                {
                    lowFigureElixirs[i].figure += 1;
                }
            }
        }

        public static void Clean()
        {
            for (int i = 0; i < 5; i++)
            {
                Console.SetCursorPosition(98, 2 + 5 * i);
                Console.Write(new string(' ', 45));

                Console.SetCursorPosition(98, 3 + 5 * i);
                Console.Write(new string(' ', 45));

                Console.SetCursorPosition(98, 4 + 5 * i);
                Console.Write(new string(' ', 45));
            }
        }
    }
}
