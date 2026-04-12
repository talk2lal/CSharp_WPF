using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppJson
{
    public class DocusignRequestClass
    {
        public documents documents { get; set; }
        public string emailSubject { get; set; }
        public string status { get; set; }
        public string recipients { get; set; }
    }

    public class documents
    {
        public string documentId { get; set; }
        public string name { get; set; }
        public string fileExtension { get; set; }
        public string documentBase64 { get; set; }
    }

    public class recipients
    {
        public signers signers { get; set; }
    }

    public class eventNotification
    {
       public string includeDocumentFields { get; set; } 
       public envelopeEvents envelopeEvents { get; set; } 
       public string url { get; set; } 
       public string requireAcknowledgment { get; set; } 
       public string includeSenderAccountAsCustomField { get; set; }   
       public string loggingEnabled { get; set; }       
       public string includeDocuments { get; set; }        
       public string signMessageWithX509Cert { get; set; }
    }
    public class envelopeEvents
    {
       public string envelopeEventStatusCode { get; set; } 
    }

    public class signers
    {
        public string recipientId { get; set; }
        public string clientUserId { get; set; }
        public string email { get; set; }
        public string name { get; set; }
        public string routingOrder { get; set; }
        //more
    }

}
