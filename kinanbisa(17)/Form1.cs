using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kinanbisa_17_
{
    public partial class form1 : Form
    {
        db_smkn10jktEntities db = new db_smkn10jktEntities();
        siswa table = null;
        public form1()
        {
            InitializeComponent();
            generateSiswa();
        }
        private void generateSiswa()
        {
            siswaBindingSource.ResumeBinding();
            siswaBindingSource.ResetBindings(false);
            siswaBindingSource.DataSource = db.siswas.ToList();
        }
        private void btnadd_Click(object sender, EventArgs e)
        {
            btnadd.Enabled = false;
            btnedit.Enabled = false;
            btndelete.Enabled = false;
            btnsave.Enabled = true;

            btncancel.Enabled = true;
            siswaBindingSource.SuspendBinding();
            table = null;


        }

        private void btnedit_Click(object sender, EventArgs e)
        {
            btnadd.Enabled = false;
            btnedit.Enabled = false;
            btndelete.Enabled = false;
            btnsave.Enabled = true;
            btncancel.Enabled = true;
            table = (siswa)siswaBindingSource.Current;
            siswaBindingSource.SuspendBinding();
            namaTextBox.Text = table.nama;
            kelasTextBox.Text = table.kelas;
            jenis_kelaminTextBox.Text = table.jenis_kelamin;

        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            table = (siswa)siswaBindingSource.Current;
            db.siswas.Remove(table);
            db.SaveChanges();
            generateSiswa();
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            if (table == null)
            {
                siswa s = new siswa()
                {
                    nama = namaTextBox.Text,
                    kelas = kelasTextBox.Text,
                    jenis_kelamin = jenis_kelaminTextBox.Text,
                };
                db.siswas.Add(s);
            }
            else
            {
                siswa s = db.siswas.Find(table.nis);
                s.nama = namaTextBox.Text;
                s.kelas = kelasTextBox.Text;
                s.jenis_kelamin = jenis_kelaminTextBox.Text;
            }
            db.SaveChanges();
            generateSiswa();

            btnadd.Enabled = true;
            btnedit.Enabled = true;
            btndelete.Enabled = true;

            btnsave.Enabled = false;
            btncancel.Enabled = false;

        }

        private void btncancel_Click(object sender, EventArgs e)
        {
            siswaBindingSource.ResumeBinding();
            btnadd.Enabled = true;
            btnedit.Enabled = true;
            btndelete.Enabled = true;
            btnsave.Enabled = false;
            btncancel.Enabled = false;

        }

        private void btninput_Click(object sender, EventArgs e)
        {
            namaTextBox.Text = "";
            kelasTextBox.Text = "";
            jenis_kelaminTextBox.Text = "";
            nisTextBox.Text = "";
            siswaBindingSource.SuspendBinding();
            table = null;
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private DataTable readCSV(string filepath)
        {
            var dt = new DataTable();

            File.ReadLines(filepath).Take(1)
                .SelectMany(x => x.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
                .ToList()
                .ForEach(x => dt.Columns.Add(x.Trim()));

            File.ReadLines(filepath).Skip(1)
                .Select(x => x.Split(';'))
                .ToList()
                .ForEach(line => dt.Rows.Add(line));

            return dt;
        }
        private void btnimport_Click(object sender, EventArgs e)
        {
            siswaBindingSource.SuspendBinding();
            OpenFileDialog ofd = new OpenFileDialog();
            DialogResult dresult = ofd.ShowDialog();
            if (dresult == DialogResult.OK)
            {
                DataTable dt = new DataTable();
                dt = readCSV(ofd.FileName);

                foreach (DataRow row in dt.Rows)
                {
                    siswa s = new siswa();
                    s.nama = row["nama"].ToString();
                    s.kelas = row["kelas"].ToString();
                    s.jenis_kelamin = row["jenis kelamin"].ToString();
                    db.siswas.Add(s);
                }
                db.SaveChanges();
                generateSiswa();
            }
            else
            {
                siswaBindingSource.ResumeBinding();
            }
        }
    }
}
