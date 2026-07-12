using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Label = System.Windows.Forms.Label;

namespace typography
{
    public partial class Form2 : Form
    {
        string L;

        public Form2(string login)
        {
            InitializeComponent();
            MyConnection = new SqlConnection(connectionString);
            L = login;
        }

        SqlConnection MyConnection;
        string connectionString = @"Data Source=LAPTOP-CEC8DG0R;Initial Catalog=ИвановаУП;Integrated Security=True;Encrypt=False";
        List<Label> labelList = new List<Label>();
        List<Panel> panelList = new List<Panel>();

        private void Form2_Load(object sender, EventArgs e)
        {
            Open("Продукция", label_Click1);
        }

        private void Open(string t, Action<object, EventArgs> m)
        {
            labelList.Clear();
            foreach(Panel p in panelList)
                p.Dispose();

            string ComDel = "Select count(*) from " + t;
            SqlCommand cmd1 = new SqlCommand(ComDel, MyConnection);
            MyConnection.Close();
            MyConnection.Open();
            int rows = int.Parse(cmd1.ExecuteScalar().ToString());
            MyConnection.Close();

            int x, y;
            for (int i = 0; i < rows; i++)
            {
                y = i / 4;
                x = i % 4;

                ComDel = "Select название from " + t + " where id = @id";
                cmd1 = new SqlCommand(ComDel, MyConnection);
                cmd1.Parameters.Add(new SqlParameter("@id", i + 1));
                MyConnection.Close();
                MyConnection.Open();
                string name = cmd1.ExecuteScalar().ToString();
                MyConnection.Close();

                ComDel = "Select картинка from " + t + " where id = @id";
                cmd1 = new SqlCommand(ComDel, MyConnection);
                cmd1.Parameters.Add(new SqlParameter("@id", i + 1));
                MyConnection.Close();
                MyConnection.Open();
                string img = cmd1.ExecuteScalar().ToString();
                MyConnection.Close();

                Panel panel = new Panel
                {
                    Parent = this,
                    Location = new Point(45 + 155 * x, 65 + y * 150),
                    Size = new Size(125, 140),
                    BorderStyle = BorderStyle.Fixed3D
                };
                PictureBox pictureBox = new PictureBox
                {
                    Parent = panel,
                    Location = new Point(10, 10),
                    Size = new Size(100, 100),
                    BorderStyle = BorderStyle.Fixed3D,
                    Image = Image.FromFile(img),
                    SizeMode = PictureBoxSizeMode.Zoom
                };
                Label label = new Label
                {
                    Parent = panel,
                    Text = name,
                    Location = new Point(10, 110),
                    Size = new Size(100, 20),
                    Font = new Font("Courier New", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204),
                    ForeColor = Color.FromArgb(164, 205, 212),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                label.Click += new EventHandler(m);
                labelList.Add(label);
                panelList.Add(panel);
            }
        }

        int iprod;

        private void label_Click1(object sender, EventArgs e)
        {
            Label prod = (Label)sender;
            iprod = labelList.FindIndex(x => x.Text == prod.Text);
            label1.Text = prod.Text + ". Типы печати";
            button1.Visible = true;
            Open("Печать", label_Click2);
        }

        private void label_Click2(object sender, EventArgs e)
        {
            Label print = (Label)sender;
            int iprint = labelList.FindIndex(x => x.Text == print.Text);
            Form3 form3 = new Form3(iprod, iprint, L);
            form3.ShowDialog();
            Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4(L);
            form4.ShowDialog();
            Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = "Продукция";
            button1.Visible = false;
            Open("Продукция", label_Click1);
        }
    }
}
