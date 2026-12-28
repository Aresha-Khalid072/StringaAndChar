using System.Text;

namespace StringaAndChar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string color = "Blue";
            foreach(char ch in color)
            {
                Console.WriteLine(ch);
            }


            char[] characterArray = { 'b', 'i', 'r', 't', 'h', ' ', 'd', 'a', 'y' };
            string originalString = "Welcome to , C# Programming";
            string string1 = originalString;
            string string2 = new string(characterArray);
            string string3 = new string(characterArray, 6, 3);
            string string4 = new string('C', 5);
            Console.WriteLine("string1" + string1 + "\n"
                  + "string2 = " + string2 + "\n" +
                     "string3= " + string3 + "\n" +
                     "string4= " + string4 + "\n");
            Console.WriteLine(string4.Length);
            Console.WriteLine(string1.ToLower());
            Console.WriteLine(string1.ToUpper());


            string s1 = "   Testing    ";
            Console.WriteLine(s1.Length);
            string s2 = s1.Trim();
            Console.WriteLine(s2.Length);
            string s3 = s1.TrimStart();
            Console.WriteLine(s3.Length);


            //now for substring
            string s4 = originalString.Substring(5);
            string s5 = originalString.Substring(5, 6);
            Console.WriteLine(s4);
            Console.WriteLine(s5);

            //conatins startwith endwith True False
            Console.WriteLine(string1.Contains("welcome"));
            Console.WriteLine(string1.EndsWith("ing"));


            //indexOf() LastIndexOf()
            Console.WriteLine(string1.IndexOf("m"));
            Console.WriteLine(string1.LastIndexOf("m"));


            //replace, split and join
            string s6 = originalString.Replace("to", "from");
            Console.WriteLine(s6);


            string[] char1 = originalString.Split(' ');
            Console.WriteLine(char1[0]);

            string[] char2 = originalString.Split(',');
            Console.WriteLine(char2[0]);


            string s7 = string.Join("_", string1, string2);
            Console.WriteLine(s7);


            string s8 = string1.Insert(5, "test");
            Console.WriteLine(s8);


            string s9 = string1.Remove(6);
            Console.WriteLine(s9);
            string s10 = string1.Remove(7, 5);
            Console.WriteLine(s10);



            string s11 = "cdef";
            string s12 = "lmonp";
            string s13 = "cdef";
            string s14 = "abc";
            Console.WriteLine(s11.CompareTo(s12));
            Console.WriteLine(s11.CompareTo(s13));
            Console.WriteLine(string.Compare(s11, s14));
            Console.WriteLine(s11.Equals(s12));//False

            //Concat string k saath use kr sktay
            string s15 = string.Concat(s11, s12);
            Console.WriteLine(s15);

            //IsNUllOrEmpty

            string s16 = "";
            Console.WriteLine(string.IsNullOrEmpty(s16));

            string s17 = " ";
            Console.WriteLine(string.IsNullOrWhiteSpace(s17));



            string s18 = @"Welcome
to
UOG";

            Console.WriteLine(s18);

            string s19 = @"C:\Windows\Test.txt";
            Console.WriteLine(s19);

            //can also copmare sensitev and insensitive case letters
            string s20 = "abc";
            string s21 = "ABC";
            Console.WriteLine(s21 == s20);
            Console.WriteLine(s20.Equals(s21));
            Console.WriteLine(string.Equals(s20, s21, StringComparison.OrdinalIgnoreCase));

            Console.WriteLine(string.Compare(s20, s21, true));//0 means equal and true mean signore

            //mutable hain
            StringBuilder sb = new StringBuilder();
            sb.Append(string1);
            sb.Append(string2);
            Console.WriteLine(sb);


            char ch2 = 'a';
            Console.WriteLine(char.IsDigit(ch2));
            Console.WriteLine(char.IsLetter(ch2));
            Console.WriteLine(char.IsLetterOrDigit(ch2));
            Console.WriteLine(char.IsUpper(ch2));

            char ch3 = '+';
            Console.WriteLine(char.IsSymbol(ch3));
            Console.WriteLine(char.IsPunctuation(ch3));


            char ch4 = ',';
            Console.WriteLine(char.IsPunctuation(ch4));
            







        }
    }
}
