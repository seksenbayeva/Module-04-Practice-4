using System;
using System.Collections.Generic;
using System.Text;

namespace Practice_4.Models
{
    public class Invoice : IDocument
    {
        public void Open()
        {
            Console.WriteLine("Открытие документа: Счет.");
        }
    }
}
