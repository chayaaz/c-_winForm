using System;
using System.Linq;
using System.Windows.Forms;
using UniversityApp.Models;
namespace UniversityApp
{
    public class LoginForm : Form
    {
        private TextBox _txtUser = new TextBox(){ PlaceholderText="Student ID or Number" };
        private TextBox _txtPass = new TextBox(){ UseSystemPasswordChar = true, PlaceholderText="Password"};
        private Button _btnLogin = new Button(){ Text="Login" };
        private Label _lblStatus = new Label(){ AutoSize = true, ForeColor = System.Drawing.Color.DarkRed };
        public LoginForm()
        {
            Text = "University App - Login";
            Width = 380;
            Height = 220;
            StartPosition = FormStartPosition.CenterScreen;
            var panel = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), RowCount = 4, ColumnCount = 1 };
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 30));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 30));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 30));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 10));
            panel.Controls.Add(_txtUser, 0, 0);
            panel.Controls.Add(_txtPass, 0, 1);
            panel.Controls.Add(_btnLogin, 0, 2);
            panel.Controls.Add(_lblStatus, 0, 3);
            Controls.Add(panel);
            _btnLogin.Click += (s, e) => DoLogin();
            AcceptButton = _btnLogin;
        }
        private void DoLogin()
        {
            var students = DataStore.LoadStudents();
            var u = _txtUser.Text.Trim();
            var p = _txtPass.Text;
            var student = students.FirstOrDefault(s =>
                (s.Id == u || s.StudentNumber == u) && s.Password == p);
            if (student != null)
            {
                Hide();
                var home = new HomeForm(student);
                home.FormClosed += (s, e) => this.Close();
                home.Show();
            }
            else
            {
                _lblStatus.Text = "Invalid credentials (maybe wrong id/number or pass?)";
            }
        }
    }
}