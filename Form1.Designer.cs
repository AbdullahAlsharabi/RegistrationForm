using System;
using System.Drawing;
using System.Windows.Forms;

namespace RegistrationFormArabic
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblName;
        private Label lblEmail;
        private Label lblPhone;
        private Label lblGender;
        private Label lblBirthdate;
        private Label lblCountry;
        private Label lblColor;
        private Label lblColorValue;
        private TextBox txtName;
        private TextBox txtEmail;
        private TextBox txtPhone;
        private RadioButton rdoMale;
        private RadioButton rdoFemale;
        private DateTimePicker dtpBirthdate;
        private ComboBox cmbCountry;
        private Button btnPickColor;
        private Button btnRegister;
        private Button btnReset;
        private PictureBox picUser;
        private Button btnUpload;
        private Label lblSelectedColor;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblName = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblGender = new System.Windows.Forms.Label();
            this.lblBirthdate = new System.Windows.Forms.Label();
            this.lblCountry = new System.Windows.Forms.Label();
            this.lblColor = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.rdoMale = new System.Windows.Forms.RadioButton();
            this.rdoFemale = new System.Windows.Forms.RadioButton();
            this.dtpBirthdate = new System.Windows.Forms.DateTimePicker();
            this.cmbCountry = new System.Windows.Forms.ComboBox();
            this.btnPickColor = new System.Windows.Forms.Button();
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.picUser = new System.Windows.Forms.PictureBox();
            this.btnUpload = new System.Windows.Forms.Button();
            this.lblSelectedColor = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picUser)).BeginInit();
            this.SuspendLayout();
           
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(820, 520);
            this.Text = "نموذج تسجيل مستخدم";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.StartPosition = FormStartPosition.CenterScreen;
         
            int leftLabel = 670;
            int leftField = 360;
            int top = 40;
            int vgap = 42;
            
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(leftLabel, top);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(60, 20);
            this.lblName.Text = "الاسم الكامل:";
         
            this.txtName.Location = new System.Drawing.Point(leftField, top - 3);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(280, 27);
          
            top += vgap;
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(leftLabel, top);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(86, 20);
            this.lblEmail.Text = "البريد الإلكتروني:";
          
            this.txtEmail.Location = new System.Drawing.Point(leftField, top - 3);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(280, 27);
          
            top += vgap;
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new System.Drawing.Point(leftLabel, top);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(73, 20);
            this.lblPhone.Text = "رقم الجوال:";
           
            this.txtPhone.Location = new System.Drawing.Point(leftField, top - 3);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(280, 27);
           
            top += vgap;
            this.lblGender.AutoSize = true;
            this.lblGender.Location = new System.Drawing.Point(leftLabel, top);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(41, 20);
            this.lblGender.Text = "الجنس:";
          
            this.rdoMale.AutoSize = true;
            this.rdoMale.Location = new System.Drawing.Point(leftField + 180, top - 2);
            this.rdoMale.Name = "rdoMale";
            this.rdoMale.Size = new System.Drawing.Size(52, 24);
            this.rdoMale.TabStop = false;
            this.rdoMale.Text = "ذكر";
            this.rdoMale.UseVisualStyleBackColor = true;
           
            this.rdoFemale.AutoSize = true;
            this.rdoFemale.Location = new System.Drawing.Point(leftField + 100, top - 2);
            this.rdoFemale.Name = "rdoFemale";
            this.rdoFemale.Size = new System.Drawing.Size(56, 24);
            this.rdoFemale.TabStop = false;
            this.rdoFemale.Text = "أنثى";
            this.rdoFemale.UseVisualStyleBackColor = true;
           
            top += vgap;
            this.lblBirthdate.AutoSize = true;
            this.lblBirthdate.Location = new System.Drawing.Point(leftLabel, top);
            this.lblBirthdate.Name = "lblBirthdate";
            this.lblBirthdate.Size = new System.Drawing.Size(84, 20);
            this.lblBirthdate.Text = "تاريخ الميلاد:";
          
            this.dtpBirthdate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBirthdate.Location = new System.Drawing.Point(leftField, top - 3);
            this.dtpBirthdate.Name = "dtpBirthdate";
            this.dtpBirthdate.Size = new System.Drawing.Size(150, 27);
           
            top += vgap;
            this.lblCountry.AutoSize = true;
            this.lblCountry.Location = new System.Drawing.Point(leftLabel, top);
            this.lblCountry.Name = "lblCountry";
            this.lblCountry.Size = new System.Drawing.Size(44, 20);
            this.lblCountry.Text = "الدولة:";
           
            this.cmbCountry.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCountry.Location = new System.Drawing.Point(leftField, top - 3);
            this.cmbCountry.Name = "cmbCountry";
            this.cmbCountry.Size = new System.Drawing.Size(200, 28);
            this.cmbCountry.Items.AddRange(new object[] {
                "اليمن","السعودية","مصر","الإمارات","قطر","عُمان","البحرين","الأردن","فلسطين","سوريا","الكويت","العراق","المغرب","الجزائر","تونس"
            });
          
            top += vgap;
            this.lblColor.AutoSize = true;
            this.lblColor.Location = new System.Drawing.Point(leftLabel, top);
            this.lblColor.Name = "lblColor";
            this.lblColor.Size = new System.Drawing.Size(77, 20);
            this.lblColor.Text = "اللون المفضل:";
          
            this.btnPickColor.Location = new System.Drawing.Point(leftField, top - 5);
            this.btnPickColor.Name = "btnPickColor";
            this.btnPickColor.Size = new System.Drawing.Size(120, 32);
            this.btnPickColor.Text = "اختيار اللون";
            this.btnPickColor.UseVisualStyleBackColor = true;
            this.btnPickColor.Click += new System.EventHandler(this.btnPickColor_Click);
          
            this.lblSelectedColor.AutoSize = true;
            this.lblSelectedColor.Location = new System.Drawing.Point(leftField + 130, top);
            this.lblSelectedColor.Name = "lblSelectedColor";
            this.lblSelectedColor.Size = new System.Drawing.Size(118, 20);
            this.lblSelectedColor.Text = "لم يتم اختيار لون";
             
            this.picUser.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picUser.Location = new System.Drawing.Point(40, 40);
            this.picUser.Name = "picUser";
            this.picUser.Size = new System.Drawing.Size(200, 200);
            this.picUser.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
             
            this.btnUpload.Location = new System.Drawing.Point(40, 250);
            this.btnUpload.Name = "btnUpload";
            this.btnUpload.Size = new System.Drawing.Size(200, 35);
            this.btnUpload.Text = "تحميل صورة";
            this.btnUpload.UseVisualStyleBackColor = true;
            this.btnUpload.Click += new System.EventHandler(this.btnUpload_Click);
            
            this.btnRegister.Location = new System.Drawing.Point(360, 400);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(120, 40);
            this.btnRegister.Text = "تسجيل";
            this.btnRegister.UseVisualStyleBackColor = true;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
          
            this.btnReset.Location = new System.Drawing.Point(500, 400);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(120, 40);
            this.btnReset.Text = "مسح";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
         
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.lblGender);
            this.Controls.Add(this.rdoMale);
            this.Controls.Add(this.rdoFemale);
            this.Controls.Add(this.lblBirthdate);
            this.Controls.Add(this.dtpBirthdate);
            this.Controls.Add(this.lblCountry);
            this.Controls.Add(this.cmbCountry);
            this.Controls.Add(this.lblColor);
            this.Controls.Add(this.btnPickColor);
            this.Controls.Add(this.lblSelectedColor);
            this.Controls.Add(this.picUser);
            this.Controls.Add(this.btnUpload);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.btnReset);
            
            ((System.ComponentModel.ISupportInitialize)(this.picUser)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
