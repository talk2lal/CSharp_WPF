using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ConsoleAppJson
{
    class Program
    {

        static void Main(string[] args)
        {
            var statusmessage1 = "";
            string textstring = System.IO.File.ReadAllText(@"E:\Sample\Console\XeroJson\xerocontacterror - Copy.txt");
            var firstoccur = textstring.IndexOf("Message") - 1;
            var reststring = textstring.Substring(firstoccur);
            var secondoccur = reststring.IndexOf("\",");
            var messagestring = reststring.Substring(0, secondoccur + 1);


            var text = textstring;
            var start = text.IndexOf("\"") + 1;//add one to not include quote
            var end = text.LastIndexOf("\"") - start;
            var result = text.Substring(start, end);

            var text1 = result;
            var start1 = text1.IndexOf("[") + 1;//add one to not include quote
            var end1 = text1.LastIndexOf("]") - start1;
            var result1 = text1.Substring(start1, end1);

            string json = JsonConvert.SerializeObject(result1, Formatting.Indented);
            var _json = FormatJson(json);
            statusmessage1 += " " + result;
            //string timeZone1 = _json["Message"].Value<string>();

            string output = JsonConvert.SerializeObject(textstring);


            var myDetails = JsonConvert.DeserializeObject<dynamic>(textstring);

            var data = (JObject)JsonConvert.DeserializeObject(textstring);
            string timeZone = data["Message"].Value<string>();
            Console.Read();
        }

        private static string FormatJson(string json)
        {
            dynamic parsedJson = JsonConvert.DeserializeObject(json);
            return JsonConvert.SerializeObject(parsedJson, Formatting.Indented);
        }

        public static void CreateJsonWithClass()
        {
            DocusignRequestClass docusignRequest = new DocusignRequestClass
            {
                documents = new documents
                {
                    documentId = "1",
                    name = " Agreement",
                    fileExtension = "html",
                    documentBase64 = "[Contents elided]"
                },
                emailSubject = "emailSubject",
                status = "status",
                recipients = "recipients",
            };

            string json = JsonConvert.SerializeObject(docusignRequest, Formatting.Indented);
            Console.WriteLine(json);

            DocusignRequestClass deserializedProduct = JsonConvert.DeserializeObject<DocusignRequestClass>(json);
        }

    }
}
