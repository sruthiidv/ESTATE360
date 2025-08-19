using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Windows.Forms;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DBS_Project
{
    public partial class Form4 : Form
    {
        private int sellerId, propertyId, investorId;
        int agentId;
        private int engineerId = 0;

        public Form4(int sellerId)
        {
            InitializeComponent();
            this.sellerId = sellerId;

            this.WindowState = FormWindowState.Maximized;
            this.Location = new Point(550, 300);

            agentYesButton.Tag = "AgentGroup";
            agentNoButton.Tag = "AgentGroup";

            investmentYesButton.Tag = "InvestmentGroup";
            investmentNoButton.Tag = "InvestmentGroup";
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            agentId = 0;
            investorId = 0;

            if (investmentYesButton.Checked)
            {
                if (cmbInvestor.SelectedItem != null)
                {
                    ComboBoxItem selectedItem = (ComboBoxItem)cmbInvestor.SelectedItem;
                    investorId = (int)selectedItem.Value;
                }
                else
                {
                    MessageBox.Show("Please select an investor.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            if (agentYesButton.Checked)
            {
                if (cmbAgent.SelectedItem != null)
                {
                    ComboBoxItem selectedItem = (ComboBoxItem)cmbAgent.SelectedItem;
                    agentId = (int)selectedItem.Value;
                }
                else
                {
                    MessageBox.Show("Please select an agent.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            string connectionString = "USER ID=SYSTEM;PASSWORD=sruthi;DATA SOURCE=localhost:1521/XE;TNS_ADMIN=C:\\Users\\sruth\\Oracle\\network\\admin";
            string propertyType = comboBox1.SelectedItem.ToString();
            string priceString = textBox1.Text.Trim();
            decimal propertyPrice;
            if (!decimal.TryParse(priceString, out propertyPrice))
            {
                MessageBox.Show("Please enter a valid price.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (propertyPrice <= 0)
            {
                MessageBox.Show("The price must be greater than zero.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string plsql = @"
DECLARE  v_property_id INT;
BEGIN
    INSERT INTO Property8 (property_id, seller_id, type, price, sold_status)
    VALUES (property_seq.NEXTVAL, :seller_id, :type, :price, 'N')
    RETURNING property_id INTO :v_property_id;

     IF :engineer_id > 0 THEN
        INSERT INTO engineer_property8 (engineer_id, property_id)
        VALUES (:engineer_id, :v_property_id);
    END IF;
   
      IF :agent_id > 0 THEN
        INSERT INTO agent_property8 (agent_id, property_id)
        VALUES (:agent_id, :v_property_id);
    END IF;
  
       IF :investor_id > 0 THEN
        INSERT INTO investor_property8 (investor_id, property_id)
        VALUES (:investor_id, :v_property_id);
    END IF;

    COMMIT;
END;";

            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(plsql, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":seller_id", sellerId));
                        cmd.Parameters.Add(new OracleParameter(":type", propertyType));
                        cmd.Parameters.Add(new OracleParameter(":price", propertyPrice));
                        cmd.Parameters.Add(new OracleParameter(":v_property_id", propertyId));
                        cmd.Parameters.Add(new OracleParameter(":engineer_id", engineerId));
                        cmd.Parameters.Add(new OracleParameter(":agent_id", agentId));
                        cmd.Parameters.Add(new OracleParameter(":investor_id", investorId));

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Property added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }

                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }

            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string sql = @"
            SELECT property_id, type, price,sold_status
            FROM Property8
            WHERE seller_id = :sellerId";

                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    {
                        cmd.Parameters.Add("sellerId", OracleDbType.Int32).Value = sellerId;

                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                StringBuilder soldProperties = new StringBuilder();
                                soldProperties.AppendLine("🏠Properties Status:\n");

                                while (reader.Read())
                                {
                                    int pid = reader.GetInt32(0);
                                    string type = reader.GetString(1);
                                    decimal price = reader.GetDecimal(2);
                                    string soldStatus = reader.GetString(3);

                                    string statusMessage = (soldStatus == "N") ? "Not Sold" : "Sold";
                                    soldProperties.AppendLine($"ID: {pid}, Type: {type}, Price: ₹{price}, Status: {statusMessage}");
                                }

                                MessageBox.Show(soldProperties.ToString(), "Properties Status", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                Application.Exit();
                            }
                            else
                            {
                                MessageBox.Show("No properties.", "Properties Statu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error retrieving properties: " + ex.Message);
                }
            }

        }
        public class ComboBoxItem
        {
            public string Text { get; set; }
            public object Value { get; set; }

            public override string ToString()
            {
                return Text;
            }
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.LightGray;
            LoadAgentData();
            LoadInvestorData();
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is System.Windows.Forms.Label lbl)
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
            label6.BackColor = Color.Silver;
            label7.BackColor = Color.Silver;
        }

        private void LoadAgentData()
        {
            string connectionString = "USER ID=SYSTEM;PASSWORD=sruthi;DATA SOURCE=localhost:1521/XE;TNS_ADMIN=C:\\Users\\sruth\\Oracle\\network\\admin";
            string sql = "SELECT agent_id,name,commission FROM Agent8"; 

            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    {
                        OracleDataReader reader = cmd.ExecuteReader();
                        cmbAgent.Items.Clear(); 

                        while (reader.Read())
                        {
                            string name = reader["name"].ToString();
                            decimal commission = Convert.ToDecimal(reader["commission"]);
                            int id = Convert.ToInt32(reader["agent_id"]);
                            cmbAgent.Items.Add(new ComboBoxItem
                            {
                                Text = $"{name} (Commission: ₹{commission})",
                                Value = Convert.ToInt32(reader["agent_id"])

                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading agent data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadInvestorData()
        {
            string connectionString = "USER ID=SYSTEM;PASSWORD=sruthi;DATA SOURCE=localhost:1521/XE;TNS_ADMIN=C:\\Users\\sruth\\Oracle\\network\\admin";
            string sql = "SELECT investor_id,name,investment_amount FROM Investor8"; 

            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    {
                        OracleDataReader reader = cmd.ExecuteReader();
                        cmbInvestor.Items.Clear(); 

                        while (reader.Read())
                        {
                            string name = reader["name"].ToString();
                            decimal amount = Convert.ToDecimal(reader["investment_amount"]);
                            int id = Convert.ToInt32(reader["investor_id"]);
                            cmbInvestor.Items.Add(new ComboBoxItem
                            {
                                Text = $"{name} (Investment: ₹{amount})",
                                Value = Convert.ToInt32(reader["investor_id"])


                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading investor data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void agentYesButton_CheckedChanged(object sender, EventArgs e)
        {
            if (agentYesButton.Checked)
            {
                agentNoButton.Checked = false;
            }
        }

        private void agentNoButton_CheckedChanged(object sender, EventArgs e)
        {
            if (agentNoButton.Checked)
            {
                agentYesButton.Checked = false;
            }
        }

        private void investmentYesButton_CheckedChanged(object sender, EventArgs e)
        {
            if (investmentYesButton.Checked)
            {
                investmentNoButton.Checked = false;
            }
        }

        private void investmentNoButton_CheckedChanged(object sender, EventArgs e)
        {
            if (investmentNoButton.Checked)
            {
                investmentYesButton.Checked = false;
            }
        }

        private void comboBox3_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void comboBox4_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void agentYesButton_CheckedChanged_1(object sender, EventArgs e)
        {
            label6.Visible = cmbAgent.Visible = agentYesButton.Checked;
        }

        private void agentNoButton_CheckedChanged_1(object sender, EventArgs e)
        {
            label6.Visible = cmbAgent.Visible = !agentNoButton.Checked;
        }

        private void investmentYesButton_CheckedChanged_1(object sender, EventArgs e)
        {
            label7.Visible = cmbInvestor.Visible = investmentYesButton.Checked;
        }

        private void investmentNoButton_CheckedChanged_1(object sender, EventArgs e)
        {
            label7.Visible = cmbInvestor.Visible = !investmentNoButton.Checked;
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {


        }

        private void cmbAgent_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged_1(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                using (Form7 engineerForm = new Form7())
                {
                    if (engineerForm.ShowDialog() == DialogResult.OK)
                    {
                        engineerId = engineerForm.SelectedEngineerId;
                    }
                }
            }
        }

        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click_1(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged_1(object sender, EventArgs e)
        {

        }
    }
}
