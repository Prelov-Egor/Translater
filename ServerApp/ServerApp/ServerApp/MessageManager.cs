using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace DictionaryServer
{
    public static class MessageManager
    {
        private static readonly string messagesFile =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Messages.txt");

        public static void EnsureMessagesFileExist()
        {
            if (!File.Exists(messagesFile))
                File.WriteAllText(messagesFile, "#sender,message,timestamp,status" + Environment.NewLine);
        }

        public static void AppendMessage(string sender, string message)
        {
            EnsureMessagesFileExist();
            var ts = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            File.AppendAllText(messagesFile, $"{sender},{message},{ts},unread{Environment.NewLine}");
        }

        public static List<string> GetAllMessages()
        {
            EnsureMessagesFileExist();
            // возвращаем все, кроме комментария
            return File.ReadAllLines(messagesFile)
                       .Where(l => !string.IsNullOrWhiteSpace(l) && !l.StartsWith("#"))
                       .ToList();
        }

        public static void MarkAllRead()
        {
            var lines = File.ReadAllLines(messagesFile);
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].StartsWith("#")) continue;
                var p = lines[i].Split(',');
                if (p.Length < 4) continue;
                if (p[3] == "unread")
                {
                    p[3] = "read";
                    lines[i] = string.Join(",", p);
                }
            }
            File.WriteAllLines(messagesFile, lines);
        }

        public static bool DeleteMessage(int index)
        {
            var all = GetAllMessages();
            if (index < 0 || index >= all.Count) return false;
            all.RemoveAt(index);
            // сохраняем обратно вместе с заголовком
            var outLines = new List<string> { "#sender,message,timestamp,status" };
            outLines.AddRange(all);
            File.WriteAllLines(messagesFile, outLines);
            return true;
        }
    }
}
