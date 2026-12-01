using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace stoktakipp
{
    public partial class Form1 : Form
    {
        // .edmx dosyasındaki DbContext sınıf adıyla eşleşmelidir (genelde StokTakipDBEntities olur)
        StokTakipDBEntities stk = new StokTakipDBEntities();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            KategorileriListele();
            TedarikcileriListele();
        }

        private void KategorileriListele()
        {
            var kategori = stk.Kategoriler
                .Select(y => new
                {
                    y.KategoriID,
                    y.KategoriAdi
                })
                .ToList();

            dgKategoriler.Rows.Clear();
            dgKategoriler.Columns.Clear();
            dgKategoriler.Columns.Add("Id", "Kategori ID");
            dgKategoriler.Columns.Add("KategoriAdi", "Kategori Adı");

            foreach (var item in kategori)
            {
                int satirno = dgKategoriler.Rows.Add(item.KategoriID, item.KategoriAdi);
                dgKategoriler.Rows[satirno].DefaultCellStyle.BackColor =
                    satirno % 2 == 0 ? Color.LightBlue : Color.White;
            }

            dgKategoriler.ForeColor = Color.Black;
        }

        private void TedarikcileriListele()
        {
            dgTedarikciler.DataSource = stk.Tedarikciler
                .Select(y => new
                {
                    y.TedarikciID,
                    y.TedarikciAdi,
                    y.YetkiliKisi,
                    y.Telefon,
                    y.Email
                })
                .ToList();
        }
    }
}