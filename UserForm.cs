using System;
using System.Linq;
using System.Windows.Forms;

namespace Hotel
{
    public partial class UserForm : Form
    {
        private users _user;

        public UserForm()
        {
            InitializeComponent();
        }

        public UserForm(users user) : this()
        {
            _user = user;

            if (_user != null)
            {
                LoginTextBox.Text = _user.login;
                PasswordTextBox.Text = _user.password;

                bool isAdmin = string.Equals(_user.role?.name, "admin", StringComparison.OrdinalIgnoreCase);
                AdminRadioButton.Checked = isAdmin;
                UserRadioButton.Checked = !isAdmin;
            }
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LoginTextBox.Text) ||
                string.IsNullOrWhiteSpace(PasswordTextBox.Text))
            {
                MessageBox.Show("Заполните логин и пароль!");
                return;
            }

            var ctx = HotelEntities.GetContext();

            string roleName = AdminRadioButton.Checked ? "admin" : "user";

            var role = ctx.role.FirstOrDefault(r => r.name == roleName);
            if (role == null)
            {
                MessageBox.Show($"Роль \"{roleName}\" не найдена в таблице role!");
                return;
            }

            if (_user != null)
            {
                // Редактирование существующего пользователя
                var userToUpdate = ctx.users.FirstOrDefault(u => u.id == _user.id) ?? _user;
                userToUpdate.login = LoginTextBox.Text.Trim();
                userToUpdate.password = PasswordTextBox.Text;
                userToUpdate.role = role;
            }
            else
            {
                // Создание нового пользователя
                var newUser = new users
                {
                    login = LoginTextBox.Text.Trim(),
                    password = PasswordTextBox.Text,
                    role = role,
                    IdBlocked = false
                };

                ctx.users.Add(newUser);
            }

            ctx.SaveChanges();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void LoginTextBox_TextChanged(object sender, EventArgs e) { }
        private void AdminRadioButton_CheckedChanged(object sender, EventArgs e) { }
        private void PasswordTextBox_TextChanged(object sender, EventArgs e) { }
        private void UserRadioButton_CheckedChanged(object sender, EventArgs e) { }
    }
}