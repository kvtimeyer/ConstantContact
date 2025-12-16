using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    

    internal class CRMAPI
    {
        public static async Task FormatAndSend(DataTable table)
        {
            List<APIDataRow> APIData = new List<APIDataRow>();  

            foreach (DataRow row in table.Rows) 
            {
                try
                {
                    // Split name
                    string[] nameparts = row["Name"].ToString().Split(' ');
                    string fn = nameparts[0];
                    string ln = string.Join(" ", nameparts.Skip(1));

                    string[] emailParts = row["Email"].ToString().Split(';');

                    foreach (string emailPart in emailParts)
                    {
                        // Generate JSON Payload
                        APIDataRow jsonData = new APIDataRow
                        {
                            lookupcode = row["LookupCode"].ToString(),
                            shortname = row["Short Name"].ToString(),
                            firstname = fn,
                            lastname = ln,
                            email = emailPart.Trim(),
                            phone = row["Phone"].ToString(),
                            street1 = row["Address1"].ToString(),
                            street2 = row["Address2"].ToString(),
                            city = row["City"].ToString(),
                            state = row["State"].ToString(),
                            zip = row["Zip"].ToString(),
                            marketingrepone = row["MarketingRep1Name"].ToString(),
                            marketingreptwo = row["MarketingRep2Name"].ToString(),
                            marketingrepthree = row["MarketingRep3Name"].ToString(),
                            teamguid = row["CRM Team Guid"].ToString(),
                            userguid = row["CRM User Guid"].ToString()
                        };

                        APIData.Add(jsonData);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($" - - - CRM HTTP Updated Failed: {ex}");
                    //Console.ReadLine();
                }
            }

            // Send Data
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(APIData, Newtonsoft.Json.Formatting.Indented);
            var data = new StringContent(json, Encoding.UTF8, "application/json");

            //Log.log(json);

            var client = new HttpClient();
            client.DefaultRequestHeaders.Add("Code", "skenc7!.x");
            string url = "https://a613c8047e0dedad8e0f3dcaed2f8f.12.environment.api.powerplatform.com:443/powerautomate/automations/direct/workflows/06f5686947184a849631f60af261312e/triggers/manual/paths/invoke?api-version=1&sp=%2Ftriggers%2Fmanual%2Frun&sv=1.0&sig=pxr6WnfcYeroeJm0rqX3JXY8aOMGNNmMqCOg_9S_nQ0";
            var response = await client.PostAsync(url, data);

            // Get the response code
            var statusCode = response.StatusCode;

            Console.WriteLine($" - - - CRM HTTP Update: {statusCode}");
        }
    }

    public class APIDataRow
    {
        public string lookupcode { get; set; }

        public string shortname { get; set; }

        public string firstname { get; set; }

        public string lastname { get; set; }

        public string email { get; set; }

        public string phone { get; set; }

        public string street1 { get; set; }

        public string street2 { get; set; }

        public string city { get; set; }

        public string state { get; set; }

        public string zip { get; set; }

        public string marketingrepone { get; set; }

        public string marketingreptwo { get; set; }

        public string marketingrepthree { get; set; }

        public string teamguid { get; set; }

        public string userguid { get; set; }

    }
}
