using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assignment_4._2
{
    public partial class SearchForm : Form
    {
        public SearchForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnBacktoMain_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string query = txtFname.Text.Trim();
            if (query.Length == 0)
            {
                MessageBox.Show("Enter a name, phone number, or address to search.", "Phone Book",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            List<Person> matches = Data.Search(query);
            if (matches.Count == 0)
            {
                MessageBox.Show("No matching contacts were found.", "Search results",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string results = string.Join("\n\n", matches.Select(contact =>
                "First Name: " + contact.Fname +
                "\nLast Name: " + contact.LName +
                "\nAddress: " + contact.Address +
                "\nMobile Number: " + contact.MobilePhone +
                "\nWork Number: " + contact.WorkPhone));
            MessageBox.Show(results, "Search results", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void SearchForm_Load(object sender, EventArgs e)
        {

        }

        private void lblLName_Click(object sender, EventArgs e)
        {

        }

        private void txtFname_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
