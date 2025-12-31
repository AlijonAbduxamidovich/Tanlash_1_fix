using System;
namespace Tanlash1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //String ustida amallar
            //String tipida(string str) qiymat berilgan. Consoleda int tipidagi qiymat kiriting. Agar bu son str ning uzunligidan katta bo’lsa, str ni katta harflarga o’giring, aks holda kichik harflarga o’giring.
            //Input: x = 13, str =”teLefOn”
            //Output: “TELEFON”
            // ---------------
            // Input: x = 4, str =”komPyuter”
            // Output: “kompyuter”

            int X = int.Parse(Console.ReadLine());
            string str = Console.ReadLine();
            if (X > str.Length) str = str.ToUpper();
            else if (X < str.Length) str = str.ToLower();
            Console.WriteLine(str);

            //2. Quyida ternary operator bilan ifodalandan qiymatni if-else yordamida ifodalang.

            int x = 15;
            int y = 10;
            string result;
            if (x > y) result = "x is greater than y";
            else if (x < y) result = "x is less than y";
            else if (x == y) result = "x is equal to y";
            else result = "x and y are not comparable";
            Console.WriteLine(result);

            //3. Consoleda o’zbek tilida kiritilgan hafta kunini ingliz tiliga o’girib,
            //natijani ekranga chiqaradigan dastur tuzing.Switch expression dan foydalaning!

            string kun = Console.ReadLine();
            string day;
            switch (kun)
            {
                case "dushanba": day = "Monday"; break;
                case "seshanba": day = "Tuesday"; break;
                case "chorshanba": day = "Wednesday"; break;
                case "payshanba": day = "Thursday"; break;
                case "juma": day = "Thursday"; break;
                case "shanba": day = "Saturday"; break;
                case "yakshanba": day = "Sunday"; break;
                default: day = "xato kiritilgan so'z!"; break;
            }
            Console.WriteLine(day);
        }
    }
}



