using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Media;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private string? contenidoTransmisiones;
        private Colaconbicola<Registro>? canal1;
        private Colaconbicola<Registro>? canal2;
        private Colaconbicola<Registro>? canal3;
        private Colaconbicola<Registro>? colaGuardado;
        private Colaconbicola<Registro>? colaEliminados;
        private Bicola<Pagina>? bicolaPaginas;
        private string audioHistoriaBase64 = string.Empty;
        private Bicola<Pagina>? bicolaActivaFase6;
        private SoundPlayer? reproductorAudio;
        private readonly List<Image> imagenesCargadas = new();
        private bool recursosCargados;

        public Form1()
        {
            InitializeComponent();
            KeyPreview = true;
            Load += Form1_Load;
            FormClosing += Form1_FormClosing;
        }

        public static string FileReader(string nombreArchivo)
        {
            string ruta = Path.Combine(AppContext.BaseDirectory, nombreArchivo);

            if (!File.Exists(ruta))
            {
                throw new FileNotFoundException("No se encontró el archivo.", ruta);
            }

            return File.ReadAllText(ruta);
        }

        public static string ConstruirVistaPrevia(string contenido, int maxPorLinea = 120)
        {
            var sb = new StringBuilder();
            using var reader = new StringReader(contenido);

            while (reader.ReadLine() is { } linea)
            {
                if (linea.Length <= maxPorLinea)
                {
                    sb.AppendLine(linea);
                }
                else
                {
                    sb.Append(linea.AsSpan(0, maxPorLinea));
                    sb.AppendLine($"... [+{linea.Length - maxPorLinea:N0} caracteres]");
                }
            }

            return sb.ToString();
        }

        private void CargarArchivoTxt()
        {
            try
            {
                string contenidoCompleto = FileReader("transmisiones.txt");
                contenidoTransmisiones = contenidoCompleto;

                if (Fase1 != null)
                {
                    Fase1.Text = ConstruirVistaPrevia(contenidoCompleto, 120);
                }
            }
            catch (FileNotFoundException ex)
            {
                MessageBox.Show(
                    $"No se encontró el archivo en:\n{ex.FileName}",
                    "Archivo no encontrado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al leer el archivo:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private Image? CargarImagenMedia(string nombreArchivo)
        {
            string ruta = Path.Combine(AppContext.BaseDirectory, "media", nombreArchivo);

            if (!File.Exists(ruta))
            {
                return null;
            }

            byte[] bytes = File.ReadAllBytes(ruta);
            var ms = new MemoryStream(bytes);
            Image img = Image.FromStream(ms);
            imagenesCargadas.Add(img);
            return img;
        }

        private void CargarRecursosMedia()
        {
            if (recursosCargados)
                return;

            recursosCargados = true;

            if (GIF != null)
            {
                GIF.Image = CargarImagenMedia("1.gif");
                GIF.SizeMode = PictureBoxSizeMode.StretchImage;
            }

            if (Menufases != null)
            {
                Menufases.BackgroundImage = CargarImagenMedia("2.jpg");
                Menufases.BackgroundImageLayout = ImageLayout.Stretch;
            }

            if (Fase1 != null)
            {
                Fase1.BackgroundImage = CargarImagenMedia("3.jpg");
                Fase1.BackgroundImageLayout = ImageLayout.Stretch;
            }

           

            if (Fase3panel != null)
            {
                Fase3panel.BackgroundImage = CargarImagenMedia("5.jpg");
                Fase3panel.BackgroundImageLayout = ImageLayout.Stretch;
            }

            if (Fase5panel != null)
            {
                Fase5panel.BackgroundImage = CargarImagenMedia("6.jpg");
                Fase5panel.BackgroundImageLayout = ImageLayout.Stretch;
            }
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            CargarRecursosMedia();
            ReproducirMusicaInicio();
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            CargarRecursosMedia();
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            DetenerAudio();
            AudioPlayer.Detener();
            LiberarImagenesCargadas();
        }

        private void LiberarImagenesCargadas()
        {
            if (imagenes != null)
            {
                imagenes.Image = null;
            }

            foreach (Image img in imagenesCargadas)
            {
                img.Dispose();
            }

            imagenesCargadas.Clear();
            recursosCargados = false;
        }

        private void DetenerAudio()
        {
            if (reproductorAudio != null)
            {
                reproductorAudio.Stop();
                reproductorAudio.Dispose();
                reproductorAudio = null;
            }
        }

        private void ReproducirAudioEnBucle(Stream audioStream)
        {
            DetenerAudio();
            AudioPlayer.Detener();
            reproductorAudio = new SoundPlayer(audioStream);
            reproductorAudio.PlayLooping();
        }

        private void ReproducirMusicaInicio()
        {
            string rutaWav = Path.Combine(AppContext.BaseDirectory, "media", "musica_inicio.wav");

            if (File.Exists(rutaWav))
            {
                ReproducirAudioEnBucle(new FileStream(rutaWav, FileMode.Open, FileAccess.Read, FileShare.Read));
            }
        }

        private void ReproducirAudioHistoriaBase64(string base64Audio)
        {
            if (string.IsNullOrWhiteSpace(base64Audio))
                return;

            try
            {
                DetenerAudio();
                AudioPlayer.ReproducirBase64(base64Audio);
            }
            catch (FormatException)
            {
                MessageBox.Show(
                    "El audio de la historia no tiene un formato Base64 válido.",
                    "Audio no válido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"No se pudo reproducir el audio de las colas:\n{ex.Message}",
                    "Error de audio",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private bool Alternarmenu(bool visible)
        {
            Control[] controlInicio = { Inicio, Title, GIF, Jefte, Menuinicio };
            Visibilidad(controlInicio, visible);
            if (visible && Menuinicio != null)
                Menuinicio.BringToFront();
            return visible;
        }

        private void Alternarmenu2(bool visible)
        {
            Control[] controlFases = { REGRESAR1, Archivosleonida, Iniciar, Menufases };
            Visibilidad(controlFases, visible);
            if (visible && Menufases != null)
                Menufases.BringToFront();
        }

        private void Alternarmenu3(bool visible)
        {
            Control[] controlFases2 = { Fase1, Fases, REGRESAR2, Fondo1, titulo2 };
            Visibilidad(controlFases2, visible);
            if (visible && Fase1 != null)
                Fase1.BringToFront();
        }

        private void Alternarmenu4(bool visible)
        {
            Control[] controlFases3 = { Fase2, REGRESAR3, Fase3, DGVfase2 };
            Visibilidad(controlFases3, visible);
            if (visible && Fase2 != null)
                Fase2.BringToFront();
        }

        private void Alternarmenu5(bool visible)
        {
            Control[] controlFases4 = { Fase3panel, REGRESAR4, Fase5, DVGeliminados, DVGguardardos, Guardados, Eliminados, Eliminareliminados };
            Visibilidad(controlFases4, visible);
            if (visible && Fase3panel != null)
                Fase3panel.BringToFront();
        }

        private void Alternarmenu6(bool visible)
        {
            Control[] controlFases5 = { Fase5panel, DESCRIPCION, imagenes, REGRESAR5, SIGUIENTE, ANTERIOR };
            Visibilidad(controlFases5, visible);
            if (visible)
            {
                if (Fase5panel != null)
                    Fase5panel.BringToFront();
                if (imagenes != null)
                    imagenes.BringToFront();
                if (DESCRIPCION != null)
                    DESCRIPCION.BringToFront();
                if (ANTERIOR != null)
                    ANTERIOR.BringToFront();
                if (SIGUIENTE != null)
                    SIGUIENTE.BringToFront();
                if (REGRESAR5 != null)
                    REGRESAR5.BringToFront();
            }
        }

        private static void Visibilidad(Control[] controles, bool visible)
        {
            foreach (Control ctrl in controles)
            {
                if (ctrl != null)
                {
                    ctrl.Visible = visible;
                }
            }
        }

        private void Inicio_Click(object sender, EventArgs e)
        {
            Alternarmenu(false);
            Alternarmenu2(true);
        }

        private void Carrusel_Click(object sender, EventArgs e)
        {
            if (Fase1 != null)
            {
                Alternarmenu2(false);
                Alternarmenu3(true);
                CargarArchivoTxt();
            }
            else
            {
                Alternarmenu2(false);
                Alternarmenu3(false);
                Alternarmenu(true);
            }
        }

        private void REGRESAR1_Click(object sender, EventArgs e)
        {
            Alternarmenu2(false);
            Alternarmenu(true);
        }

        private void REGRESAR2_Click(object sender, EventArgs e)
        {
            Alternarmenu3(false);
            Alternarmenu2(true);
        }

        private void Archivosleonida_Click(object sender, EventArgs e)
        {
        }

        private void Jefte_Click(object sender, EventArgs e)
        {
        }

        private void Menuinicio_Paint(object sender, PaintEventArgs e)
        {
        }

        private void Gif_Click(object sender, EventArgs e)
        {
        }

        private void expdeldesarrollador_Click(object sender, EventArgs e)
        {
        }

        private void Explicacionfases_Click_1(object sender, EventArgs e)
        {
        }

        private void Fases_Click(object sender, EventArgs e)
        {
            Alternarmenu3(false);
            Alternarmenu4(true);

            try
            {
                if (string.IsNullOrWhiteSpace(contenidoTransmisiones))
                {
                    contenidoTransmisiones = FileReader("transmisiones.txt");
                }

                var canales = ProcesadorDeCanales.ChannelEnqueuer(contenidoTransmisiones);
                canal1 = canales.canal1;
                canal2 = canales.canal2;
                canal3 = canales.canal3;

                MostrarCanalesEnPantalla();
            }
            catch (FileNotFoundException ex)
            {
                MessageBox.Show(
                    $"No se encontró el archivo en:\n{ex.FileName}",
                    "Archivo no encontrado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al entrar a la Fase 2:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void MostrarCanalesEnPantalla()
        {
            if (DGVfase2 == null)
                return;

            DGVfase2.Rows.Clear();
            DGVfase2.Columns.Clear();

            DGVfase2.Columns.Add("Cola", "Cola");
            DGVfase2.Columns.Add("Id", "ID");
            DGVfase2.Columns.Add("Canal", "Canal");
            DGVfase2.Columns.Add("Operacion", "Operación");
            DGVfase2.Columns.Add("Payload", "Payload");

            DGVfase2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DGVfase2.ReadOnly = true;
            DGVfase2.AllowUserToAddRows = false;

            AgregarFilasCanal("Canal 1", canal1);
            AgregarFilasCanal("Canal 2", canal2);
            AgregarFilasCanal("Canal 3", canal3);

            DGVfase2.Visible = true;
            DGVfase2.BringToFront();
        }

        private void AgregarFilasCanal(string etiquetaCola, Colaconbicola<Registro>? cola)
        {
            if (cola == null || cola.EstaVacia())
                return;

            Registro[] elementos = cola.ObtenerElementos();
            foreach (Registro r in elementos)
            {
                DGVfase2.Rows.Add(etiquetaCola, r.Id, r.Canal, r.Operacion, r.Payload);
            }
        }

        private void Fase3_Click(object sender, EventArgs e)
        {
            if (canal1 == null && canal2 == null && canal3 == null)
            {
                MessageBox.Show(
                    "Primero debes cargar los canales en la Fase 2.",
                    "Canales no disponibles",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            var resultado = ProcesadorDeCanales.RoundRobinSimulator(canal1, canal2, canal3);
            colaGuardado = resultado.colaGuardado;
            colaEliminados = resultado.colaEliminados;
            bicolaPaginas = null;
            bicolaActivaFase6 = null;

            Alternarmenu4(false);
            Alternarmenu5(true);
            MostrarResultadosFase3();
        }

        private void MostrarResultadosFase3()
        {
            LlenarGridFase3(DVGguardardos, colaGuardado);
            LlenarGridFase3(DVGeliminados, colaEliminados);

            if (DVGguardardos != null)
            {
                DVGguardardos.Visible = true;
                DVGguardardos.BringToFront();
            }

            if (DVGeliminados != null)
            {
                DVGeliminados.Visible = true;
                DVGeliminados.BringToFront();
            }
        }

        private static void LlenarGridFase3(DataGridView? grid, Colaconbicola<Registro>? cola)
        {
            if (grid == null)
                return;

            grid.Rows.Clear();
            grid.Columns.Clear();

            grid.Columns.Add("Id", "ID");
            grid.Columns.Add("Canal", "Canal");
            grid.Columns.Add("Operacion", "Operación");
            grid.Columns.Add("Payload", "Payload");

            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;

            if (cola == null || cola.EstaVacia())
                return;

            Registro[] elementos = cola.ObtenerElementos();
            foreach (Registro r in elementos)
            {
                grid.Rows.Add(r.Id, r.Canal, r.Operacion, r.Payload);
            }
        }

        private void REGRESAR3_Click(object sender, EventArgs e)
        {
            Alternarmenu4(false);
            Alternarmenu(true);
        }

        private void Fase5_Click(object sender, EventArgs e)
        {
            if (colaGuardado == null)
            {
                MessageBox.Show(
                    "Primero debes ejecutar la Fase 3 para generar colaGuardado.",
                    "Sin datos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            Alternarmenu5(false);
            Alternarmenu6(true);
            EjecutarFase5();
        }

        private void REGRESAR4_Click(object sender, EventArgs e)
        {
            Alternarmenu5(false);
            Alternarmenu(true);
        }

        private void Eliminareliminados_Click(object sender, EventArgs e)
        {
            if (colaEliminados == null || colaEliminados.EstaVacia())
            {
                MessageBox.Show(
                    "No hay registros en colaEliminados para destruir.",
                    "Cola vacía",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            LlenarGridFase3(DVGeliminados, colaEliminados);
            if (DVGeliminados != null)
            {
                DVGeliminados.Visible = true;
                DVGeliminados.BringToFront();
            }

            Registro[] registrosDescartados = colaEliminados.ObtenerElementos();

            DialogResult respuesta = MessageBox.Show(
                "¿Confirmas la destrucción y el vaciado de la cola para generar el reporte?",
                "Confirmar destrucción",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (respuesta != DialogResult.Yes)
            {
                MessageBox.Show(
                    "Eliminación cancelada. La cola conserva sus registros.",
                    "Cancelado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            while (!colaEliminados.EstaVacia())
            {
                colaEliminados.Desencolar();
            }

            if (DVGeliminados != null)
            {
                DVGeliminados.Rows.Clear();
            }

            string carpetaReportes = Path.Combine(AppContext.BaseDirectory, "reportes");
            Directory.CreateDirectory(carpetaReportes);
            string rutaReporte = Path.Combine(carpetaReportes, $"reporte_eliminados_{DateTime.Now:yyyyMMdd_HHmmss}.txt");

            var sb = new StringBuilder();
            sb.AppendLine("=== REPORTE DE REGISTROS DESCARTADOS ===");
            sb.AppendLine($"Fecha: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"Total descartados: {registrosDescartados.Length}");
            sb.AppendLine();

            for (int i = 0; i < registrosDescartados.Length; i++)
            {
                Registro r = registrosDescartados[i];
                sb.AppendLine($"{i + 1}. ID: {r.Id} | Canal: {r.Canal} | Operación: {r.Operacion} | Payload: {r.Payload}");
            }

            File.WriteAllText(rutaReporte, sb.ToString(), Encoding.UTF8);

            MessageBox.Show(
                $"Cola de eliminados vaciada y reporte generado en:\n{rutaReporte}",
                "Proceso completado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void REGRESAR5_Click(object sender, EventArgs e)
        {
            Alternarmenu6(false);
            Alternarmenu(true);
            ReproducirMusicaInicio();
        }

        private void EjecutarFase5()
        {
            if (colaGuardado == null)
            {
                MessageBox.Show(
                    "Primero debes ejecutar la Fase 3 para generar colaGuardado.",
                    "Sin datos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            try
            {
                if (bicolaPaginas == null || bicolaPaginas.contador == 0)
                {
                    var resultado = ProcesadorDeCanales.StoryBuilder(colaGuardado, imagenesCargadas);
                    bicolaPaginas = resultado.paginas;
                    audioHistoriaBase64 = resultado.audioBase64;
                }

                IniciarVisorFase6();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al construir la historia:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void IniciarVisorFase6()
        {
            bicolaActivaFase6 = bicolaPaginas;

            if (!string.IsNullOrWhiteSpace(audioHistoriaBase64))
            {
                ReproducirAudioHistoriaBase64(audioHistoriaBase64);
            }

            MostrarFrenteActual();
        }

        private void MostrarFrenteActual()
        {
            if (bicolaActivaFase6 == null || bicolaActivaFase6.contador == 0)
            {
                if (imagenes != null)
                {
                    imagenes.Visible = true;
                    imagenes.Image = null;
                    imagenes.BringToFront();
                }

                if (DESCRIPCION != null)
                {
                    DESCRIPCION.Visible = true;
                    DESCRIPCION.Text = string.Empty;
                    DESCRIPCION.BringToFront();
                }

                return;
            }

            Pagina actual = bicolaActivaFase6.Frente();

            if (imagenes != null)
            {
                imagenes.Visible = true;
                imagenes.Image = actual.Imagen;
                imagenes.SizeMode = PictureBoxSizeMode.Zoom;
                imagenes.BringToFront();
            }

            if (DESCRIPCION != null)
            {
                DESCRIPCION.Visible = true;
                DESCRIPCION.Text = actual.Descripcion;
                DESCRIPCION.BringToFront();
            }
        }

        private void SiguientePaginaCircular()
        {
            if (bicolaActivaFase6 == null || bicolaActivaFase6.contador == 0)
                return;

            if (bicolaActivaFase6.contador > 1)
            {
                Pagina frente = bicolaActivaFase6.desencolarFrente();
                bicolaActivaFase6.encolarFinal(frente);
            }

            MostrarFrenteActual();
        }

        private void AnteriorPaginaCircular()
        {
            if (bicolaActivaFase6 == null || bicolaActivaFase6.contador == 0)
                return;

            if (bicolaActivaFase6.contador > 1)
            {
                Pagina ultimo = bicolaActivaFase6.desencolarFinal();
                bicolaActivaFase6.encolarFrente(ultimo);
            }

            MostrarFrenteActual();
        }

        private void SIGUIENTE_Click(object sender, EventArgs e)
        {
            SiguientePaginaCircular();
        }

        private void ANTERIOR_Click(object sender, EventArgs e)
        {
            AnteriorPaginaCircular();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Right)
            {
                SiguientePaginaCircular();
                return true;
            }

            if (keyData == Keys.Left)
            {
                AnteriorPaginaCircular();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private static bool EsApertura(char c)
        {
            return c is '(' or '[' or '<' or '{';
        }

        private static bool EsCierreCorrespondiente(char apertura, char cierre)
        {
            return (apertura == '(' && cierre == ')') ||
                   (apertura == '[' && cierre == ']') ||
                   (apertura == '<' && cierre == '>') ||
                   (apertura == '{' && cierre == '}');
        }

        public static class ProcesadorDeCanales
        {
            public static (Colaconbicola<Registro> canal1, Colaconbicola<Registro> canal2, Colaconbicola<Registro> canal3)
                ChannelEnqueuer(string contenido)
            {
                var canal1 = new Colaconbicola<Registro>();
                var canal2 = new Colaconbicola<Registro>();
                var canal3 = new Colaconbicola<Registro>();

                if (string.IsNullOrWhiteSpace(contenido))
                {
                    return (canal1, canal2, canal3);
                }

                using var reader = new StringReader(contenido);
                string? linea;

                while ((linea = reader.ReadLine()) is not null)
                {
                    if (string.IsNullOrWhiteSpace(linea))
                        continue;

                    Registro registro = ExtraerRegistro(linea);

                    switch (registro.Canal)
                    {
                        case 1:
                            canal1.Encolar(registro);
                            break;
                        case 2:
                            canal2.Encolar(registro);
                            break;
                        case 3:
                            canal3.Encolar(registro);
                            break;
                    }
                }

                return (canal1, canal2, canal3);
            }

            public static (Colaconbicola<Registro> colaGuardado, Colaconbicola<Registro> colaEliminados)
                RoundRobinSimulator(
                    Colaconbicola<Registro>? canal1,
                    Colaconbicola<Registro>? canal2,
                    Colaconbicola<Registro>? canal3)
            {
                var colaGuardado = new Colaconbicola<Registro>();
                var colaEliminados = new Colaconbicola<Registro>();

                while (!CanalVacio(canal1) || !CanalVacio(canal2) || !CanalVacio(canal3))
                {
                    if (!CanalVacio(canal1))
                    {
                        ProcesarRegistro(canal1!.Desencolar(), colaGuardado, colaEliminados);
                    }

                    if (!CanalVacio(canal2))
                    {
                        ProcesarRegistro(canal2!.Desencolar(), colaGuardado, colaEliminados);
                    }

                    if (!CanalVacio(canal3))
                    {
                        ProcesarRegistro(canal3!.Desencolar(), colaGuardado, colaEliminados);
                    }
                }

                return (colaGuardado, colaEliminados);
            }

            private static bool CanalVacio(Colaconbicola<Registro>? canal)
            {
                return canal == null || canal.EstaVacia();
            }

            private static void ProcesarRegistro(
                Registro registro,
                Colaconbicola<Registro> colaGuardado,
                Colaconbicola<Registro> colaEliminados)
            {
                string op = registro.Operacion.Trim();

                if (op.Equals("AUDIO", StringComparison.OrdinalIgnoreCase) ||
                    op.Equals("IMAGEN", StringComparison.OrdinalIgnoreCase) ||
                    op.Equals("TEXTO", StringComparison.OrdinalIgnoreCase))
                {
                    colaGuardado.Encolar(registro);
                }
                else if (op.Equals("DESTRUIR", StringComparison.OrdinalIgnoreCase))
                {
                    colaEliminados.Encolar(registro);
                }
                else if (op.Equals("INVERTIR", StringComparison.OrdinalIgnoreCase))
                {
                    var pilaTemporal = new pilaconbicola<Registro>();

                    while (!colaGuardado.EstaVacia())
                    {
                        pilaTemporal.Apilar(colaGuardado.Desencolar());
                    }

                    while (!pilaTemporal.EstaVacia())
                    {
                        colaGuardado.Encolar(pilaTemporal.Desapilar());
                    }
                }
            }

            private static Registro ExtraerRegistro(string linea)
            {
                int id = 0;
                int canal = 0;
                string operacion = string.Empty;
                string payload = string.Empty;

                var pila = new pilaconbicola<char>();
                var buffer = new StringBuilder();

                foreach (char c in linea)
                {
                    if (pila.EstaVacia() && EsApertura(c))
                    {
                        pila.Apilar(c);
                        buffer.Clear();
                    }
                    else if (!pila.EstaVacia())
                    {
                        char aperturaActual = pila.Tope();

                        if (EsCierreCorrespondiente(aperturaActual, c))
                        {
                            pila.Desapilar();
                            string valorCampo = buffer.ToString();
                            buffer.Clear();

                            switch (aperturaActual)
                            {
                                case '(':
                                    int.TryParse(valorCampo.Trim(), out id);
                                    break;
                                case '[':
                                    int.TryParse(valorCampo.Trim(), out canal);
                                    break;
                                case '<':
                                    operacion = valorCampo.Trim();
                                    break;
                                case '{':
                                    payload = valorCampo;
                                    break;
                            }
                        }
                        else
                        {
                            buffer.Append(c);
                        }
                    }
                }

                return new Registro(id, canal, operacion, payload);
            }

            public static (Bicola<Pagina> paginas, string audioBase64) StoryBuilder(
                Colaconbicola<Registro>? colaGuardado,
                List<Image>? imagenesRegistradas = null)
            {
                var bicolaPaginas = new Bicola<Pagina>();
                string audioBase64 = string.Empty;
                Image? imagenActual = null;
                int numeroPagina = 1;

                if (colaGuardado == null)
                {
                    return (bicolaPaginas, audioBase64);
                }

                while (!colaGuardado.EstaVacia())
                {
                    Registro reg = colaGuardado.Desencolar();
                    string op = reg.Operacion.Trim();

                    if (op.Equals("AUDIO", StringComparison.OrdinalIgnoreCase))
                    {
                        audioBase64 = LimpiarBase64(reg.Payload);
                    }
                    else if (op.Equals("IMAGEN", StringComparison.OrdinalIgnoreCase))
                    {
                        Image? nuevaImagen = DecodificarImagenBase64(reg.Payload);
                        if (nuevaImagen != null)
                        {
                            imagenActual = nuevaImagen;
                            imagenesRegistradas?.Add(nuevaImagen);
                        }
                    }
                    else if (op.Equals("TEXTO", StringComparison.OrdinalIgnoreCase))
                    {
                        string textoDesencriptado = DesencriptarTextoConPila(reg.Payload);
                        var pagina = new Pagina(numeroPagina++, imagenActual, textoDesencriptado);
                        bicolaPaginas.encolarFinal(pagina);
                    }
                }

                return (bicolaPaginas, audioBase64);
            }

            private static string LimpiarBase64(string raw)
            {
                string limpio = raw.Trim();
                int idxComa = limpio.IndexOf(',');
                if (idxComa >= 0)
                {
                    limpio = limpio[(idxComa + 1)..];
                }
                return limpio.Trim();
            }

            private static Image? DecodificarImagenBase64(string payloadBase64)
            {
                if (string.IsNullOrWhiteSpace(payloadBase64))
                    return null;

                string limpio = LimpiarBase64(payloadBase64);
                byte[] bytes = Convert.FromBase64String(limpio);

                using var ms = new MemoryStream(bytes);
                using var imagenTemporal = Image.FromStream(ms);
                return new Bitmap(imagenTemporal);
            }

            private static string DesencriptarTextoConPila(string payloadEncriptado)
            {
                if (string.IsNullOrEmpty(payloadEncriptado))
                    return string.Empty;

                var pilaChars = new pilaconbicola<char>();
                foreach (char c in payloadEncriptado)
                {
                    pilaChars.Apilar(c);
                }

                var sb = new StringBuilder();
                while (!pilaChars.EstaVacia())
                {
                    sb.Append(pilaChars.Desapilar());
                }

                return sb.ToString();
            }
        }
    }
}
public class Nodo<T>
{
    public T Dato { get; set; }
    public Nodo<T>? Siguiente { get; set; }
    public Nodo<T>? Anterior { get; set; }

    public Nodo(T dato)
    {
        Dato = dato;
        Siguiente = null;
        Anterior = null;
    }
}

public class Bicola<T>
{
    private Nodo<T>? frente;
    private Nodo<T>? final;

    public int contador { get; private set; }

    public Bicola()
    {
        frente = null;
        final = null;
        contador = 0;
    }

    public bool EstaVacia()
    {
        return contador == 0;
    }

    public void encolarFrente(T dato)
    {
        Nodo<T> nuevo = new Nodo<T>(dato);
        if (EstaVacia())
        {
            frente = nuevo;
            final = nuevo;
        }
        else
        {
            nuevo.Siguiente = frente;
            frente!.Anterior = nuevo;
            frente = nuevo;
        }
        contador++;
    }

    public void encolarFinal(T dato)
    {
        Nodo<T> nuevo = new Nodo<T>(dato);
        if (EstaVacia())
        {
            frente = nuevo;
            final = nuevo;
        }
        else
        {
            nuevo.Anterior = final;
            final!.Siguiente = nuevo;
            final = nuevo;
        }
        contador++;
    }

    public T desencolarFrente()
    {
        if (EstaVacia())
        {
            throw new InvalidOperationException("La bicola está vacía.");
        }

        T valor = frente!.Dato;
        if (contador == 1)
        {
            frente = null;
            final = null;
        }
        else
        {
            frente = frente.Siguiente;
            frente!.Anterior = null;
        }
        contador--;
        return valor;
    }

    public T desencolarFinal()
    {
        if (EstaVacia())
        {
            throw new InvalidOperationException("La bicola está vacía.");
        }

        T valor = final!.Dato;
        if (contador == 1)
        {
            frente = null;
            final = null;
        }
        else
        {
            final = final.Anterior;
            final!.Siguiente = null;
        }
        contador--;
        return valor;
    }

    public T Frente()
    {
        if (EstaVacia())
        {
            throw new InvalidOperationException("La bicola está vacía.");
        }
        return frente!.Dato;
    }

    public T[] ObtenerElementos()
    {
        T[] elementos = new T[contador];
        Nodo<T>? actual = frente;
        int i = 0;
        while (actual != null)
        {
            elementos[i] = actual.Dato;
            actual = actual.Siguiente;
            i++;
        }
        return elementos;
    }
}

public class Colaconbicola<T>
{
    private readonly Bicola<T> bicola;

    public int contador => bicola.contador;

    public Colaconbicola()
    {
        bicola = new Bicola<T>();
    }

    public void Encolar(T dato)
    {
        bicola.encolarFinal(dato);
    }

    public T Desencolar()
    {
        return bicola.desencolarFrente();
    }

    public T Frente()
    {
        return bicola.Frente();
    }

    public bool EstaVacia()
    {
        return bicola.EstaVacia();
    }

    public T[] ObtenerElementos()
    {
        return bicola.ObtenerElementos();
    }
}

public class pilaconbicola<T>
{
    private readonly Bicola<T> bicola;

    public int contador => bicola.contador;

    public pilaconbicola()
    {
        bicola = new Bicola<T>();
    }

    public void Apilar(T dato)
    {
        bicola.encolarFrente(dato);
    }

    public T Desapilar()
    {
        return bicola.desencolarFrente();
    }

    public T Tope()
    {
        return bicola.Frente();
    }

    public bool EstaVacia()
    {
        return bicola.EstaVacia();
    }

    public T[] ObtenerElementos()
    {
        return bicola.ObtenerElementos();
    }
}

public struct Registro
{
    public int Id { get; set; }
    public int Canal { get; set; }
    public string Operacion { get; set; } = string.Empty;
    public string Payload { get; set; } = string.Empty;

    public Registro(int id, int canal, string operacion, string payload)
    {
        Id = id;
        Canal = canal;
        Operacion = operacion;
        Payload = payload;
    }
}

public class Pagina
{
        public int Numero { get; set; }
        public Image? Imagen { get; set; }
        public string Descripcion { get; set; }

        public Pagina()
        {
            Descripcion = string.Empty;
        }

        public Pagina(int numero, Image? imagen, string descripcion)
        {
            Numero = numero;
            Imagen = imagen;
            Descripcion = descripcion;
        }
}
    

