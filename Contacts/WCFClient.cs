using eWayCRM.API;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contacts
{
    public class WCFClient
    {
        private readonly static Connection wcfConnection = new Connection(
               "https://free.eway-crm.com/31994",
               "api",
               Connection.HashPassword("ApiTrial@eWay-CRM"),
               "TestingConnector01"
               );


        public static JArray SearchContactByName(string name)
        {
            JObject response = wcfConnection.CallMethod("SearchCompanies", JObject.FromObject(new
            {
                transmitObject = new
                {
                    FileAs = name
                }
            }));

            return (JArray)response.GetValue("Data");
        }

        public static JArray SearchContactByEmail(string email)
        {
            JObject response = wcfConnection.CallMethod("SearchCompanies", JObject.FromObject(new
            {
                transmitObject = new
                {
                    Email = email
                }
            }));

            return (JArray)response.GetValue("Data");
        }

        public static JArray SearchContactByEmailSubstr(string email)
        {
            JObject response = wcfConnection.CallMethod("GetCompanies");
            var items = (JArray)response.GetValue("Data");
            var selected = new JArray();

            foreach (var item in items)
            {
                if (item["Email"]?.ToString().Contains(email) == true)
                {
                    selected.Add(item);
                }
            }
            return selected;
        }
    }
}
