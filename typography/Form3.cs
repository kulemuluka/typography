using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace typography
{
    public partial class Form3 : Form
    {
        int prod, print, id, price;
        string login;
        SqlConnection MyConnection;
        string connectionString = @"Data Source=LAPTOP-CEC8DG0R;Initial Catalog=ИвановаУП;Integrated Security=True;Encrypt=False";

        public Form3(int prod, int print, string login)
        {
            InitializeComponent();
            MyConnection = new SqlConnection(connectionString);
            this.prod = prod;
            this.print = print; 
            this.login = login;
            label1.Text = login + prod + print;
            LabelText();
            Price();
            label6.Text = price.ToString() + " руб.";
        }

        private void LabelText()
        {
            string ComDel = "Select Продукция.название + ' (' + Печать.название + ' печать)' from Печать, Продукция where Печать.id = @print and Продукция.id = @prod";
            SqlCommand cmd0 = new SqlCommand(ComDel, MyConnection);
            SqlParameter pr0 = new SqlParameter("@print", print + 1);
            SqlParameter pr1 = new SqlParameter("@prod", prod + 1);
            cmd0.Parameters.Add(pr0);
            cmd0.Parameters.Add(pr1);
            MyConnection.Close();
            MyConnection.Open();
            label1.Text = cmd0.ExecuteScalar().ToString();
            MyConnection.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Order();
            Close();
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            Price();
            label6.Text = (price * int.Parse(numericUpDown1.Value.ToString())).ToString() + " руб.";
        }

        private void Price()
        {
            string ComDel = "Select цена from Печать where id = @id";
            SqlCommand cmd0 = new SqlCommand(ComDel, MyConnection);
            SqlParameter pr0 = new SqlParameter("@id", print + 1);
            cmd0.Parameters.Add(pr0);
            MyConnection.Close();
            MyConnection.Open();
            price = int.Parse(cmd0.ExecuteScalar().ToString());
            MyConnection.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Order();
            Form5 form5 = new Form5(id);
            form5.ShowDialog();
        }

        private void Order()
        {
            string ComDel = "Select count(*) + 1 from Заказы";
            SqlCommand cmd0 = new SqlCommand(ComDel, MyConnection);
            MyConnection.Close();
            MyConnection.Open();
            id = int.Parse(cmd0.ExecuteScalar().ToString());
            MyConnection.Close();

            string MyCom = "insert into Заказы values(@id, @login, @print, @date, @prod, @amount, @format, @price, @inf, @comment, 1, 0)";
            SqlCommand cmd1 = new SqlCommand(MyCom, MyConnection);

            SqlParameter pr1 = new SqlParameter("@id", id);
            cmd1.Parameters.Add(pr1);
            SqlParameter pr2 = new SqlParameter("@login", login);
            cmd1.Parameters.Add(pr2);
            SqlParameter pr3 = new SqlParameter("@print", print + 1);
            cmd1.Parameters.Add(pr3);
            SqlParameter pr4 = new SqlParameter("@date", DateTime.Today);
            cmd1.Parameters.Add(pr4);
            SqlParameter pr5 = new SqlParameter("@prod", prod + 1);
            cmd1.Parameters.Add(pr5);
            SqlParameter pr6 = new SqlParameter("@amount", (int)numericUpDown1.Value);
            cmd1.Parameters.Add(pr6);
            SqlParameter pr7 = new SqlParameter("@format", numericUpDown2.Value.ToString() + " x " + numericUpDown3.Value.ToString());
            cmd1.Parameters.Add(pr7);
            SqlParameter pr8 = new SqlParameter("@price", price * (int)numericUpDown1.Value);
            cmd1.Parameters.Add(pr8);
            SqlParameter pr9 = new SqlParameter("@inf", richTextBox1.Text);
            cmd1.Parameters.Add(pr9);
            SqlParameter pr10 = new SqlParameter("@comment", richTextBox2.Text);
            cmd1.Parameters.Add(pr10);

            MyConnection.Open();
            cmd1.ExecuteNonQuery();
            MyConnection.Close();
        }
    }
}
