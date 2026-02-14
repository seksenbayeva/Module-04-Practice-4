using System;
using System.Collections.Generic;
using System.Text;

namespace Practice_4.Models
{
    public class Letter : IDocument
    {
        public void Open()
        {
            Console.WriteLine("Открытие документа: Письмо.");
        }
    }
}
