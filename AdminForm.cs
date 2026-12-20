using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotel
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
            RefreshUserList();
        }

        private void RefreshUserList()
        {
            UserlistBox.Items.Clear();
            UserlistBox.Items.AddRange(
                HotelEntities.GetContext().users.ToArray());
        }
        private void button2_Click(object sender, EventArgs e)
        {
            using (var addUserForm = new UserForm())
            {
                if (addUserForm.ShowDialog() == DialogResult.OK)
                {
                    RefreshUserList();
                }
            }
        }
        private void ChangeStatusButton_Click(object sender, EventArgs e)
        {
            if (UserlistBox.SelectedItem != null)
            {
                var user = UserlistBox.SelectedItem as users;
                user.IdBlocked = !user.IdBlocked;
                HotelEntities.GetContext().SaveChanges();
                RefreshUserList();
            }
           
        }

        private void DeleteUserButton_Click(object sender, EventArgs e)
        {
            if (UserlistBox.SelectedItem != null)
            {
                var user = UserlistBox.SelectedItem as users;
                HotelEntities.GetContext().users.Remove(user);
                HotelEntities.GetContext().SaveChanges();
                RefreshUserList();
            }
        }

        private void EditUserButton_Click(object sender, EventArgs e)
        {
            if (UserlistBox.SelectedItem != null)
            {
                UserForm editUserForm = new UserForm(UserlistBox.SelectedItem as users);
                editUserForm.ShowDialog();
                RefreshUserList();
            }
        }

        private void UserlistBox_SelectedIndexChanged(object sender, EventArgs e)
        {

            bool hasSelection = UserlistBox.SelectedItem != null;

            EditUserButton.Enabled = hasSelection;
            DeleteUserButton.Enabled = hasSelection;
            ChangeStatusButton.Enabled = hasSelection;
        }
    }
}
