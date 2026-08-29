using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RJCodeUI_M1.Settings;
using System.Diagnostics;

namespace RJCodeUI_M1
{
    public partial class LoginForm : RJForms.RJBaseForm
    {

        #region -> Constructor

        public LoginForm()
        {
            InitializeComponent();

            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;

            AddControlBox();
            ApplyAppearanceSettings();

            //Agregar una linea
            var line = new Control();
            line.Size = new Size(lblDescription.Width - 10, 1);
            line.BackColor = Color.LightGray;
            line.Location = new Point(lblDescription.Left + 5, lblTitle.Bottom + 15);
            icoBanner.Controls.Add(line);
        }
        #endregion

        #region -> Métodos privados

        private void AddControlBox()
        {//Agregar los botones de control (Maximizar, cerrar y minimizar)
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnMinimize);
            this.btnClose.Height = 20;
            this.btnClose.Location = new Point(this.Width - btnClose.Width, 0);

            this.btnMinimize.Height = 20;
            this.btnMinimize.Location = new Point(this.btnClose.Location.X - btnMinimize.Width, 0);
        }
        private void ApplyAppearanceSettings()
        {//Aplicar las propiedades de apariencia de la configuración.

            this.PrimaryForm = true;//Establecer como formulario primario.
            this.Resizable = false;//Establecer que el formulario no se puede cambiar de tamaño desde los bordes.
            this.BorderSize = 0;//Quitar el borde.
            this.BackColor = UIAppearance.BackgroundColor;//Establecer el color de fondo

            if (UIAppearance.Theme == UITheme.Light)//si el tema es CLARO, establecer los botones de maximizar, minimizar y cerrar en negro.
            {
                this.btnClose.Image = Properties.Resources.CloseDark;
                this.btnMaximize.Image = Properties.Resources.MaximizeDark;
                this.btnMinimize.Image = Properties.Resources.MinimizeDark;
            }

        }
        private void Login()
        {//Metodo para iniciar sesión

            //Validar campos
            if (string.IsNullOrWhiteSpace(txtUser.Text))
            {
                lblMessage.Text = "*Por favor, ingrese su nombre de usuario";
                lblMessage.Visible = true;
                return;
            }
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblMessage.Text = "*Por favor, introduzca su contraseña";
                lblMessage.Visible = true;
                return;
            }

            try
            {
                //Login contra PostgreSQL
                var user = new Models.User().Login(txtUser.Text.Trim(), txtPassword.Text);

                if (user != null)
                {
                    var mainForm = new MainForm(user);
                    mainForm.Show();
                    this.Hide();

                    //Volver a mostrar el formulario de inicio de sesión y borrar los campos si el formulario principal es cerrado.
                    mainForm.FormClosed += new FormClosedEventHandler(MainForm_Logout);
                }
                else
                {
                    lblMessage.Text = "*Nombre de usuario o contraseña incorrecta";
                    lblMessage.Visible = true;
                }
            }
            catch (Exception)
            {
                lblMessage.Text = "*Error de conexión: Verifique PostgreSQL / App.config";
                lblMessage.Visible = true;
            }
        }
        private void Logout()
        {//Metodo para cuando se cierra sesion desde el formulario principal.
            txtPassword.Clear();
            txtUser.Clear();
            lblMessage.Visible = false;
            lblCaption.Select();
            this.Show();//Volver a mostrar el formulario de inicio de sesión.
        }
        #endregion

        #region -> Anulaciones

        protected override void CloseWindow()
        {//Anular el metodo (Para quitar el cuadro de mensaje si se desea salir de la app ) y simplemente salir de aplicación, Esto es opcional.
            Application.Exit();//Salir de aplicacíon.
        }
        #endregion

        #region -> Métodos de evento

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Login();
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                Login();
        }

        private void MainForm_Logout(object sender, FormClosedEventArgs e)
        {//Evento cuando se cierra el formulario principal.
            Logout();
        }
        private void biYoutube_Click(object sender, EventArgs e)
        {
            Process.Start("https://youtube.com/rjcodeadvanceen");
        }
        private void biWebPage_Click(object sender, EventArgs e)
        {
            Process.Start("https://rjcodeadvance.com/");
        }
        private void biGitHub_Click(object sender, EventArgs e)
        {
            Process.Start("https://github.com/rjcodeadvance");
        }
        private void biFacebook_Click(object sender, EventArgs e)
        {
            Process.Start("https://www.facebook.com/RJCodeAdvance");
        }

        private void lblForgotPass_Click(object sender, EventArgs e)
        {
            using (var prompt = new Form())
            {
                prompt.Width = 430;
                prompt.Height = 270;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.MaximizeBox = false;
                prompt.MinimizeBox = false;
                prompt.Text = "Recuperar Contraseña";
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.BackColor = Color.FromArgb(240, 245, 249);

                var lblInstruction = new Label()
                {
                    Left = 25,
                    Top = 18,
                    Text = "Ingrese su usuario o correo electrónico registrado:",
                    Width = 360,
                    Font = new Font("Verdana", 9f)
                };

                var txtUsername = new TextBox()
                {
                    Left = 25,
                    Top = 40,
                    Width = 360,
                    Font = new Font("Verdana", 9.5f),
                    Text = txtUser.Text.Trim()
                };

                var lblTempPrompt = new Label()
                {
                    Left = 25,
                    Top = 80,
                    Text = "Nueva Contraseña Temporal:",
                    Width = 360,
                    Font = new Font("Verdana", 9f),
                    ForeColor = Color.FromArgb(100, 100, 120)
                };

                var txtTempPass = new TextBox()
                {
                    Left = 25,
                    Top = 102,
                    Width = 360,
                    Font = new Font("Verdana", 11.5f, FontStyle.Bold),
                    ForeColor = Color.FromArgb(49, 42, 81),
                    BackColor = Color.White,
                    ReadOnly = true,
                    Text = ""
                };

                var btnConfirm = new Button()
                {
                    Text = "Generar Clave",
                    Left = 165,
                    Width = 115,
                    Height = 34,
                    Top = 165,
                    BackColor = Color.FromArgb(55, 159, 113),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Verdana", 8.5f, FontStyle.Bold)
                };
                btnConfirm.FlatAppearance.BorderSize = 0;

                var btnCancel = new Button()
                {
                    Text = "Cancelar",
                    Left = 290,
                    Width = 95,
                    Height = 34,
                    Top = 165,
                    DialogResult = DialogResult.Cancel,
                    BackColor = Color.FromArgb(234, 79, 82),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Verdana", 8.5f, FontStyle.Bold)
                };
                btnCancel.FlatAppearance.BorderSize = 0;

                var btnAccept = new Button()
                {
                    Text = "Aceptar",
                    Left = 285,
                    Width = 100,
                    Height = 34,
                    Top = 165,
                    DialogResult = DialogResult.OK,
                    BackColor = Color.FromArgb(55, 159, 113),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Verdana", 9f, FontStyle.Bold),
                    Visible = false
                };
                btnAccept.FlatAppearance.BorderSize = 0;

                string matchedUsername = null;

                btnConfirm.Click += (s, ev) =>
                {
                    string userInput = txtUsername.Text.Trim();
                    if (string.IsNullOrWhiteSpace(userInput))
                    {
                        MessageBox.Show("Por favor, ingrese un usuario o correo válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var userData = new Data.UserData();
                    if (userData.ResetPassword(userInput, out string tempPass, out string matchedUser, out string fullName))
                    {
                        matchedUsername = matchedUser;
                        txtTempPass.Text = tempPass;
                        txtUsername.ReadOnly = true;

                        // Ocultar botones iniciales y mostrar únicamente el botón Aceptar
                        btnConfirm.Visible = false;
                        btnCancel.Visible = false;
                        btnAccept.Visible = true;
                        prompt.AcceptButton = btnAccept;

                        // Enfocar y seleccionar la clave para copiarla manualmente (Ctrl + C)
                        txtTempPass.Focus();
                        txtTempPass.SelectAll();
                    }
                    else
                    {
                        MessageBox.Show("No se encontró ningún usuario o correo activo registrado con ese nombre.", "Usuario no encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                };

                prompt.Controls.Add(lblInstruction);
                prompt.Controls.Add(txtUsername);
                prompt.Controls.Add(lblTempPrompt);
                prompt.Controls.Add(txtTempPass);
                prompt.Controls.Add(btnConfirm);
                prompt.Controls.Add(btnCancel);
                prompt.Controls.Add(btnAccept);
                prompt.AcceptButton = btnConfirm;
                prompt.CancelButton = btnCancel;

                if (prompt.ShowDialog(this) == DialogResult.OK)
                {
                    if (!string.IsNullOrEmpty(matchedUsername))
                    {
                        txtUser.Text = matchedUsername;
                    }
                    txtPassword.Clear();
                    lblMessage.Visible = false;
                    txtPassword.Focus();
                }
            }
        }
        #endregion

        private void LoginForm_Load(object sender, EventArgs e)
        {
            
        }
        
    }
}
