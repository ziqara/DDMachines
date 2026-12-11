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

namespace WindowsFormsApp1
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

            // Логотип копируется в bin при сборке (см. AdminFormApp.csproj).
            // Если его нет, форма входа просто открывается без картинки.
            string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "image.png");

            if (File.Exists(imagePath))
            {
                logobox.SizeMode = PictureBoxSizeMode.Zoom;
                logobox.Image = Image.FromFile(imagePath);
            }
        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            string enteredLogin = loginTextBox.Text;
            string enteredPassword = passwordTextBox.Text;

            if (enteredLogin == "admin" && enteredPassword == "admin123")
            {
                // Устанавливаем результат "OK" и закрываем форму
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль.");
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
           
        }
    }
}
