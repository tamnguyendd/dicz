using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace Dictionary
{
    public static class ConvertMode
    {
        public const string Hiragana = "Hiragana";
        public const string Katakana = "Katakana";
        public const string Romaji = "Romaji";
    }

    public static class JapanseseText
    {
        private static List<string> JapanseText = new List<string>();

        private static void GetJapanseText()
        {
            string root = HttpRuntime.AppDomainAppPath;
            string path = Path.Combine(root, "App_Files\\ja\\");

            using (StreamReader sr = new StreamReader(path + "JapanseText.txt"))
            {
                while (!sr.EndOfStream)
                {
                    string splitMe = sr.ReadLine();
                    JapanseText.Add(splitMe);
                }
            }
        }

        public static string Convert(string text, string convertMode)
        {
            if (!JapanseText.Any())
                GetJapanseText();

            text = text.ToLower();

            string roma = string.Empty;
            string hira = string.Empty;
            string kata = string.Empty;

            foreach (string row in JapanseText)
            {
                var split = row.Split('@');
                roma = split[0];
                hira = split[1];
                kata = split[2];

                switch (convertMode)
                {
                    case ConvertMode.Romaji:
                        text = text.Replace(hira, roma);
                        text = text.Replace(kata, roma.ToUpper());
                        break;
                    case ConvertMode.Hiragana:
                        text = text.Replace(roma, hira);
                        break;
                    case ConvertMode.Katakana:
                        text = text.Replace(roma, kata);
                        break;
                }
            }

            return text;
        }
    }
}