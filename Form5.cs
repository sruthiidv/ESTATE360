using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DBS_Project
{
    public partial class Form5 : Form
    {
        private int sellerId, propertyId;
        int agentId;
        int buyerId;

        public Form5(int buyerId, int sellerId, int propertyId, int agentId)
        {
            InitializeComponent();

            this.buyerId = buyerId;
            this.sellerId = sellerId;
            this.propertyId = propertyId;
            this.agentId = agentId;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(550, 300);

            button1.Enabled = false;
            this.WindowState = FormWindowState.Maximized;
            comboBox1.SelectedIndexChanged += new EventHandler(InputChanged);
            textBox1.TextChanged += new EventHandler(InputChanged);
            textBox2.TextChanged += new EventHandler(InputChanged);
            textBox3.TextChanged += new EventHandler(InputChanged);
        }

        private void InputChanged(object sender, EventArgs e)
        {
            button1.Enabled = !string.IsNullOrWhiteSpace(comboBox1.Text) &&
                             !string.IsNullOrWhiteSpace(textBox1.Text) &&
                             !string.IsNullOrWhiteSpace(textBox2.Text) &&
                             !string.IsNullOrWhiteSpace(textBox3.Text);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = "USER ID=SYSTEM;PASSWORD=sruthi;DATA SOURCE=localhost:1521/XE;TNS_ADMIN=C:\\Users\\sruth\\Oracle\\network\\admin";

            string buyerName = "", propertyName = "", sellerName = "", sellerContact = "", paymentAmount = textBox1.Text;

            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string fetchSql = @"
            SELECT 
                (SELECT name FROM Buyer8 WHERE buyer_id = :buyerId) AS buyer_name,
                (SELECT type FROM Property8 WHERE property_id = :propertyId) AS property_name,
                (SELECT name FROM Seller8 WHERE seller_id = :sellerId) AS seller_name,
                (SELECT contact_no FROM Seller8 WHERE seller_id = :sellerId) AS seller_contact
            FROM dual";

                    using (OracleCommand fetchCmd = new OracleCommand(fetchSql, conn))
                    {
                        fetchCmd.Parameters.Add("buyerId", OracleDbType.Int32).Value = buyerId;
                        fetchCmd.Parameters.Add("propertyId", OracleDbType.Int32).Value = propertyId;
                        fetchCmd.Parameters.Add("sellerId", OracleDbType.Int32).Value = sellerId;

                        using (OracleDataReader reader = fetchCmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                buyerName = reader["buyer_name"].ToString();
                                propertyName = reader["property_name"].ToString();
                                sellerName = reader["seller_name"].ToString();
                                sellerContact = reader["seller_contact"].ToString();
                            }
                        }
                    }

                    using (OracleCommand cmd = new OracleCommand("process_transaction", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("p_buyer_id", OracleDbType.Int32).Value = buyerId;
                        cmd.Parameters.Add("p_seller_id", OracleDbType.Int32).Value = sellerId;
                        cmd.Parameters.Add("p_agent_id", OracleDbType.Int32).Value = agentId == 0 ? DBNull.Value : (object)agentId;

                        cmd.Parameters.Add("p_property_id", OracleDbType.Int32).Value = propertyId;

                        OracleParameter outTransId = new OracleParameter("p_trans_id", OracleDbType.Int32) { Direction = ParameterDirection.Output };
                        OracleParameter outTransDate = new OracleParameter("p_trans_date", OracleDbType.Date) { Direction = ParameterDirection.Output };
                        cmd.Parameters.Add(outTransId);
                        cmd.Parameters.Add(outTransDate);

                        cmd.ExecuteNonQuery();

                        int transactionId = Convert.ToInt32(outTransId.Value.ToString());
                        DateTime transactionDate = Convert.ToDateTime(outTransDate.Value.ToString());

                        string receipt = $"🧾 Receipt\n\n" +
                                         $"Transaction ID : {transactionId}\n" +
                                         $"Date           : {transactionDate:dd-MMM-yyyy}\n\n" +
                                         $"👤 Name   : {buyerName}\n" +
                                         $"🏠 Property     : {propertyName}\n" +
                                         $"🧑 Seller Name  : {sellerName}\n" +
                                         $"📞 Seller Contact      : {sellerContact}\n" +
                                         $"💰 Amount Paid  : ₹{paymentAmount}\n\n" +
                                         $"✅ Thank you for your payment!";

                        MessageBox.Show(receipt, "Payment Receipt", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Application.Exit();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }


        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (textBox2.Text.Length > 3)
            {
                MessageBox.Show("CVV must be exactly 3 digits.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Text = textBox2.Text.Substring(0, 3);
                textBox2.SelectionStart = textBox2.Text.Length;
            }
        }
        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }


        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            label1.BackColor = Color.Transparent;
            this.BackColor = Color.LightGray;
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is System.Windows.Forms.Label lbl && lbl.Name != "label1")
                {
                    lbl.Font = new Font("Cinzel", 15, FontStyle.Bold);
                    lbl.BackColor = Color.Transparent;
                }
                else if (ctrl is CheckBox cb)
                {
                    cb.Font = new Font("Cinzel", 12, FontStyle.Bold);
                    cb.BackColor = Color.Silver;
                }
                else if (ctrl is RadioButton rb)
                {
                    rb.Font = new Font("Cinzel", 12, FontStyle.Bold);
                    rb.BackColor = Color.Silver;
                }
                else if (ctrl is System.Windows.Forms.Button btn)
                {
                    btn.Font = new Font("Cinzel", 12, FontStyle.Bold);
                }
            }
        }

        private void textBox2_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }
    }
}
