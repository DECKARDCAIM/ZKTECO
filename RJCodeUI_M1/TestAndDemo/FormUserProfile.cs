using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using RJCodeUI_M1.Data;
using RJCodeUI_M1.Models;

namespace RJCodeUI_M1.TestAndDemo
{
    public partial class FormUserProfile : RJForms.RJChildForm
    {
        private User currentUser;
        private readonly UserData userData = new UserData();

        public FormUserProfile()
        {
            InitializeComponent();
        }

        public FormUserProfile(User user)
        {
            InitializeComponent();

            currentUser = user;
            if (currentUser != null)
            {
                txtUsername.Text = currentUser.Username ?? "";
                txtFirstName.Text = currentUser.FirstName ?? "";
                txtLastName.Text = currentUser.LastName ?? "";
                txtEmail.Text = currentUser.Email ?? "";
                txtPhoneNumber.Text = currentUser.PhoneNumber ?? "";
                dpBirthdate.Value = currentUser.Birthdate != default ? currentUser.Birthdate : DateTime.Now;
                pbPhoto.Image = currentUser.ProfilePicture ?? Properties.Resources.userProfile;
            }
        }

        private void btnAddPhoto_Click(object sender, EventArgs e)
        {
            try
            {
                using (var ofd = new OpenFileDialog())
                {
                    ofd.Title = "Seleccionar fotografía de perfil";
                    ofd.Filter = "Archivos de imagen (*.jpg; *.jpeg; *.png; *.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                    ofd.FilterIndex = 1;
                    ofd.RestoreDirectory = true;

                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        // Cargar imagen en memoria sin bloquear el archivo en disco
                        byte[] imageBytes = File.ReadAllBytes(ofd.FileName);
                        using (var ms = new MemoryStream(imageBytes))
                        {
                            var originalImg = Image.FromStream(ms);
                            pbPhoto.Image = new Bitmap(originalImg);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la imagen: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeletePhoto_Click(object sender, EventArgs e)
        {
            pbPhoto.Image = Properties.Resources.userProfile;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentUser == null)
                {
                    MessageBox.Show("No se encontró una sesión de usuario activa para actualizar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string username = txtUsername.Text.Trim();
                string firstName = txtFirstName.Text.Trim();
                string lastName = txtLastName.Text.Trim();
                string email = txtEmail.Text.Trim();
                string phone = txtPhoneNumber.Text.Trim();
                string currentPass = txtCurrentPassword.Text;
                string newPass = txtNewPassword.Text;
                string confirmPass = txtConfirmNewPass.Text;

                // Validaciones
                if (string.IsNullOrWhiteSpace(username))
                {
                    MessageBox.Show("Por favor ingrese un nombre de usuario válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUsername.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(email))
                {
                    MessageBox.Show("Por favor ingrese una dirección de correo electrónico.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEmail.Focus();
                    return;
                }

                // Si se desea cambiar la contraseña
                if (!string.IsNullOrEmpty(newPass))
                {
                    if (string.IsNullOrEmpty(currentPass))
                    {
                        MessageBox.Show("Debe ingresar su contraseña actual para establecer una nueva contraseña.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtCurrentPassword.Focus();
                        return;
                    }

                    if (newPass != confirmPass)
                    {
                        MessageBox.Show("La nueva contraseña y su confirmación no coinciden.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtConfirmNewPass.Focus();
                        return;
                    }
                }

                // Asignar datos al objeto de usuario
                currentUser.Username = username;
                currentUser.FirstName = firstName;
                currentUser.LastName = lastName;
                currentUser.FullName = (firstName + " " + lastName).Trim();
                currentUser.Email = email;
                currentUser.PhoneNumber = phone;
                currentUser.Birthdate = dpBirthdate.Value;
                currentUser.ProfilePicture = pbPhoto.Image ?? Properties.Resources.userProfile;

                // Guardar en la base de datos PostgreSQL
                bool success = userData.UpdateProfile(currentUser, currentPass, newPass);

                if (success)
                {
                    // Limpiar campos de contraseña
                    txtCurrentPassword.Text = "";
                    txtNewPassword.Text = "";
                    txtConfirmNewPass.Text = "";

                    // Actualizar barra superior de MainForm inmediatamente
                    var mainForm = Application.OpenForms.OfType<MainForm>().FirstOrDefault();
                    if (mainForm != null)
                    {
                        mainForm.UpdateUserInfo(currentUser);
                    }

                    MessageBox.Show("Perfil y fotografía de usuario actualizados con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No se pudo actualizar el perfil. Verifique la conexión a la base de datos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al guardar perfil", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
