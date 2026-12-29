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
    public partial class PhoneBook : Form
    {
        public PhoneBook()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DataGridInfo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DataGridInfo.MultiSelect = false;
            DataGridInfo.ReadOnly = true;
            DataGridInfo.AllowUserToAddRows = false;
            RefreshContacts();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            using (SearchForm searchForm = new SearchForm())
            {
                searchForm.ShowDialog(this);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (AddForm addForm = new AddForm())
            {
                addForm.ShowDialog(this);
            }

            RefreshContacts();
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            if (DataGridInfo.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a contact before deleting.", "Phone Book",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Person selectedContact = DataGridInfo.SelectedRows[0].DataBoundItem as Person;
            if (selectedContact == null)
            {
                MessageBox.Show("Select a contact before deleting.", "Phone Book",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Delete " + selectedContact.Fname + " " + selectedContact.LName + "?",
                "Confirm deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                Data.Remove(selectedContact);
                RefreshContacts();
            }
            catch (Exception exception)
            {
                MessageBox.Show("The contact could not be deleted because the address book could not be saved.\n\n" +
                    exception.Message, "Phone Book", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void RefreshContacts()
        {
            DataGridInfo.DataSource = null;
            DataGridInfo.DataSource = Data.Contacts.ToList();
            if (DataGridInfo.Columns["Id"] != null)
            {
                DataGridInfo.Columns["Id"].Visible = false;
            }
        }

    }
}
