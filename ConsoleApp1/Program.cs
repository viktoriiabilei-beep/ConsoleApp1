using System;
using System.Collections.Generic;

namespace OPAM_Homework
{
    class Klient
    {
        public int Id { get; set; }
        public string Imya { get; set; }
        public string Telefon { get; set; }
        public string Posluga { get; set; }
    }

    class Program
    {
        static List<Klient> baza = new List<Klient>();
        static int nastupniyId = 1;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\n=== База даних клієнтів салону краси ===");
                Console.WriteLine("1. Додати клієнта");
                Console.WriteLine("2. Показати всіх клієнтів");
                Console.WriteLine("3. Видалити клієнта");
                Console.WriteLine("4. Вийти");
                Console.Write("Виберіть дію: ");
                string vib = Console.ReadLine()?.Trim();

                if (vib == "1") DodatyKlienta();
                else if (vib == "2") PokazatyKlientiv();
                else if (vib == "3") VydalytyKlienta();
                else if (vib == "4") break;
                else Console.WriteLine("Невірний вибір!");
            }
        }

        static void DodatyKlienta()
        {
            Klient k = new Klient();
            k.Id = nastupniyId++;

            Console.Write("Введіть ім'я клієнта: ");
            k.Imya = Console.ReadLine();

            Console.Write("Введіть телефон: ");
            k.Telefon = Console.ReadLine();

            Console.Write("Введіть послугу: ");
            k.Posluga = Console.ReadLine();

            baza.Add(k);
            Console.WriteLine("✅ Клієнта додано успішно!");
        }

        static void PokazatyKlientiv()
        {
            if (baza.Count == 0)
            {
                Console.WriteLine("⚠️ База порожня.");
                return;
            }

            Console.WriteLine("\n--- Список клієнтів ---");
            foreach (var k in baza)
            {
                Console.WriteLine($"ID: {k.Id} | Ім'я: {k.Imya} | Телефон: {k.Telefon} | Послуга: {k.Posluga}");
            }
        }

        static void VydalytyKlienta()
        {
            Console.Write("Введіть ID клієнта для видалення: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var klient = baza.Find(k => k.Id == id);
                if (klient != null)
                {
                    baza.Remove(klient);
                    Console.WriteLine("🗑️ Клієнта видалено.");
                }
                else
                    Console.WriteLine("❌ Клієнта не знайдено.");
            }
            else
                Console.WriteLine("❌ Невірний формат ID.");
        }
    }
}
