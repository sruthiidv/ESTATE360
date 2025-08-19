using System;
using System.Data;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace DBS_Project
{
    public partial class Form6 : Form
    {
        OracleConnection conn;
        OracleCommand comm;
        OracleDataAdapter da;
        DataSet ds;
        DataTable dt;
        DataRow dr;

        private decimal propertyPrice;
        private int propertyId, loanId;
        private int buyerId, agentId, sellerId;

        public void connectdb()
        {
            string constring = "USER ID=SYSTEM;PASSWORD=sruthi;DATA SOURCE=localhost:1521/XE;TNS_ADMIN=C:\\Users\\sruth\\Oracle\\network\\admin";
            conn = new OracleConnection(constring);
            conn.Open();
        }

        public Form6(int propId, decimal price, int buyerID, int agentID, int sellerID, int loanID)
        {
            this.MaximizeBox = false;
            InitializeComponent();
            propertyId = propId;
            propertyPrice = price;
            buyerId = buyerID;
            agentId = agentID;
            loanId = loanID;
            sellerId = sellerID;

            this.StartPosition = FormStartPosition.Manual;
            this.Location = new System.Drawing.Point(400, 250);

            this.textBox1.TextChanged += textBox1_TextChanged;
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            label3.BackColor = Color.Transparent;
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is System.Windows.Forms.Label lbl && lbl.Name != "label3")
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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(textBox1.Text, out decimal loanPercent))
            {
                if (loanPercent >= 0 && loanPercent <= 100)
                {
                    decimal loanAmount = (loanPercent / 100m) * propertyPrice;
                    decimal remainingAmount = propertyPrice - loanAmount;
                    textBox2.Text = remainingAmount.ToString("F2");
                }
                else
                {
                    textBox2.Text = "Invalid %";
                }
            }
            else
            {
                textBox2.Text = "";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(textBox1.Text, out decimal loanPercent) && loanPercent > 0)
            {
                try
                {
                    connectdb();

                    string loanIdQuery = "SELECT loan_id_seq.NEXTVAL FROM dual";
                    OracleCommand loanCmd = new OracleCommand(loanIdQuery, conn);
                    loanId = Convert.ToInt32(loanCmd.ExecuteScalar());

                    decimal loanAmount = (loanPercent / 100m) * propertyPrice;
                    string insertLoanQuery = "INSERT INTO loan8 (loan_id, loan_amount) VALUES (:loanId,:loanAmount)";
                    OracleCommand insertLoanCmd = new OracleCommand(insertLoanQuery, conn);
                    insertLoanCmd.Parameters.Add(new OracleParameter("loanId", loanId));
                    insertLoanCmd.Parameters.Add(new OracleParameter("loanAmount", loanAmount));

                    insertLoanCmd.ExecuteNonQuery();
                    string insertLoanBuyerQuery = "INSERT INTO loan_buyer8 (loan_id, buyer_id, property_id) VALUES (:loanId, :buyerId, :propertyId)";
                    OracleCommand insertLoanBuyerCmd = new OracleCommand(insertLoanBuyerQuery, conn);
                    insertLoanBuyerCmd.Parameters.Add("loanId", loanId);
                    insertLoanBuyerCmd.Parameters.Add("buyerId", buyerId);
                    insertLoanBuyerCmd.Parameters.Add("propertyId", propertyId);
                    insertLoanBuyerCmd.ExecuteNonQuery();
                    Form5 paymentForm = new Form5(buyerId, sellerId, propertyId, agentId);
                    paymentForm.Show();
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error processing loan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid loan percentage.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
