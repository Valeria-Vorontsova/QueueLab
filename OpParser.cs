using System;
using System.Collections.Generic;
using System.IO;

namespace QueueLab.Queues
{
    public static class OpParser
    {
        public static List<Op> ParseInput(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException($"Файл {path} не найден.");

            var text = File.ReadAllText(path);
            var tokens = text.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
            var ops = new List<Op>();

            foreach (var t in tokens)
            {
                if (t.Contains(','))
                {
                    var parts = t.Split(new[] { ',' }, 2);
                    if (int.TryParse(parts[0], out int code))
                        ops.Add(new Op(code, parts[1]));
                    else
                        Console.WriteLine($"Игнорируется токен (неверный код): {t}");
                }
                else
                {
                    if (int.TryParse(t, out int code))
                        ops.Add(new Op(code, null));
                    else
                        Console.WriteLine($"Игнорируется токен (неизвестный формат): {t}");
                }
            }

            return ops;
        }
    }
}
