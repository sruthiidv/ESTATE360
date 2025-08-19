using Microsoft.VisualBasic.ApplicationServices;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace DBS_Project
{
    public partial class Form3 : Form
    {
        OracleConnection conn;
        OracleCommand comm;
        OracleDataAdapter da;
        DataSet ds;
        DataTable dt;
        DataRow dr;

        private Dictionary<string, List<string>> propertyImages = new Dictionary<string, List<string>>();
        private int buyerId, sellerId;
        private int propertyIdInt;
        int agentId = 0;
        public Form3(int buyerId)
        {
            InitializeComponent();
            this.buyerId = buyerId;
            this.WindowState = FormWindowState.Maximized;
            this.Location = new Point(550, 300);
            this.MaximizeBox = false;
        }

        public void connectdb()
        {
            string constring = "USER ID=SYSTEM;PASSWORD=sruthi;DATA SOURCE=localhost:1521/XE;TNS_ADMIN=C:\\Users\\sruth\\Oracle\\network\\admin";
            conn = new OracleConnection(constring);
            conn.Open();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add("All");
            comboBox1.Items.Add("Apartment");
            comboBox1.Items.Add("Villa");
            comboBox1.Items.Add("Land");
            comboBox1.Items.Add("Plot");
            comboBox1.Items.Add("Commercial");
            comboBox1.Items.Add("Duplex");
            comboBox1.SelectedIndex = 0;
            LoadPropertyData("All");
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Label lbl)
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
                else if (ctrl is Button btn)
                {
                    btn.Font = new Font("Cinzel", 12, FontStyle.Bold);
                }
                else if (ctrl is GroupBox gb)
                {
                    gb.Font = new Font("Cinzel", 10, FontStyle.Bold);
                    gb.BackColor = Color.Silver;
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a property type.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Please enter a Property ID.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string propertyId = textBox1.Text.Trim();
            propertyIdInt = int.Parse(propertyId);
            bool exists = false;

            try
            {
                connectdb();
                string query = "SELECT COUNT(*) FROM Property8 WHERE property_id = :pid";
                OracleCommand checkCmd = new OracleCommand(query, conn);
                checkCmd.Parameters.Add(new OracleParameter("pid", propertyId));
                int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                exists = count > 0;
                if (exists)
                {
                    string sellerQuery = "SELECT seller_id FROM Property8 WHERE property_id = :pid";
                    OracleCommand sellerCmd = new OracleCommand(sellerQuery, conn);
                    sellerCmd.Parameters.Add(new OracleParameter("pid", propertyId));
                    object sellerResult = sellerCmd.ExecuteScalar();

                    if (sellerResult != null && sellerResult != DBNull.Value)
                    {
                        sellerId = Convert.ToInt32(sellerResult);  
                    }
                    else
                    {
                        MessageBox.Show("Seller ID not found for this property.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        conn.Close();
                        return;
                    }
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
                return;
            }

            if (!exists)
            {
                MessageBox.Show("Property ID not found in the database.", "Invalid ID", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (radioButton10.Checked) // YES
            {
                try
                {
                    connectdb();
                    string agentQuery = "SELECT agent_id FROM Agent_Property8 WHERE property_id = :pid";
                    OracleCommand agentCmd = new OracleCommand(agentQuery, conn);
                    agentCmd.Parameters.Add(new OracleParameter("pid", propertyIdInt));
                    object agentResult = agentCmd.ExecuteScalar();

                    if (agentResult != null && agentResult != DBNull.Value)
                    {
                        agentId = Convert.ToInt32(agentResult);
                    }

                    string query = "SELECT price FROM Property8 WHERE property_id = :pid";
                    OracleCommand priceCmd = new OracleCommand(query, conn);
                    priceCmd.Parameters.Add(new OracleParameter("pid", propertyId));
                    object priceResult = priceCmd.ExecuteScalar();

                    if (priceResult == null || priceResult == DBNull.Value)
                    {
                        MessageBox.Show("Property price not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        conn.Close();
                        return;
                    }

                    decimal price = Convert.ToDecimal(priceResult);


                    int loanId = GenerateLoanId(); // okay
                    conn.Close();
                    Form6 f6 = new Form6(propertyIdInt, price, buyerId, agentId, sellerId, loanId);
                    f6.Show();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error retrieving data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else if (radioButton11.Checked) // NO
            {
                try
                {
                    connectdb();
                    string agentQuery = "SELECT agent_id FROM Agent_Property8 WHERE property_id = :pid";
                    OracleCommand agentCmd = new OracleCommand(agentQuery, conn);
                    agentCmd.Parameters.Add(new OracleParameter("pid", propertyIdInt));
                    object agentResult = agentCmd.ExecuteScalar();

                    if (agentResult != null && agentResult != DBNull.Value)
                    {
                        agentId = Convert.ToInt32(agentResult);
                    }
                    conn.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error retrieving agent ID: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    agentId = 0;
                }

                Form5 paymentForm = new Form5(buyerId, sellerId, propertyIdInt, agentId);
                paymentForm.Show();
                this.Close();
            }

            else
            {
                MessageBox.Show("Please select whether you want a loan.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private int GenerateLoanId()
        {
            try
            {
                connectdb();
                string sequenceQuery = "SELECT loan_id_seq.NEXTVAL FROM dual";
                OracleCommand sequenceCmd = new OracleCommand(sequenceQuery, conn);
                int loanId = Convert.ToInt32(sequenceCmd.ExecuteScalar());
                conn.Close();
                return loanId;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error retrieving next loan ID: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return -1; 
            }
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedType = comboBox1.SelectedItem.ToString();
            LoadPropertyData(selectedType);
        }


        private void LoadPropertyData(string propertyType)
        {
            try
            {
                connectdb();
                string query;

                if (propertyType == "All")
                {
                    query = @"
                SELECT property_id,type,price FROM Property8 
                WHERE sold_status = 'N'";
                }
                else
                {
                    query = @"
                SELECT property_id,type,price FROM Property8 
                WHERE type = :ptype 
                AND sold_status = 'N' ";
                }

                comm = new OracleCommand(query, conn);

                if (propertyType != "All")
                {
                    comm.Parameters.Add(new OracleParameter("ptype", propertyType));
                }

                da = new OracleDataAdapter(comm);
                dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.AutoResizeColumns();

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading property data: " + ex.Message);
            }
        }

        
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void radioButton2_CheckedChanged(object sender, EventArgs e) { }
        private void radioButton3_CheckedChanged(object sender, EventArgs e) { }
        private void radioButton4_CheckedChanged(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label9_Click(object sender, EventArgs e) { }
        private void label10_Click(object sender, EventArgs e) { }
        private void pictureBox4_Click(object sender, EventArgs e) { }
        private void pictureBox5_Click(object sender, EventArgs e) { }
        private void pictureBox6_Click(object sender, EventArgs e) { }
        private void pictureBox7_Click(object sender, EventArgs e) { }
        private void pictureBox8_Click(object sender, EventArgs e) { }
        private void pictureBox9_Click(object sender, EventArgs e) { }
        private void radioButton7_CheckedChanged(object sender, EventArgs e) { }
        private void radioButton10_CheckedChanged(object sender, EventArgs e) { }
        private void radioButton11_CheckedChanged(object sender, EventArgs e) { }
        private void label11_Click(object sender, EventArgs e) { }
        private void progressBar1_Click(object sender, EventArgs e) { }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string query = @"
    SELECT property_id,type,price
    FROM Property8
    WHERE price > (SELECT AVG(price) FROM Property8)
    AND property_id NOT IN (
        SELECT property_id FROM Transaction8)";
            try
            {
                connectdb();
                OracleCommand cmd = new OracleCommand(query, conn);
                OracleDataAdapter da = new OracleDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
