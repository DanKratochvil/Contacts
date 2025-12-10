using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Contacts.Models
{
    public class Contact
    {
        public string Name { get; }
        public string Email { get; }
        public string Phone { get; }
        public string City { get; }
        public string Street { get; }
        public override string ToString()
        {
            return Name;
        }

        public Contact(JToken contact)
        {
            Name = contact["FileAs"]?.ToString();
            Street = contact["Address1Street"]?.ToString();
            City = contact["Address1City"]?.ToString();
            Phone = contact["Phone"]?.ToString();
            Email = contact["Email"]?.ToString();
        }
    }
}
