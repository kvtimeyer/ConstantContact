using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.IO;
using SoftPro.OrderTracking.Client.Lookups;
using System.Collections.Specialized;
using System.Net.Http.Headers;
using System.Xml.Linq;
using System.Threading;
using static SoftPro.OrderTracking.Client.Constants.Permissions.Order.OrderTasks;


namespace ConsoleApp1
{
    internal class Program
    {

        public static ILookups lookups = null;

        public static ILookupTable marktingSourceTable = null;

        public static string token = "";

        public static ILookupTable PullTable()
        {
            lookups = Connect.Server.GetService<ILookups>();
            LookupQuerySpec spec = new LookupQuerySpec();
            spec.Table = $"Marketing Source";
            spec.MaxRows = 50000;
            return lookups.QueryTable(spec);
        }

        public static void FormatTable(DataTable table)
        {
            foreach (ILookupColumn col in marktingSourceTable.Columns)
            { 
                table.Columns.Add(col.Name, typeof(string));
            }
        }


        static void Main(string[] args)
        {

            // get token
            GetToken();

            while (token == "")
            {
                Thread.Sleep(1000);
            }

            Console.WriteLine(token);

            UpdateCreate("timeyer@kvnational.com", "Timothy", "Meyer");

            Console.ReadLine();


            //// Connect and pull table

            //Connect.connect();

            //marktingSourceTable = PullTable();

            //// Iterate over table
            //foreach (ILookupRow msRow in marktingSourceTable.Rows)
            //{

            //    // create or update email and name and amrketing list
            //    UpdateCreate("email", "fname", "lname", "token");
            //    Thread.Sleep(1000); 
            //}

            //Console.WriteLine("Complete");

        }

        static async System.Threading.Tasks.Task GetToken()
        {

            using (var client = new HttpClient())
            {

                var values = new Dictionary<string, string>
                {
                    { "grant_type", "refresh_token" },
                    { "refresh_token", "1tUGMboDCgI3b8VFFVQ5o015jbtICn6ly_jHaBrGU00" },
                    { "client_id", "06024ec7-587f-4ea1-b5d7-6495749424cd" },
                    { "client_secret", "H3Cz-qN4hoEcfwtG7S8iig" }
                };

                var content = new FormUrlEncodedContent(values);
                var response = await client.PostAsync("https://authz.constantcontact.com/oauth2/default/v1/token", content);

                // Read the response content as a string
                string responseBody = await response.Content.ReadAsStringAsync();

                TokenResponse tokenObj = JsonConvert.DeserializeObject<TokenResponse>(responseBody);

                // Example usage
                token = tokenObj.access_token;
            }
        }



        static async System.Threading.Tasks.Task UpdateCreate(string email, string fname, string lname)
        {
            var url = "https://api.cc.email/v3/contacts/sign_up_form";

            var json = new
            {
                email_address = email,
                first_name = fname,
                last_name = lname,
                list_memberships = new List<string>() { "08ad8f6c-7ffb-11ef-a04e-fa163e3e2ff3" }
            };

            var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            string jsonString = JsonConvert.SerializeObject(json);
            var content = new StringContent(jsonString, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(url, content);

            var responseBody = await response.Content.ReadAsStringAsync();
            Console.WriteLine(responseBody);
        }

    }



    public class TokenResponse
    {
        public string token_type { get; set; }
        public int expires_in { get; set; }
        public string access_token { get; set; }
        public string scope { get; set; }
        public string refresh_token { get; set; }
    }


}
