using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bank_Account_Manegment_Sysytem
{
    public partial class Form1 : Form
    {
        //sqlconnection string
        string constring = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=Bank;Integrated Security=True"; public Form1()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            try
            {
                using (SqlConnection con = new SqlConnection(constring))
                {
                    con.Open();

                    String query;

                    if (txtDateCreate.Text == "")
                    {
                        query = "INSERT INTO Accounts(FullName, Deposit, DateOfCreateAccount) VALUES(@fullname, @Deposit, GETDATE())";
                    }
                    else
                    {
                        query = "INSERT INTO Accounts(FullName, Deposit, DateOfCreateAccount) VALUES(@fullname, @Deposit, @Dateofcreated)";
                    }

                    SqlCommand comand = new SqlCommand(query, con);
                    comand.Parameters.AddWithValue("@fullname", txtAcountName.Text);
                    comand.Parameters.AddWithValue("@Deposit", txtDeposit.Text);

                    if (txtDateCreate.Text != "")
                    {
                        comand.Parameters.AddWithValue("@Dateofcreated", txtDateCreate.Text);
                    }

                    int rows = comand.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Accounts", con);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dataGridView1.DataSource = dt;

                        MessageBox.Show("success");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection(constring);
                con.Open();

                String query;
                query = "update Accounts set FullName = @fullname , Deposit= @Deposit ,Dateofcreated=@Dateofcreated where AccountId= @AccountId  ";

                SqlCommand comand = new SqlCommand(query, con);
                comand.Parameters.AddWithValue("@Fullname", txtAcountName.Text);
                comand.Parameters.AddWithValue("@Deposit", txtDeposit.Text);
                comand.Parameters.AddWithValue("@AccountId", txtAcountID.Text);
                comand.Parameters.AddWithValue("@Dateofcreated", txtDateCreate.Text);

                int rows = comand.ExecuteNonQuery();

                if (rows > 0)
                {
                    MessageBox.Show("success");
                }
                else
                {
                    MessageBox.Show("Need id");
                }

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                string query = "DELETE FROM Accounts WHERE AccountId = @AccountId";

                SqlConnection con = new SqlConnection(constring);
                con.Open();

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@AccountId", txtAcountID.Text);

                int results = cmd.ExecuteNonQuery();

                if (results > 0)
                {
                    MessageBox.Show("Deleted", "Waa la tiray",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Accounts", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                else
                {
                    MessageBox.Show("Error", "Kuma jiro",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // Clear TextBoxes
            txtAcountID.Clear();
            txtAcountName.Clear();
            txtDeposit.Clear();
            txtDateCreate.Clear();
            txtAcountName.Focus();
        }

        private void btnTotalCount_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection(constring);
                con.Open();

                String query = "select count(*) from Accounts";
                SqlCommand command = new SqlCommand(query, con);

                int total = (int)command.ExecuteScalar();
                btnTotalCount.Text = total.ToString();
                con.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
