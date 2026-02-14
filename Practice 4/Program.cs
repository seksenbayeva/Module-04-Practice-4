using System;
using Practice_4.Creators;

namespace Practice_4
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите тип документа (Report, Resume, Letter, Invoice):");
            string userInput = Console.ReadLine();

            DocumentCreator creator = GetCreator(userInput);

            if (creator != null)
            {
                creator.OpenDocument();
            }
            else
            {
                Console.WriteLine("Ошибка: Тип документа не найден.");
            }
        }

        static DocumentCreator GetCreator(string type)
        {
            return type.ToLower() switch
            {
                "report" => new ReportCreator(),
                "resume" => new ResumeCreator(),
                "letter" => new LetterCreator(),
                "invoice" => new InvoiceCreator(),
                _ => null
            };
        }
    }
}
