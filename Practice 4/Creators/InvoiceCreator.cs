using System;
using System.Collections.Generic;
using System.Text;
using Practice_4.Models;

namespace Practice_4.Creators
{
    public class InvoiceCreator : DocumentCreator
    {
        public override IDocument CreateDocument()
        {
            return new Invoice();
        }
    }
}
