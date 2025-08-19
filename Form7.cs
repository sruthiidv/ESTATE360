using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DBS_Project
{
    public partial class Form7 : Form
    {
        
        public int SelectedEngineerId { get; private set; } = 0;
        public Form7()
        {
            this.MaximizeBox = false;
            InitializeComponent();

        }
        private void LoadSpecializations()
        {
            string connStr = "USER ID=SYSTEM;PASSWORD=sruthi;DATA SOURCE=localhost:1521/XE;TNS_ADMIN=C:\\Users\\sruth\\Oracle\\network\\admin";
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();
                OracleCommand cmd = new OracleCommand("SELECT DISTINCT specialization FROM Engineer8", conn);
                OracleDataReader reader = cmd.ExecuteReader();
                comboBox1.Items.Clear();
                comboBox1.Items.Add("All");
                while (reader.Read())
                {
                    comboBox1.Items.Add(reader.GetString(0));
                }
                comboBox1.SelectedIndex = 0;
                comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            }
        }

        private void Form7_Load(object sender, EventArgs e)
        {
            LoadEngineersData();
            ConfigureDataGridView();
            LoadSpecializations();
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is System.Windows.Forms.Label lbl)
                {
                    lbl.Font = new Font("Cinzel", 10, FontStyle.Bold);
                    lbl.BackColor = Color.Transparent;
                }
                else if (ctrl is CheckBox cb)
                {
                    cb.Font = new Font("Cinzel", 9, FontStyle.Bold);
                    cb.BackColor = Color.Silver;
                }
                else if (ctrl is RadioButton rb)
                {
                    rb.Font = new Font("Cinzel", 9, FontStyle.Bold);
                    rb.BackColor = Color.Silver;
                }
                else if (ctrl is Button btn)
                {
                    btn.Font = new Font("Cinzel", 10, FontStyle.Bold);
                }
            }
        }

        private void LoadEngineersData()
        {
            string connectionString = "USER ID=SYSTEM;PASSWORD=sruthi;DATA SOURCE=localhost:1521/XE;TNS_ADMIN=C:\\Users\\sruth\\Oracle\\network\\admin";
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                string query = @"
            SELECT engineer_id, name, contact_no, email, specialization, experience
            FROM Engineer8
            WHERE engineer_id IN (
                SELECT DISTINCT engineer_id FROM Engineer_Property8
            )";

                OracleDataAdapter da = new OracleDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridViewEngineerDetails.DataSource = dt;
            }
        }

        private void ConfigureDataGridView()
        {
            dataGridViewEngineerDetails.Columns["engineer_id"].Visible = false;
            dataGridViewEngineerDetails.Columns["name"].HeaderText = "Engineer Name";
            dataGridViewEngineerDetails.Columns["contact_no"].HeaderText = "Contact Number";
            dataGridViewEngineerDetails.Columns["email"].HeaderText = "Email";
            dataGridViewEngineerDetails.Columns["specialization"].HeaderText = "Specialization";
            dataGridViewEngineerDetails.Columns["experience"].HeaderText = "Experience (Years)";
        }

        private void dataGridViewEngineerDetails_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewEngineerDetails.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridViewEngineerDetails.SelectedRows[0];
                int engineerId = Convert.ToInt32(selectedRow.Cells["engineer_id"].Value);
                string engineerName = selectedRow.Cells["name"].Value.ToString();
                string engineerEmail = selectedRow.Cells["email"].Value.ToString();
                string engineerContact = selectedRow.Cells["contact_no"].Value.ToString();
                string specialization = selectedRow.Cells["specialization"].Value.ToString();
                int experience = Convert.ToInt32(selectedRow.Cells["experience"].Value);

                MessageBox.Show($"Selected Engineer: {engineerName}\nEmail: {engineerEmail}\nContact: {engineerContact}\nSpecialization: {specialization}\nExperience: {experience} years");
            }
        }

        private void btnSelectEngineer_Click(object sender, EventArgs e)
        {
            if (dataGridViewEngineerDetails.SelectedRows.Count > 0)
            {
                SelectedEngineerId = Convert.ToInt32(dataGridViewEngineerDetails.SelectedRows[0].Cells["engineer_id"].Value);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Please select an engineer.");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string selectedSpec = comboBox1.SelectedItem?.ToString();
            string query;

            if (string.IsNullOrEmpty(selectedSpec) || selectedSpec == "All")
            {
                query = "SELECT * FROM Engineer8 ORDER BY experience DESC";
            }
            else
            {
                query = "SELECT * FROM Engineer8 WHERE specialization = :spec ORDER BY experience DESC";
            }

            using (OracleConnection conn = new OracleConnection("USER ID=SYSTEM;PASSWORD=sruthi;DATA SOURCE=localhost:1521/XE;TNS_ADMIN=C:\\Users\\sruth\\Oracle\\network\\admin"))
            {
                OracleCommand cmd = new OracleCommand(query, conn);

                if (!string.IsNullOrEmpty(selectedSpec) && selectedSpec != "All")
                {
                    cmd.Parameters.Add("spec", OracleDbType.Varchar2).Value = selectedSpec;
                }

                OracleDataAdapter adapter = new OracleDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridViewEngineerDetails.DataSource = dt;
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedSpec = comboBox1.SelectedItem?.ToString();
            string query;

            if (string.IsNullOrEmpty(selectedSpec) || selectedSpec == "All")
            {
                query = "SELECT * FROM Engineer8";
            }
            else
            {
                query = "SELECT * FROM Engineer8 WHERE specialization = :spec";
            }

            using (OracleConnection conn = new OracleConnection("USER ID=SYSTEM;PASSWORD=sruthi;DATA SOURCE=localhost:1521/XE;TNS_ADMIN=C:\\Users\\sruth\\Oracle\\network\\admin"))
            {
                OracleCommand cmd = new OracleCommand(query, conn);

                if (!string.IsNullOrEmpty(selectedSpec) && selectedSpec != "All")
                {
                    cmd.Parameters.Add("spec", OracleDbType.Varchar2).Value = selectedSpec;
                }

                OracleDataAdapter adapter = new OracleDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridViewEngineerDetails.DataSource = dt;
            }
        }
    }
}

