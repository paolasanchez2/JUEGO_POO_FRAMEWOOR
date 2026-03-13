using System;
using System.Drawing;
using System.Windows.Forms;
using JUEGO_POO_FRAMEWOOR.Clases;

namespace JUEGO_POO_FRAMEWOOR
{
    public partial class Form1 : Form
    {
        Personaje jugador;
        Personaje enemigo;
        Random random = new Random();

        // Controles
        ComboBox cmbPersonaje;
        Button btnCrear, btnAtacar, btnEspecial, btnCurar;
        ProgressBar pbVidaJugador, pbVidaEnemigo;
        PictureBox pbJugador, pbEnemigo;
        TextBox txtLog;
        Label lblTurno;

        public Form1()
        {
            ConfigurarVentana();
        }

        private Image CargarImagenSegura(string ruta)
        {
            try
            {
                using (var temp = Image.FromFile(ruta)) return new Bitmap(temp);
            }
            catch { return null; }
        }

        private void ConfigurarVentana()
        {
            this.Size = new Size(520, 750);
            this.Text = "Batalla POO - Paola Guadalupe";
            this.StartPosition = FormStartPosition.CenterScreen;

            cmbPersonaje = new ComboBox { Location = new Point(20, 20), Width = 150 };
            cmbPersonaje.Items.AddRange(new string[] { "Guerrero", "Mago", "Arquero" });
            cmbPersonaje.SelectedIndex = 0;

            btnCrear = new Button { Text = "Crear Personaje", Location = new Point(180, 18), Width = 120 };
            btnCrear.Click += btnCrear_Click;

            pbJugador = new PictureBox { Location = new Point(20, 60), Size = new Size(200, 200), SizeMode = PictureBoxSizeMode.StretchImage, BorderStyle = BorderStyle.FixedSingle };
            pbEnemigo = new PictureBox { Location = new Point(270, 60), Size = new Size(200, 200), SizeMode = PictureBoxSizeMode.StretchImage, BorderStyle = BorderStyle.FixedSingle };

            pbVidaJugador = new ProgressBar { Location = new Point(20, 270), Width = 200, Height = 25 };
            pbVidaEnemigo = new ProgressBar { Location = new Point(270, 270), Width = 200, Height = 25 };

            btnAtacar = new Button { Text = "ATACAR", Location = new Point(20, 310), Width = 100, Height = 45, Enabled = false };
            btnAtacar.Click += btnAtacar_Click;

            btnEspecial = new Button { Text = "ESPECIAL", Location = new Point(130, 310), Width = 100, Height = 45, Enabled = false, BackColor = Color.Orange };
            btnEspecial.Click += btnEspecial_Click;

            btnCurar = new Button { Text = "CURAR", Location = new Point(240, 310), Width = 100, Height = 45, Enabled = false, BackColor = Color.LightGreen };
            btnCurar.Click += btnCurar_Click;

            txtLog = new TextBox { Location = new Point(20, 370), Width = 460, Height = 300, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical };

            this.Controls.AddRange(new Control[] { cmbPersonaje, btnCrear, pbJugador, pbEnemigo, pbVidaJugador, pbVidaEnemigo, btnAtacar, btnEspecial, btnCurar, txtLog });
        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            string seleccion = cmbPersonaje.SelectedItem.ToString();
            if (seleccion == "Guerrero") jugador = new Guerrero("Héroe");
            else if (seleccion == "Mago") jugador = new Mago("Héroe");
            else jugador = new Arquero("Héroe");

            enemigo = new Personaje("Enemigo", 100, 12);

            string path = Application.StartupPath + "\\imagenes\\";
            pbJugador.Image = CargarImagenSegura(path + seleccion.ToLower() + ".JPG");
            pbEnemigo.Image = CargarImagenSegura(path + "guerrero.JPG");

            pbVidaJugador.Maximum = jugador.Vida;
            pbVidaJugador.Value = jugador.Vida;
            pbVidaEnemigo.Maximum = enemigo.Vida;
            pbVidaEnemigo.Value = enemigo.Vida;

            btnAtacar.Enabled = btnEspecial.Enabled = btnCurar.Enabled = true;
            txtLog.Clear();
            txtLog.AppendText($"¡Batalla iniciada como {seleccion}!\n");
        }

        private void btnAtacar_Click(object sender, EventArgs e)
        {
            int daño = jugador.Atacar();
            enemigo.Vida -= daño;
            txtLog.AppendText($"> Jugador hizo {daño} de daño\n");
            ResponderEnemigo();
        }

        private void btnEspecial_Click(object sender, EventArgs e)
        {
            int dañoEsp = jugador.Ataque * 2; // Parte 8
            enemigo.Vida -= dañoEsp;
            txtLog.AppendText($"¡ATAQUE ESPECIAL! Hiciste {dañoEsp} de daño\n");
            ResponderEnemigo();
        }

        private void btnCurar_Click(object sender, EventArgs e)
        {
            jugador.Vida = Math.Min(jugador.Vida + 20, pbVidaJugador.Maximum);
            txtLog.AppendText("+ Te curaste 20 de vida.\n");
            ResponderEnemigo();
        }

        private void ResponderEnemigo()
        {
            int contra = random.Next(5, 15); // Parte 7
            jugador.Vida -= contra;
            txtLog.AppendText($"< Enemigo hizo {contra} de daño\n");

            pbVidaJugador.Value = Math.Max(0, jugador.Vida);
            pbVidaEnemigo.Value = Math.Max(0, enemigo.Vida);

            if (enemigo.Vida <= 0) { MessageBox.Show("¡Ganaste!"); Finalizar(); }
            else if (jugador.Vida <= 0) { MessageBox.Show("Perdiste..."); Finalizar(); }
        }

        private void Finalizar()
        {
            btnAtacar.Enabled = btnEspecial.Enabled = btnCurar.Enabled = false;
        }
    }
}