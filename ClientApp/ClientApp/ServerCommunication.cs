using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;

namespace ClientApp
{
    /// <summary>
    /// Класс для обмена командами с сервером.
    /// Поддерживает динамическую установку IP/порта,
    /// методы Connect/Disconnect и весь остальной функционал.
    /// </summary>
    public static class ServerCommunication
    {
        /// <summary>IP, на котором находится сервер.</summary>
        public static string ServerIp { get; set; } = "127.0.0.1";
        /// <summary>Порт сервера.</summary>
        public static int ServerPort { get; set; } = 5000;

        /// <summary>
        /// Сообщить серверу, что пользователь подключился.
        /// </summary>
        public static void Connect(string userName)
        {
            // Не ждём ответа
            Send($"CONNECT|{userName}");
        }

        /// <summary>
        /// Сообщить серверу, что пользователь отключился.
        /// </summary>
        public static void Disconnect(string userName)
        {
            Send($"DISCONNECT|{userName}");
        }

        /// <summary>
        /// Отправляет одну команду и возвращает ответ.
        /// </summary>
        private static string Send(string cmd)
        {
            try
            {
                using (var client = new TcpClient(ServerIp, ServerPort))
                using (var stream = client.GetStream())
                {
                    var req = Encoding.UTF8.GetBytes(cmd);
                    stream.Write(req, 0, req.Length);

                    var buf = new byte[8192];
                    int read = stream.Read(buf, 0, buf.Length);
                    return Encoding.UTF8.GetString(buf, 0, read);
                }
            }
            catch (Exception ex)
            {
                return "ERROR: " + ex.Message;
            }
        }


        // --- Авторизация / регистрация ---

        public static bool Login(string login, string pass, bool isAdmin)
        {
            var resp = Send($"LOGIN|{login}|{pass}|{(isAdmin ? "admin" : "user")}");
            return resp.Trim().Equals("SUCCESS", StringComparison.OrdinalIgnoreCase);
        }

        public static bool Register(string login, string pass, bool isAdmin)
        {
            var resp = Send($"REGISTER|{login}|{pass}|{(isAdmin ? "admin" : "user")}");
            return resp.Trim().Equals("OK", StringComparison.OrdinalIgnoreCase);
        }

        // --- Сообщения админу ---

        public static void SendMessage(string sender, string msg)
            => Send($"SENDMSG|{sender}|{msg}");

        public static List<string> GetMessages()
        {
            var resp = Send("GETMESSAGES");
            if (resp.Trim().Equals("NO_MESSAGES", StringComparison.OrdinalIgnoreCase))
                return new List<string>();
            return resp
                .Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(l => l.Trim())
                .ToList();
        }

        public static bool DeleteMessage(int idx)
        {
            var resp = Send($"DELETEMSG|{idx}");
            return resp.Trim().Equals("DEL_OK", StringComparison.OrdinalIgnoreCase);
        }

        // --- Переводы ---

        public static string Translate(string term, bool engToRus)
            => Send($"{(engToRus ? "E2R" : "R2E")}|{term}");

        public static List<string> AutoComplete(string prefix, bool engToRus)
        {
            var resp = Send($"AUTOCOMPLETE|{prefix}|{(engToRus ? "eng2rus" : "rus2eng")}");
            if (resp.StartsWith("Ничего", StringComparison.OrdinalIgnoreCase) ||
                resp.StartsWith("INVALID", StringComparison.OrdinalIgnoreCase))
                return new List<string>();
            return resp
                .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .ToList();
        }

        public static List<string> CategorySearch(string category, bool engToRus)
        {
            var resp = Send($"CATEGORY|{category}|{(engToRus ? "eng2rus" : "rus2eng")}");
            if (resp.StartsWith("Ничего", StringComparison.OrdinalIgnoreCase) ||
                resp.StartsWith("INVALID", StringComparison.OrdinalIgnoreCase))
                return new List<string>();
            return resp
                .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .ToList();
        }

        // --- CRUD для терминов (администратор) ---

        public static List<TermEntry> GetAllTerms()
        {
            var resp = Send("GETALLTERMS");
            var list = new List<TermEntry>();
            foreach (var line in resp.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var parts = line.Split(new[] { ',' }, 5);
                if (parts.Length < 5) continue;
                var alts = string.IsNullOrWhiteSpace(parts[2])
                    ? new List<string>()
                    : parts[2].Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                              .Select(a => a.Trim()).ToList();
                list.Add(new TermEntry
                {
                    English = parts[0].Trim(),
                    Russian = parts[1].Trim(),
                    Alternatives = alts,
                    Context = parts[3].Trim(),
                    Category = parts[4].Trim()
                });
            }
            return list;
        }

        public static bool AddTerm(TermEntry e)
        {
            var csv = $"{e.English},{e.Russian},{string.Join(";", e.Alternatives)},{e.Context},{e.Category}";
            var resp = Send("ADDTERM|" + csv);
            return resp.Trim().StartsWith("ADD_OK", StringComparison.OrdinalIgnoreCase);
        }

        public static bool DeleteTerm(string english)
        {
            var resp = Send("DELETETERM|" + english);
            return resp.Trim().StartsWith("DELTERM_OK", StringComparison.OrdinalIgnoreCase);
        }

        public static bool EditTerm(string oldEnglish, TermEntry e)
        {
            var csv = $"{e.English},{e.Russian},{string.Join(";", e.Alternatives)},{e.Context},{e.Category}";
            var resp = Send($"EDITTERM|{oldEnglish}|{csv}");
            return resp.Trim().StartsWith("EDIT_OK", StringComparison.OrdinalIgnoreCase);
        }
    }
}
