using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace RegistrationFormArabic
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string gender = rdoMale.Checked ? "ذكر" : (rdoFemale.Checked ? "أنثى" : "غير محدد");
            string birth = dtpBirthdate.Value.ToString("yyyy-MM-dd");
            string country = cmbCountry.SelectedItem == null ? "غير محدد" : cmbCountry.SelectedItem.ToString();
            string favoriteColor = lblSelectedColor.Text;

            string info = "تم تسجيل البيانات بنجاح ✅" + Environment.NewLine + Environment.NewLine +
                          $"الاسم: {name}{Environment.NewLine}" +
                          $"البريد الإلكتروني: {email}{Environment.NewLine}" +
                          $"رقم الجوال: {phone}{Environment.NewLine}" +
                          $"الجنس: {gender}{Environment.NewLine}" +
                          $"تاريخ الميلاد: {birth}{Environment.NewLine}" +
                          $"الدولة: {country}{Environment.NewLine}" +
                          $"اللون المفضل: {favoriteColor}";

            MessageBox.Show(info, "نموذج تسجيل مستخدم", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtName.Text = "";
            txtEmail.Text = "";
            txtPhone.Text = "";
            rdoMale.Checked = false;
            rdoFemale.Checked = false;
            dtpBirthdate.Value = DateTime.Now;
            cmbCountry.SelectedIndex = -1;
            lblSelectedColor.Text = "لم يتم اختيار لون";
            picUser.Image = null;
            txtName.Focus();
        }

        private void btnPickColor_Click(object sender, EventArgs e)
        {
            using (var colorDialog = new ColorDialog())
            {
                if (colorDialog.ShowDialog() == DialogResult.OK)
                {
                    lblSelectedColor.Text = colorDialog.Color.Name;
                }
            }
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "صور|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var imgTemp = Image.FromFile(ofd.FileName))
                        {
                            picUser.Image = new Bitmap(imgTemp);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("تعذر تحميل الصورة: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
