using Contacts.Models;
using eWayCRM.API;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Contacts
{
    public partial class ContactForm : Form
    {       

        private readonly string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                        "Contacts_eWay", "history.txt");

        public ContactForm()
        {
            InitializeComponent();
            this.MaximizeBox = false;
            this.MaximumSize = new Size(820,700);
            this.FormClosed += MainForm_FormClosed;
            LoadHistory();
        }

        private void LoadHistory()
        {
            if (File.Exists(filePath))
            {
                var names = File.ReadAllLines(filePath);
                lbHistory.Items.AddRange(names);
            }
        }


        private void FillContact(Contact contact)
        {
            txtName.Text = contact.Name;
            txtStreet.Text = contact.Street;
            txtCity.Text = contact.City;
            txtPhone.Text = contact.Phone;
            txtEmail.Text = contact.Email;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            lbContacts.DataSource = null;
            if (string.IsNullOrWhiteSpace(txtSearchEmail.Text))
            {
                MessageBox.Show(this, "Zadejte email");
                return;
            }

            var contacts = chbSubstring.Checked ?
                WCFClient.SearchContactByEmailSubstr(txtSearchEmail.Text) : WCFClient.SearchContactByEmail(txtSearchEmail.Text);

            if (contacts != null && contacts.Count() > 0)
            {
                lbContacts.DataSource = contacts.Select(c => new Models.Contact(c)).ToList();
            }
            else
            {
                MessageBox.Show(this, "Email Nenalezen");
                NotFound();
            }
        }

        private void NotFound()
        {
            txtName.Text = String.Empty;
            txtStreet.Text = String.Empty;
            txtCity.Text = String.Empty;
            txtPhone.Text = String.Empty;
            txtEmail.Text = String.Empty;
        }

        private void lbContacts_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbContacts.SelectedItem != null)
            {
                var contact = (Contact)lbContacts.SelectedItem;
                FillContact(contact);
                lbHistory.Items.Add(contact.Name);
            }
        }

        private void lbHistory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbHistory.SelectedItem != null)
            {
                var contacts = WCFClient.SearchContactByName(lbHistory.SelectedItem.ToString());
                if (contacts != null && contacts.Count > 0)
                {
                    FillContact(new Contact(contacts.First));
                }
            }
        }

        private void SaveHistory()
        {
            var names = new List<string>(lbHistory.Items.Cast<string>());
            Directory.CreateDirectory(Path.GetDirectoryName(filePath));
            File.WriteAllLines(filePath, names);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveHistory();
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            SaveHistory();
        }
    }
}
