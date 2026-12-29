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
    public partial class AddForm : Form
    {
        public AddForm()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string firstName = txtFName.Text.Trim();
            string lastName = txtLName.Text.Trim();
            string mobilePhone = txtMobilePhone.Text.Trim();
            string workPhone = txtWorkPhone.Text.Trim();

            if (firstName.Length == 0 || lastName.Length == 0)
            {
                MessageBox.Show("First name and last name are required.", "Invalid contact",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsValidPhone(mobilePhone) || (workPhone.Length > 0 && !IsValidPhone(workPhone)))
            {
                MessageBox.Show("Enter a valid phone number using digits and common phone punctuation.",
                    "Invalid contact", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Person newPerson = new Person
            {
                Fname = firstName,
                LName = lastName,
                Address = txtAddress.Text.Trim(),
                MobilePhone = mobilePhone,
                WorkPhone = workPhone
            };

            try
            {
                Data.Add(newPerson);
                MessageBox.Show("Contact added.", "Phone Book",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show("The contact could not be saved.\n\n" + exception.Message,
                    "Phone Book", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static bool IsValidPhone(string phone)
        {
            return phone.Length > 0 &&
                phone.Any(char.IsDigit) &&
                phone.All(character => char.IsDigit(character) || "+().- ".Contains(character));
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void lblPhone_Click(object sender, EventArgs e)
        {

        }
    }
}
