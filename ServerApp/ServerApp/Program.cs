using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace DictionaryServer
{
    class Program
    {
        static readonly string DictionaryPath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "dictionary.txt");
        static DictionaryManager dictManager = new DictionaryManager();

        static void Main(string[] args)
        {
            // Аккаунты
            AccountManager.LoadAccounts();

            // Словарь
            try
            {
                dictManager.LoadFromFile(DictionaryPath);
                Console.WriteLine($"Словарь загружен. Терминов: {dictManager.GetCount()}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка загрузки словаря: " + ex.Message);
                return;
            }

            const int port = 5000;
            var listener = new TcpListener(IPAddress.Any, port);
            listener.Start();
            Console.WriteLine($"Сервер запущен на порту {port}...");

            while (true)
            {
                var client = listener.AcceptTcpClient();
                var ep = client.Client.RemoteEndPoint;
                using (var stream = client.GetStream())
                {
                    try
                    {
                        var buf = new byte[8192];
                        int read = stream.Read(buf, 0, buf.Length);
                        if (read <= 0) continue;

                        var req = Encoding.UTF8.GetString(buf, 0, read).Trim();
                        Console.WriteLine($"[CMD] От {ep}: {req}");

                        var resp = HandleRequest(req, ep);
                        var rb = Encoding.UTF8.GetBytes(resp);
                        stream.Write(rb, 0, rb.Length);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Ошибка при обработке клиента: " + ex.Message);
                    }
                }
                // После обработки одной команды соединение закрывается автоматически, 
                // но лог об отключении мы выводим только по DISCONNECT
            }
        }

        static string HandleRequest(string request, EndPoint ep)
        {
            var parts = request.Split(new[] { '|' }, 2);
            var cmd = parts[0].ToUpper();

            // Сначала обрабатываем подключение/отключение
            if (cmd == "CONNECT")
            {
                Console.WriteLine($"[CONNECT] Клиент: {ep}");
                return "CONNECTED";
            }
            if (cmd == "DISCONNECT")
            {
                Console.WriteLine($"[DISCONNECT] Клиент: {ep}");
                return "DISCONNECTED";
            }

            // Далее — все остальные команды
            switch (cmd)
            {
                case "LOGIN":
                    var pL = request.Split('|');
                    if (pL.Length == 4)
                    {
                        var login = pL[1].Trim();
                        var pass = pL[2].Trim();
                        var role = pL[3].Trim().ToLower();
                        bool ok = role == "admin"
                            ? AccountManager.ValidateAdmin(login, pass)
                            : AccountManager.ValidateUser(login, pass);

                        if (ok)
                        {
                            Console.WriteLine($"[+] Пользователь '{login}' вошёл как '{role}'. IP: {ep}");
                            return "SUCCESS";
                        }
                        return "FAIL";
                    }
                    return "INVALID_LOGIN_FORMAT";

                case "REGISTER":
                    var pR = request.Split('|');
                    if (pR.Length == 4)
                    {
                        bool created = pR[3].ToLower() == "admin"
                            ? AccountManager.RegisterAdminAccount(pR[1].Trim(), pR[2].Trim())
                            : AccountManager.RegisterUserAccount(pR[1].Trim(), pR[2].Trim());
                        return created ? "OK" : "EXISTS";
                    }
                    return "INVALID_REGISTER_FORMAT";

                case "SENDMSG":
                    var pm = request.Split(new[] { '|' }, 3);
                    if (pm.Length == 3)
                    {
                        MessageManager.AppendMessage(pm[1].Trim(), pm[2].Trim());
                        return "MSG_OK";
                    }
                    return "INVALID_SENDMSG_FORMAT";

                case "GETMESSAGES":
                    var msgs = MessageManager.GetAllMessages();
                    return msgs.Count == 0 ? "NO_MESSAGES" : string.Join("\n", msgs);

                case "DELETEMSG":
                    if (int.TryParse(parts.Length > 1 ? parts[1] : "", out int idx) &&
                        MessageManager.DeleteMessage(idx))
                        return "DEL_OK";
                    return "DEL_FAIL";

                case "GETALLTERMS":
                    var all = dictManager.GetAllEntries();
                    return string.Join("\n",
                        all.Select(e =>
                            $"{e.English},{e.Russian},{string.Join(";", e.Alternatives)},{e.Context},{e.Category}"));

                case "ADDTERM":
                    if (parts.Length == 2)
                    {
                        var f = parts[1].Split(',');
                        if (f.Length >= 5)
                        {
                            var ne = new TermEntry
                            {
                                English = f[0].Trim(),
                                Russian = f[1].Trim(),
                                Alternatives = f[2].Split(';').Select(a => a.Trim()).Where(a => a != "").ToList(),
                                Context = f[3].Trim(),
                                Category = f[4].Trim()
                            };
                            dictManager.AddTerm(ne);
                            dictManager.SaveToFile(DictionaryPath);
                            return "ADD_OK";
                        }
                    }
                    return "INVALID_ADDTERM_FORMAT";

                case "DELETETERM":
                    if (parts.Length == 2 && dictManager.RemoveTerm(parts[1].Trim()))
                    {
                        dictManager.SaveToFile(DictionaryPath);
                        return "DELTERM_OK";
                    }
                    return "DELTERM_FAIL";

                case "EDITTERM":
                    var eParts = request.Split(new[] { '|' }, 3);
                    if (eParts.Length == 3)
                    {
                        var oldEng = eParts[1].Trim();
                        var f2 = eParts[2].Split(',');
                        if (f2.Length >= 5)
                        {
                            var ne2 = new TermEntry
                            {
                                English = f2[0].Trim(),
                                Russian = f2[1].Trim(),
                                Alternatives = f2[2].Split(';').Select(a => a.Trim()).Where(a => a != "").ToList(),
                                Context = f2[3].Trim(),
                                Category = f2[4].Trim()
                            };
                            if (dictManager.EditTerm(oldEng, ne2))
                            {
                                dictManager.SaveToFile(DictionaryPath);
                                return "EDIT_OK";
                            }
                        }
                    }
                    return "INVALID_EDITTERM_FORMAT";

                case "E2R":
                case "R2E":
                    if (parts.Length < 2) return "INVALID_FORMAT";
                    bool e2r = cmd == "E2R";
                    var term = dictManager.SearchTerm(parts[1].Trim(), e2r);
                    return term == null ? "Перевод не найден" : FormatTerm(term, e2r);

                case "AUTOCOMPLETE":
                    var pa = request.Split('|');
                    if (pa.Length == 3)
                    {
                        bool a2b = pa[2].Trim().ToLower() == "eng2rus";
                        var sugs = dictManager.AutoComplete(pa[1].Trim(), a2b);
                        return sugs.Count == 0 ? "Ничего не найдено" : string.Join(", ", sugs);
                    }
                    return "INVALID_AUTOCOMPLETE_FORMAT";

                case "CATEGORY":
                    var pc = request.Split('|');
                    if (pc.Length == 3)
                    {
                        bool a2b = pc[2].Trim().ToLower() == "eng2rus";
                        var terms = dictManager.GetTermsByCategory(pc[1].Trim(), a2b);
                        return terms.Count == 0 ? "Ничего не найдено" : string.Join(", ", terms);
                    }
                    return "INVALID_CATEGORY_FORMAT";

                default:
                    return "UNKNOWN_COMMAND";
            }
        }


        static string FormatTerm(TermEntry e, bool engToRus)
        {
            var main = engToRus
                ? $"{e.English} — {e.Russian}"
                : $"{e.Russian} — {e.English}";
            var alts = e.Alternatives.Count > 0
                ? "Альтернативы: " + string.Join("; ", e.Alternatives)
                : "Альтернативы: нет";
            var ctx = !string.IsNullOrEmpty(e.Context)
                ? "Контекст: " + e.Context
                : "";
            return $"{main}\n{alts}\n{ctx}";
        }
    }
}
