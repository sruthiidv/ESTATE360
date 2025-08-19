using System;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Security.Cryptography;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.Devices;
using System.Text.RegularExpressions;


namespace DBS_Project
{
    public partial class Form1 : Form
    {
       
        OracleConnection conn;
        OracleCommand comm;
        OracleDataAdapter da;
        DataSet ds;
        DataTable dt;
        DataRow dr;

        public void connectdb()
        {
            string constring = "USER ID=SYSTEM;PASSWORD=sruthi;DATA SOURCE=localhost:1521/XE;TNS_ADMIN=C:\\Users\\sruth\\Oracle\\network\\admin";
            conn = new OracleConnection(constring);
            conn.Open();
        }

        public Form1()
        {
            InitializeComponent();
            
            this.WindowState = FormWindowState.Maximized;
            

           
            this.Location = new Point(550, 300);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
     
            this.BackColor = Color.LightGray;
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Label lbl && lbl.Name != "label1")
                {
                    lbl.Font = new Font("Cinzel",18 , FontStyle.Bold);
                    lbl.BackColor = Color.Transparent;
                }
                else if (ctrl is CheckBox cb)
                {
                    cb.Font = new Font("Cinzel", 15, FontStyle.Bold);
                    cb.BackColor = Color.Silver;
                }
                else if (ctrl is RadioButton rb)
                {
                    rb.Font = new Font("Cinzel", 15, FontStyle.Bold);
                    rb.BackColor = Color.Silver;
                }
                else if (ctrl is Button btn)
                {
                    btn.Font = new Font("Cinzel", 15, FontStyle.Bold);
                }

               
            }

        }



        private void button4_Click(object sender, EventArgs e)
        {
          
            Form2 f2 = new Form2();
            f2.Show();
            
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
           
           
            Form2 f2 = new Form2();
            f2.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            ResetPassword r = new ResetPassword();
            r.Show();
            
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
           
            ResetPassword reset = new ResetPassword();
            reset.Show();
            
        }

        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged_1(object sender, EventArgs e)
        {
            var pattern = "^[^@\\s]+@[^@\\s]+\\.[^@\\s]+$";
            if (!Regex.IsMatch(textBox2.Text.Trim(), pattern))
            {
                textBox2.BackColor = Color.LightCoral;
            }
            else
            {
                textBox2.BackColor = Color.White;
            }



        }
        private void textBox1_TextChanged_1(object sender, EventArgs e) { }
        private void txtPassword_TextChanged(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e) { }

        private void textBox1_KeyPress_1(object sender, KeyPressEventArgs e)
        {
          
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }


        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
        
            txtPassword.UseSystemPasswordChar = !checkBox2.Checked;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
          
            textBox2.Clear();
            txtPassword.Clear();
            radioButton1.Checked = false;
            radioButton2.Checked = false;
        }

      
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hashBytes = sha256.ComputeHash(bytes);
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
          
            if (string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please fill in all fields before logging in.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                connectdb();
            
                string hashedPwd = HashPassword(txtPassword.Text.Trim());

            
                string query = radioButton1.Checked
                    ? "SELECT buyer_id FROM Buyer8 WHERE email = :email AND password = :password"
                    : "SELECT seller_id FROM Seller8 WHERE email = :email AND password = :password";

                using (OracleCommand cmd = new OracleCommand(query, conn))
                {
                    cmd.Parameters.Add("email", OracleDbType.Varchar2).Value = textBox2.Text.Trim();
                    cmd.Parameters.Add("password", OracleDbType.Varchar2).Value = hashedPwd;

                    var idObj = cmd.ExecuteScalar();
                    if (idObj != null)
                    {
                        int userId = Convert.ToInt32(idObj);

                        Form nextForm = radioButton1.Checked
                            ? (Form)new Form3(userId)  
                            : new Form4(userId);      

                        nextForm.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Invalid credentials. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Login failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {
            

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
