using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace typography
{
    public partial class Form5 : Form
    {
        public Form5(int id)
        {
            InitializeComponent();
            MyConnection = new SqlConnection(connectionString);
            this.id = id;
        }

        int id;
        SqlConnection MyConnection;
        string connectionString = @"Data Source=LAPTOP-CEC8DG0R;Initial Catalog=ИвановаУП;Integrated Security=True;Encrypt=False";

        private void button2_Click(object sender, EventArgs e)
        {
            string ComDel = "update Заказы set оплачен = 1 where id = @id";
            SqlCommand cmd1 = new SqlCommand(ComDel, MyConnection);
            SqlParameter pr2 = new SqlParameter("@id", id);
            cmd1.Parameters.Add(pr2);
            MyConnection.Close();
            MyConnection.Open();
            cmd1.ExecuteNonQuery();
            MyConnection.Close();
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar))
                return;
            if (e.KeyChar == (char)Keys.Back)
                return;

            e.KeyChar = '\0';
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            label1.Text = "Заказ " + id;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 12 && textBox2.Text.Length == 2 && textBox4.Text.Length == 2 && textBox3.Text.Length == 3)
                button2.Enabled = true;
            else
                button2.Enabled = false;
        }
    }
}
