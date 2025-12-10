using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Практическая_1.FolderModel;

namespace Практическая_1.FolderModel
{
    public partial class UserControl1 : UserControl
    {
        public UserControl1()
        {
            InitializeComponent();
        }
        public static ModelDB DB = new ModelDB();
        List<Table_Motorbike> Motorbike = DB.Table_Motorbike.ToList();
        int AccNumber = 0;

        private void Loading()
        {
            Fill(Motorbike[AccNumber]);
        }
        private void Loading(bool Incr)
        {
            if (Incr == true && Motorbike.Count > AccNumber + 2)
                AccNumber++;
            else if (Incr == false && 0 <= AccNumber - 1)
                AccNumber--;
            else
                return;
        }

        public void Fill(Table_Motorbike Motorbike)
        {
            labelIDData.Text = Motorbike.ID.ToString();
            labelModelData.Text = Motorbike.Model;
            labelBrandData.Text = Motorbike.Brand;
            labelPriceData.Text = Motorbike.Price.ToString();
            labelHorsepowerData.Text = Motorbike.Horsepower.ToString();
            labelMileageData.Text = Motorbike.Mileage.ToString();
            pictureBox1.Image = Image.FromFile($@"Pictures\{Motorbike.Picture}");
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            Loading();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Loading(false);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Loading(true);
        }
    }
}
