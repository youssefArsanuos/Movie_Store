using MovieStoreBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Movie_Store
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            
        }
        private void _RefreshHistory()
        {
            dvgHistory.AutoGenerateColumns = true;
            dvgHistory.DataSource = User.RentingHistory();
        }

        private void _RefreshCustomers()
        {
            dvgCustomers.AutoGenerateColumns = true;
            dvgCustomers.DataSource = User.GetAllCustomers();
        }

        private void _RefreshMovies()
        {
            dvgMovies.AutoGenerateColumns = true;
            dvgMovies.DataSource = User.GetAllMovies();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

            
        }

        private void tabPage4_Click(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            _RefreshHistory();
            _RefreshMovies();
            _RefreshCustomers();
        }

        private void MoviesDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tabPage2_Click_1(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            _RefreshHistory();
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void btnSCus_Click(object sender, EventArgs e)
        {
            
        }

        private void dataGridView1_CellContentClick_2(object sender, DataGridViewCellEventArgs e)
        {
            _RefreshMovies();
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            _RefreshCustomers();
        }

        private void btnSCus_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFName.Text) ||
                string.IsNullOrWhiteSpace(txtLName.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text))
            {

                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            
            }
            Customer cus = new Customer(txtFName.Text.ToString(), txtLName.Text.ToString(), txtPhone.Text.ToString());
            if (User.AddCutomer(cus))
            {
                MessageBox.Show("Customer Added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _RefreshCustomers();
            }
            else
            {
                MessageBox.Show("An error occurred. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            txtFName.Clear();
            txtLName.Clear();
            txtPhone.Clear();


        }

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true; 
            }
        }

        private void Add_Movie_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMName.Text) ||
               string.IsNullOrWhiteSpace(txtMType.Text) ||
               string.IsNullOrWhiteSpace(txtNoOfCopies.Text)||
               string.IsNullOrWhiteSpace(txtPricePerDay.Text))
            {

                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int copies = int.Parse(txtNoOfCopies.Text);
            int price = int.Parse(txtPricePerDay.Text);
            Movie M = new Movie(txtMName.Text.ToString(),copies,txtMType.Text.ToString(),price);
            if (User.AddMovie(M))
            {
                MessageBox.Show("Movie added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _RefreshMovies();
            }
            else
            {
                MessageBox.Show("An error occurred. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            txtMName.Clear();
            txtMType.Clear();
            txtNoOfCopies.Clear();
            txtPricePerDay.Clear();

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMId.Text))
            {

                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (MessageBox.Show("Are you sure you want to delete this movie?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (User.RemoveMovie(txtMId.Text.ToString()))
                {
                    MessageBox.Show("Movie deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefreshMovies();
                }
                else
                {
                    MessageBox.Show("An error occurred. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                txtMId.Clear();
            }

        }

        private void label4_Click_1(object sender, EventArgs e)
        {

        }

        private void Edit_Movie_Click(object sender, EventArgs e)
        {

        }

        private void btnEditM_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEMId.Text) ||
               string.IsNullOrWhiteSpace(txtEMName.Text) ||
               string.IsNullOrWhiteSpace(txtEMType.Text) ||
               string.IsNullOrWhiteSpace(txtEMNoOfCopies.Text) ||
               string.IsNullOrWhiteSpace(txtEMPricePerDay.Text))
            {

                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int copies = int.Parse(txtEMNoOfCopies.Text);
            int price = int.Parse(txtEMPricePerDay.Text);
            if (User.EditMovie(txtEMId.Text.ToString(), txtEMName.Text.ToString(), copies, txtEMType.Text.ToString(), price))
            {
                MessageBox.Show("Movie edited successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _RefreshMovies();
            }
            else
            {
                MessageBox.Show("An error occurred. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            txtEMId.Clear();
            txtEMName.Clear();
            txtEMType.Clear();
            txtEMNoOfCopies.Clear();
            txtEMPricePerDay.Clear();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtPricePerDay_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNoOfCopies_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRCId.Text) ||
               string.IsNullOrWhiteSpace(txtRMId.Text) ||
               string.IsNullOrWhiteSpace(txtRNoOfDays.Text))
            {

                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int Days = int.Parse(txtRNoOfDays.Text);
            if (User.RentMovie(txtRCId.Text.ToString(), txtRMId.Text.ToString(), Days))
            {
                int cost = User.ReturnCost(txtRMId.Text.ToString(), Days);
                MessageBox.Show($"Movie rented successfully.\nTotal Cost: {cost}",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                _RefreshHistory();
                _RefreshMovies();
            }
            else
            {
                MessageBox.Show("An error occurred. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            txtRCId.Clear();
            txtRMId.Clear();
            txtRNoOfDays.Clear();
         
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRentID.Text)) 
            {

                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (User.BackMovie(txtRentID.Text.ToString()))
            {
                int fee=User.ChecklateFee(txtRentID.Text.ToString())*10;
                MessageBox.Show("Movie Backed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _RefreshHistory();
                _RefreshMovies();
                if (fee > 0)
                {
                    MessageBox.Show($"Late Fee: {fee} $","Late Fee", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("An error occurred. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            txtRentID.Clear();
        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click_2(object sender, EventArgs e)
        {

        }

        private void txtEditCPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void btnECus_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEditCId.Text) ||
               string.IsNullOrWhiteSpace(txtEditCFName.Text) ||
               string.IsNullOrWhiteSpace(txtEditCLName.Text) ||
               string.IsNullOrWhiteSpace(txtEditCPhone.Text))
            {

                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (User.EditCustomer(txtEditCId.Text.ToString(), txtEditCFName.Text.ToString(), txtEditCLName.Text.ToString(), txtEditCPhone.Text.ToString()))
            {
                MessageBox.Show("Customer edited successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _RefreshCustomers();
            }
            else
            {
                MessageBox.Show("An error occurred. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            txtEditCId.Clear();
            txtEditCFName.Clear();
            txtEditCLName.Clear();
            txtEditCPhone.Clear();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDelCus.Text))
            {

                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (MessageBox.Show("Are you sure you want to delete this customer?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (User.RemoveCutomer(txtDelCus.Text.ToString()))
                {
                    MessageBox.Show("Customer deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefreshCustomers();
                }
                else
                {
                    MessageBox.Show("An error occurred. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                txtDelCus.Clear();
            }
        }
    }
}
