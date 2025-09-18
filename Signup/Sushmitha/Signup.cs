using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Signup.Sushmitha
{
    public partial class Signup : Form
    {
        public Signup()
        {
            InitializeComponent();

            // Attach events
            chkshowpassword.CheckedChanged += chkshowpassword_CheckedChanged;
            btnloggin.Click += btnloggin_Click;
            btncancel.Click += btncancel_Click;
            linkforgotpassword.LinkClicked += linkforgotpassword_LinkClicked;

            // Hide password by default
            txtpassword.UseSystemPasswordChar = true;
        }

        private void Signup_Load(object sender, EventArgs e)
        {
            // Form load logic if needed
        }

        // 🔑 Login button validation
        private void btnloggin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtpassword.Text.Trim();

            // Validation
            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Please enter username.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter password.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtpassword.Focus();
                return;
            }

            // Example dummy check (you can replace with DB check)
            if (username == "admin" && password == "1234")
            {
                MessageBox.Show("Login Successful!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Invalid Username or Password.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ❌ Cancel button → clear fields
        private void btncancel_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtpassword.Clear();
            chkshowpassword.Checked = false;
        }

        // 👁 Show/Hide password
        private void chkshowpassword_CheckedChanged(object sender, EventArgs e)
        {
            txtpassword.UseSystemPasswordChar = !chkshowpassword.Checked;
        }

        // 🔗 Forgot password link
        private void linkforgotpassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Password recovery option not implemented yet.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void chkshowpassword_CheckedChanged_1(object sender, EventArgs e)
        {

        }
    }
}

