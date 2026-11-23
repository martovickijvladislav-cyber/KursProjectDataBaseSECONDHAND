using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SecondHand
{
    public partial class EditSupplierForm : Form
    {
        private string conString = "Host=localhost;Port=5432;Database=secondhand;Username=postgres;Password=4sdr3423#22";
        private int id;
        private bool edit;

        public EditSupplierForm()
        {
            InitializeComponent();
            edit = false;
        }
        public EditSupplierForm(int id, string name, string type, string phone_number, string supplier_email)
        {
            InitializeComponent();
            this.id = id;
            edit = true;
            textBox_supplier_name.Text = name;
            comboBox_supplier_type.Text = type;
            textBox_phone_number.Text = phone_number;
            textBox_supplier_email.Text = supplier_email;
        }

        

        private void button_OK_Click(object sender, EventArgs e)
        {
            NpgsqlConnection sqlconn = new NpgsqlConnection(conString);
            try
            {
                if (string.IsNullOrEmpty(textBox_supplier_name.Text) || string.IsNullOrEmpty(textBox_supplier_email.Text) || string.IsNullOrEmpty(comboBox_supplier_type.Text) || string.IsNullOrEmpty(textBox_phone_number.Text))
                {
                    MessageBox.Show("Ви не заповнили всі рядки");
                }
                else
                {
                    if (edit)
                    {
                        sqlconn.Open();
                        NpgsqlCommand command = new NpgsqlCommand("UPDATE supplier " +
                            "SET supplier_name = @supplier_name, phone_number = @phone_number, supplier_email = @supplier_email, supplier_type = @supplier_type " +
                            "WHERE supplier_id = @supplier_id;",
                            sqlconn);

                        command.Parameters.AddWithValue("supplier_name", textBox_supplier_name.Text);
                        command.Parameters.AddWithValue("phone_number", textBox_phone_number.Text);
                        command.Parameters.AddWithValue("supplier_email", textBox_supplier_email.Text);
                        command.Parameters.AddWithValue("supplier_type", comboBox_supplier_type.Text);
                        command.Parameters.AddWithValue("supplier_id", id);

                        command.ExecuteNonQuery();

                        Close();
                    }
                    else
                    {
                        sqlconn.Open();
                        NpgsqlCommand command = new NpgsqlCommand("INSERT INTO supplier " +
                            "(supplier_name, phone_number, supplier_email, supplier_type) " +
                            "VALUES (@supplier_name, @phone_number, @supplier_email, @supplier_type)",
                            sqlconn);

                        command.Parameters.AddWithValue("supplier_name", textBox_supplier_name.Text);
                        command.Parameters.AddWithValue("phone_number", textBox_phone_number.Text);
                        command.Parameters.AddWithValue("supplier_email", textBox_supplier_email.Text);
                        command.Parameters.AddWithValue("supplier_type", comboBox_supplier_type.Text);

                        command.ExecuteNonQuery();

                        Close();
                    }
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(@"ERORR: " + ex.Message);
            }
            finally
            {
                sqlconn.Close();
            }
        }

        private void button_Cancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
