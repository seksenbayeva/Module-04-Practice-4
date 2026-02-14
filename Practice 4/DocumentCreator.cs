using System;
using System.Collections.Generic;
using System.Text;

namespace Practice_4
{
    public abstract class DocumentCreator
    {
        public abstract IDocument CreateDocument();

        public void OpenDocument()
        {
            IDocument document = CreateDocument();
            document.Open();
        }
    }
}
