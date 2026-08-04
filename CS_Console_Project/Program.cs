using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CS_Console_Project
{
    class Program
    {
        public static int opportunities;

        public static int gold;
        public static int spend_gold;

        public static int advice_Reroll;

        static void Main(string[] args)
        {
            Console.SetWindowSize(150, 50);

            #region 현자
            Console.SetCursorPosition(0, 1);
            Console.Write("┌──────────────────────────────────────────────────────────────────────────────────────────────┐");
            for(int i = 2; i < 25; i++)
            {
                Console.SetCursorPosition(0, i);
                Console.Write("│                                                                                              │");
            }
            Console.SetCursorPosition(0, 25);
            Console.Write("└──────────────────────────────────────────────────────────────────────────────────────────────┘");

            int n = 15;
            //연성술사
            Console.SetCursorPosition(n, 2);
            Console.Write("                             ,                              ");
            Console.SetCursorPosition(n, 3);
            Console.Write("                           ,~;~,                            ");
            Console.SetCursorPosition(n, 4);
            Console.Write("        ,:~~,             .:*!;~,               .,~,        ");
            Console.SetCursorPosition(n, 5);
            Console.Write("      .:;==*:,.          .,*;~::,.             ,-:!!,       ");
            Console.SetCursorPosition(n, 6);
            Console.Write("      .-==*!:.           .,*!;!;-.           .,:!!!*!~      ");
            Console.SetCursorPosition(n, 7);
            Console.Write("       -=*!;-,,           ,!;;;;~            .-;!;:;!;      ");
            Console.SetCursorPosition(n, 8);
            Console.Write("       ,!!!*!:,            ;!;;!-            ~!=!:-~*!      ");
            Console.SetCursorPosition(n, 9);
            Console.Write("        .*!;;~,           ,**;*;*,         .~;*!!*~~*!      ");
            Console.SetCursorPosition(n, 10);
            Console.Write("         ,;;;-            ,=*!!;*:         .-*=*;:~!=!      ");
            Console.SetCursorPosition(n, 11);
            Console.Write("        ,,!!!;-           ~==*!!!*         ,:==*!:~~*;      ");
            Console.SetCursorPosition(n, 12);
            Console.Write("        ,,=**;!,   ,-     $!=*!!*;         -!=**!:;!=!,     ");
            Console.SetCursorPosition(n, 13);
            Console.Write("         :$****:,~.~~    ,=!==!:*;:~,      -**!!=!*!*!,     ");
            Console.SetCursorPosition(n, 14);
            Console.Write("      ~;;=$*==*!!*;!;. .-:=***~,;*=*!:,   .-=*;*=;=~=;      ");
            Console.SetCursorPosition(n, 15);
            Console.Write("     :=*=$=***~;!*!$$:~!**=:**~,!$$=$=*!:,.:!!!$=!===!      ");
            Console.SetCursorPosition(n, 16);
            Console.Write("     ;=!:==!*!:*:~$$$$=$$*=~!;~:*=$$$$$$$-.,-!**;=$$*,.     ");
            Console.SetCursorPosition(n, 17);
            Console.Write("     ~=$=***;~!*.#$*:$$$##$=!::=!$##$$###*!!:!*,-!*:*====~  ");
            Console.SetCursorPosition(n, 18);
            Console.Write("     :*$#=*=#*!!###=;=$$=$#*=;:*=$$####!*!*$=*!=;~,~;===$~  ");
            Console.SetCursorPosition(n, 19);
            Console.Write("     ;!=#=!$#=*!###=~;$#$*$*=*;*$==#$$$;-*==$=!;=$~=$==$=~  ");
            Console.SetCursorPosition(n, 20);
            Console.Write("    ~=!=#$=$$#!$##$=:;=$$$$!**=$$*!$$=**-!===$*;=!:;;!==!-  ");
            Console.SetCursorPosition(n, 21);
            Console.Write("    !#=$$$*$$#*$###*!!!*===*!!$#=:=$$!;=::===!!;;;-~,:*!~,  ");
            Console.SetCursorPosition(n, 22);
            Console.Write("   ,*#*$#$=$$#$####***!:*$==*!$#=;=#$=***:**=!-~--~~:;!;!-..");
            Console.SetCursorPosition(n, 23);
            Console.Write("   ~$#=$###########$*!;!$*$!=*=$!=$@#$=**;*!=$*:,,~:-***=-..");
            Console.SetCursorPosition(n, 24);
            Console.Write("  -*####@$$#$##@=$##*!!;#=#$=*!=~==###===!!;;$$!:~;;;****;,.");

            //문장 사이마다 블링크 넣는 방법
            //Console.Write(string.Join(" ", "........................................".ToArray()));

            #endregion

            #region 엘릭서 종류 5개
            Console.SetCursorPosition(96, 1);
            Console.Write("┌───────────────────────────────────────────────┐");
            Console.SetCursorPosition(96, 2);
            Console.Write("│                                               │");
            Console.SetCursorPosition(96, 3);
            Console.Write("│                                               │");
            Console.SetCursorPosition(96, 4);
            Console.Write("│                                               │");
            Console.SetCursorPosition(96, 5);
            Console.Write("└───────────────────────────────────────────────┘");
            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            Console.SetCursorPosition(96, 6);
            Console.Write("┌───────────────────────────────────────────────┐");
            Console.SetCursorPosition(96, 7);
            Console.Write("│                                               │");
            Console.SetCursorPosition(96, 8);
            Console.Write("│                                               │");
            Console.SetCursorPosition(96, 9);
            Console.Write("│                                               │");
            Console.SetCursorPosition(96, 10);
            Console.Write("└───────────────────────────────────────────────┘");
            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            Console.SetCursorPosition(96, 11);
            Console.Write("┌───────────────────────────────────────────────┐");
            Console.SetCursorPosition(96, 12);
            Console.Write("│                                               │");
            Console.SetCursorPosition(96, 13);
            Console.Write("│                                               │");
            Console.SetCursorPosition(96, 14);
            Console.Write("│                                               │");
            Console.SetCursorPosition(96, 15);
            Console.Write("└───────────────────────────────────────────────┘");
            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            Console.SetCursorPosition(96, 16);
            Console.Write("┌───────────────────────────────────────────────┐");
            Console.SetCursorPosition(96, 17);
            Console.Write("│                                               │");
            Console.SetCursorPosition(96, 18);
            Console.Write("│                                               │");
            Console.SetCursorPosition(96, 19);
            Console.Write("│                                               │");
            Console.SetCursorPosition(96, 20);
            Console.Write("└───────────────────────────────────────────────┘");
            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            Console.SetCursorPosition(96, 21);
            Console.Write("┌───────────────────────────────────────────────┐");
            Console.SetCursorPosition(96, 22);
            Console.Write("│                                               │");
            Console.SetCursorPosition(96, 23);
            Console.Write("│                                               │");
            Console.SetCursorPosition(96, 24);
            Console.Write("│                                               │");
            Console.SetCursorPosition(96, 25);
            Console.Write("└───────────────────────────────────────────────┘");
            #endregion

            #region 조언 3개
            Console.SetCursorPosition(0, 26);
            Console.Write("┌──────────────────────────────┐┌──────────────────────────────┐┌──────────────────────────────┐");
            Console.SetCursorPosition(0, 27);
            Console.Write("│ 1.                           ││ 2.                           ││ 3.                           │");
            for (int i = 28; i < 32; i++)
            {
                Console.SetCursorPosition(0, i);
                Console.Write("│                              ││                              ││                              │");
            }
            Console.SetCursorPosition(0, 32);
            Console.Write("└──────────────────────────────┘└──────────────────────────────┘└──────────────────────────────┘");
            #endregion

            #region 남은 연성 기회 / 조언 교환 / 골드
            Console.SetCursorPosition(96, 26);
            Console.Write("┌───────────────────────────────────────────────┐");
            for(int i = 27; i < 32; i++)
            {
                Console.SetCursorPosition(96, i);
                Console.Write("│                                               │");
            }
            Console.SetCursorPosition(96, 32);
            Console.Write("└───────────────────────────────────────────────┘");
            #endregion

            #region ReadLine
            Console.SetCursorPosition(0, 33);
            Console.Write("┌───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┐");
            for(int i = 34; i < 45; i++)
            {
                Console.SetCursorPosition(0, i);
                Console.Write("│                                                                                                                                               │");
            }
            Console.SetCursorPosition(0, 45);
            Console.Write("└───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┘");
            #endregion

            opportunities = 14; // 연성 기회의 초기값

            gold = 5000000;
            spend_gold = 1000;

            advice_Reroll = 2;
            

            Elixir_List elixirList = new Elixir_List();

            

            while (opportunities > 0)
            {              
                Console.SetCursorPosition(109, 27);
                Console.Write($"◎ 연성 기회: {opportunities}회");
                Console.SetCursorPosition(109, 29);
                Console.Write($"◎ 조언 교환(숫자 4를 입력): {advice_Reroll}회");
                Console.SetCursorPosition(109, 31);
                Console.Write($"◎ 보유 골드: {gold} G");

                List<Elixir_Element> pickedElixirs = elixirList.PickElixirs();

                if (elixirList.IsSelectionComplete())
                {
                    elixirList.ShowSelectedElixirs();

                    if (opportunities > 3)
                    {
                        #region 2025-02-25
                        Console.SetCursorPosition(10, 28);
                        Console.Write("┏┓ ┏┓ ┏┓ ┏┓");
                        Console.SetCursorPosition(10, 29);
                        Console.Write("┏┛ ┃┃ ┏┛ ┗┓");
                        Console.SetCursorPosition(10, 30);
                        Console.Write("┗┛ ┗┛ ┗┛ ┗┛");

                        Console.SetCursorPosition(45, 28);
                        Console.Write(" ┏┓ ┏┓");
                        Console.SetCursorPosition(45, 29);
                        Console.Write(" ┃┃ ┏┛ ");
                        Console.SetCursorPosition(45, 30);
                        Console.Write(" ┗┛ ┗┛ ");

                        Console.SetCursorPosition(77, 28);
                        Console.Write(" ┏┓ ┏┓");
                        Console.SetCursorPosition(77, 29);
                        Console.Write(" ┏┛ ┗┓");
                        Console.SetCursorPosition(77, 30);
                        Console.Write(" ┗┛ ┗┛");
                        #endregion

                        Advice_List.ApplyAdvice();
                    }
                    else
                    {
                        #region 2025-02-25
                        Console.SetCursorPosition(10, 28);
                        Console.Write("┏┓ ┏┓ ┏┓ ┏┓");
                        Console.SetCursorPosition(10, 29);
                        Console.Write("┏┛ ┃┃ ┏┛ ┗┓");
                        Console.SetCursorPosition(10, 30);
                        Console.Write("┗┛ ┗┛ ┗┛ ┗┛");

                        Console.SetCursorPosition(45, 28);
                        Console.Write(" ┏┓ ┏┓");
                        Console.SetCursorPosition(45, 29);
                        Console.Write(" ┃┃ ┣┫ ");
                        Console.SetCursorPosition(45, 30);
                        Console.Write(" ┗┛ ┗┛ ");

                        Console.SetCursorPosition(77, 28);
                        Console.Write("  ┓ ┏┓");
                        Console.SetCursorPosition(77, 29);
                        Console.Write("  ┃  ┫");
                        Console.SetCursorPosition(77, 30);
                        Console.Write("  ┻ ┗┛");
                        #endregion

                        SealedAdvice_List.ApplySealedAdvice();
                    }

                    gold -= spend_gold;
                    opportunities--;
                }
                else
                {
                    for (int i = 0; i < pickedElixirs.Count; i++)
                    {
                        int length = 0;
                        #region 1번 엘릭서
                        if (i == 0)
                        {
                            length = pickedElixirs[i].name.Length + 24;
                            if (length > 31)
                            {
                                Console.SetCursorPosition(2, 29);
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.Write($"{pickedElixirs[i].name}");
                                Console.ResetColor();
                                Console.Write(" 효과를 정제하");
                                Console.SetCursorPosition(2, 30);
                                Console.Write("는건 어때?");
                            }

                            else if (length == 31)
                            {
                                Console.SetCursorPosition(2, 29);
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.Write($"{pickedElixirs[i].name}");
                                Console.ResetColor();
                                Console.Write(" 효과를 정제하는");
                                Console.SetCursorPosition(2, 30);
                                Console.Write("건 어때?");
                            }

                            else if (length > 28)
                            {
                                Console.SetCursorPosition(2, 29);
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.Write($"{pickedElixirs[i].name}");
                                Console.ResetColor();
                                Console.Write(" 효과를 정제하는건");
                                Console.SetCursorPosition(2, 30);
                                Console.Write("어때?");
                            }

                            else if (length > 26)
                            {
                                Console.SetCursorPosition(2, 29);
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.Write($"{pickedElixirs[i].name}");
                                Console.ResetColor();
                                Console.Write(" 효과를 정제하는건 어때");
                                Console.SetCursorPosition(2, 30);
                                Console.Write("?");
                            }

                            else
                            {
                                Console.SetCursorPosition(2, 29);
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.Write($"{pickedElixirs[i].name}");
                                Console.ResetColor();
                                Console.Write(" 효과를 정제하는건 어때?");
                            }
                            Console.SetCursorPosition(12, 31);
                            Console.WriteLine($" ({pickedElixirs[i].Change_String()})");
                        }

                        #endregion

                        #region 2번 엘릭서
                        if (i == 1)
                        {
                            length = pickedElixirs[i].name.Length + 24;
                            if (length > 31)
                            {
                                Console.SetCursorPosition(34, 29);
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.Write($"{pickedElixirs[i].name}");
                                Console.ResetColor();
                                Console.Write(" 효과를 정제하");
                                Console.SetCursorPosition(34, 30);
                                Console.Write("는건 어떤가?");
                            }

                            else if (length == 31)
                            {
                                Console.SetCursorPosition(34, 29);
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.Write($"{pickedElixirs[i].name}");
                                Console.ResetColor();
                                Console.Write(" 효과를 정제하는");
                                Console.SetCursorPosition(34, 30);
                                Console.Write("건 어떤가?");
                            }

                            else if (length > 28)
                            {
                                Console.SetCursorPosition(34, 29);
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.Write($"{pickedElixirs[i].name}");
                                Console.ResetColor();
                                Console.Write(" 효과를 정제하는건");
                                Console.SetCursorPosition(34, 30);
                                Console.Write("어떤가?");
                            }

                            else if (length > 26)
                            {
                                Console.SetCursorPosition(34, 29);
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.Write($"{pickedElixirs[i].name}");
                                Console.ResetColor();
                                Console.Write(" 효과를 정제하는건 어떤");
                                Console.SetCursorPosition(34, 30);
                                Console.Write("가?");
                            }

                            else
                            {
                                Console.SetCursorPosition(34, 29);
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.Write($"{pickedElixirs[i].name}");
                                Console.ResetColor();
                                Console.Write(" 효과를 정제하는건 어떤가");
                                Console.SetCursorPosition(34, 30);
                                Console.Write("?");
                            }



                            Console.SetCursorPosition(45, 31);
                            Console.WriteLine($"({pickedElixirs[i].Change_String()})");
                        }
                        #endregion

                        #region 3번 엘릭서
                        if (i == 2)
                        {
                            length = pickedElixirs[i].name.Length + 24;
                            if (length > 31)
                            {
                                Console.SetCursorPosition(66, 29);
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.Write($"{pickedElixirs[i].name}");
                                Console.ResetColor();
                                Console.Write(" 효과를 정제하");
                                Console.SetCursorPosition(66, 30);
                                Console.Write("는건 어때요?");
                            }

                            else if (length == 31)
                            {
                                Console.SetCursorPosition(66, 29);
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.Write($"{pickedElixirs[i].name}");
                                Console.ResetColor();
                                Console.Write(" 효과를 정제하는");
                                Console.SetCursorPosition(66, 30);
                                Console.Write("건 어때요?");
                            }

                            else if (length > 28)
                            {
                                Console.SetCursorPosition(66, 29);
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.Write($"{pickedElixirs[i].name}");
                                Console.ResetColor();
                                Console.Write(" 효과를 정제하는건");
                                Console.SetCursorPosition(66, 30);
                                Console.Write("어때요?");
                            }

                            else if (length > 26)
                            {
                                Console.SetCursorPosition(66, 29);
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.Write($"{pickedElixirs[i].name}");
                                Console.ResetColor();
                                Console.Write(" 효과를 정제하는건 어때");
                                Console.SetCursorPosition(66, 30);
                                Console.Write("요?");
                            }

                            else
                            {
                                Console.SetCursorPosition(66, 29);
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.Write($"{pickedElixirs[i].name}");
                                Console.ResetColor();
                                Console.Write(" 효과를 정제하는건 어때요");
                                Console.SetCursorPosition(66, 30);
                                Console.Write("?");
                            }



                            Console.SetCursorPosition(77, 31);
                            Console.WriteLine($"({pickedElixirs[i].Change_String()})");
                        }
                        #endregion
                    }

                    Console.SetCursorPosition(8, 39);
                    Console.Write("다음 엘릭서 중 하나를 선택하세요: ");

                    int choice;

                    while (true)
                    {
                        //Console.Write("번호 입력: ");
                        string input = Console.ReadLine();
                        int.TryParse(input, out choice);
                        if (choice >= 1 && choice <= pickedElixirs.Count)
                        {
                            break;
                        }
                        Console.SetCursorPosition(3, 39);
                        Console.Write(new string(' ', 130));

                        Console.SetCursorPosition(8, 39);
                        Console.Write("올바른 번호를 입력하세요: ");
                    }
                    if (Elixir_List.selectedElixirs.Count == 4)
                    {
                        gold -= 500;
                    }

                    elixirList.ChooseElixir(pickedElixirs[choice - 1]);
                }

                #region 콘솔 청소
                //1번째 엘릭서 효과 선택/조언 칸 청소
                Console.SetCursorPosition(2, 28);
                Console.Write(new string(' ', 29));
                Console.SetCursorPosition(2, 29);
                Console.Write(new string(' ', 29));
                Console.SetCursorPosition(2, 30);
                Console.Write(new string(' ', 29));
                Console.SetCursorPosition(2, 31);
                Console.Write(new string(' ', 29));
                //2번째 엘릭서 효과 선택/조언 칸 청소
                Console.SetCursorPosition(34, 28);
                Console.Write(new string(' ', 29));
                Console.SetCursorPosition(34, 29);
                Console.Write(new string(' ', 29));
                Console.SetCursorPosition(34, 30);
                Console.Write(new string(' ', 29));
                Console.SetCursorPosition(34, 31);
                Console.Write(new string(' ', 29));
                //3번째 엘릭서 효과 선택/조언 칸 청소
                Console.SetCursorPosition(66, 28);
                Console.Write(new string(' ', 29));
                Console.SetCursorPosition(66, 29);
                Console.Write(new string(' ', 29));
                Console.SetCursorPosition(66, 30);
                Console.Write(new string(' ', 29));
                Console.SetCursorPosition(66, 31);
                Console.Write(new string(' ', 29));

                //연성 기회 / 조언 횟수 / 보유 골드 청소
                Console.SetCursorPosition(109, 27);
                Console.Write(new string(' ', 30));
                Console.SetCursorPosition(109, 29);
                Console.Write(new string(' ', 30));
                Console.SetCursorPosition(109, 31);
                Console.Write(new string(' ', 30));

                //엘릭서 연성 수치 청소
                if (opportunities != 14)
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

                //대답 청소
                Console.SetCursorPosition(3, 36);
                Console.Write(new string(' ', 140));
                Console.SetCursorPosition(3, 37);
                Console.Write(new string(' ', 140));
                Console.SetCursorPosition(3, 38);
                Console.Write(new string(' ', 140));
                Console.SetCursorPosition(3, 39);
                Console.Write(new string(' ', 140));
                Console.SetCursorPosition(3, 40);
                Console.Write(new string(' ', 140));
                #endregion

            }
            Console.Clear();
            #region 연성 결과 UI
            Console.SetCursorPosition(45, 19);
            Console.Write("┌─────────────────── 연성 결과 ───────────────────┐");

            for (int j = 20; j < 30; j++)
            {
                Console.SetCursorPosition(45, j);
                Console.Write("│                                                 │");
            }

            Console.SetCursorPosition(45, 30);
            Console.Write("└─────────────────────────────────────────────────┘");
            #endregion

            List<Elixir_Element> validElixirs = Elixir_List.selectedElixirs
                .Where(elixir => elixir.figure >= 0)
                .ToList();

            for (int i = 0; i < 2; i++)
            {
                Console.SetCursorPosition(60, 22 + 5 * i);
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write($"{validElixirs[i].name}");
                Console.ResetColor();
                //엘릭서 타입
                Console.SetCursorPosition(80, 22 + 5 * i);
                Console.Write($"{validElixirs[i].Change_String()}");
                //엘릭서 수치
                Console.SetCursorPosition(60, 23 + 5 * i);
                for (int j = 0; j < validElixirs[i].figure; j++)
                {
                    Console.Write("■");
                }
                for (int j = 0; j < 10 - validElixirs[i].figure; j++)
                {
                    Console.Write("□");
                }

                Console.SetCursorPosition(80, 45);

            }
        }
    }
}
