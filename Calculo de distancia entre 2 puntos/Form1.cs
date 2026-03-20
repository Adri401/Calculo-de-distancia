using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculo_de_distancia_entre_2_puntos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

        //Variables principales
        System.Data.OleDb.OleDbConnection conBD = new
            System.Data.OleDb.OleDbConnection();
        String sAccion = "";

        public void abrirConexion()
        {

            //Se crea el string de conexión a la base de datos
            conBD.ConnectionString = @"Provider=Microsoft.ACE.OLEDB.12.0; Data Source=C:\Users\Adriana\Desktop\PRACTICA 3\distancia entre puntos.accdb; Persist Security Info=False";
            try
            {
                //Se abre la base de datos
                conBD.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión " + ex);
            }
        }

        public void cerrarConexion()
        {
            //Se chequea si está la conexión abierta.
            if (conBD.State == ConnectionState.Open)
            {
                //Se cierra la conexión
                conBD.Close();
            }

        }

        private void desactivarAcciones()
        {
            butConsulta.Enabled = false;
            butAlta.Enabled = false;
            butBaja.Enabled = false;
            butModificacion.Enabled = false;
            butAceptar.Enabled = true;
            butCancelar.Enabled = true;
        }

        private void activarAcciones()
        {
            butConsulta.Enabled = true;
            butAlta.Enabled = true;
            butBaja.Enabled = true;
            butModificacion.Enabled = true;
            butAceptar.Enabled = false;
            butCancelar.Enabled = false;
            //Se cancela la acción a realizar
            sAccion = "";
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            //Se abre la conexión a la base de datos
            abrirConexion();
        }

        double D, x1, x2, y1, y2;

        private void butBaja_Click(object sender, EventArgs e)
        {
            //Se indica la acción que hay que realizar
            sAccion = "Baja";
            //Se activan y desactivan los botones correspondientes.
            desactivarAcciones();
        }

        private void butModificacion_Click(object sender, EventArgs e)
        {
            //Se indica la acción que hay que realizar
            sAccion = "Modificacion";
            //Se activan y desactivan los botones correspondientes.
            desactivarAcciones();
        }

        private void butCancelar_Click(object sender, EventArgs e)
        {
            //Se activan y desactivan los botones correspondientes.
            activarAcciones();
        }

        private void butAceptar_Click(object sender, EventArgs e)
        {
            //Se chequea la acción que hay que ejecutar
            if (sAccion == "Consulta")
            {
                //Se chequea si hay algún código metido
                try
                {
                    if (Convert.ToInt32(txtCodigo.Text) > 0)
                    {
                        //Se realiza la consulta
                        string sConsulta = "SELECT * FROM PUNTOS WHERE tb_codigo = " + txtCodigo.Text;

                        //Se ejecuta el comando y se lee el resultado para ver si hay alguno
                        using (OleDbCommand oleComando = new OleDbCommand(sConsulta, conBD))
                        using (OleDbDataReader oleReader = oleComando.ExecuteReader())
                        {
                            if (oleReader.Read())
                            {
                                //Se modifican las cajas de texto con los datos del registro leido
                                x_1.Text = Convert.ToString(oleReader["x1"]);
                                y_1.Text = Convert.ToString(oleReader["y1"]);
                                x_2.Text = Convert.ToString(oleReader["x2"]);
                               y_2.Text = Convert.ToString(oleReader["y2"]);
                                resultado.Text = Convert.ToString(oleReader["D"]);
                            }
                            else
                            {
                                //Si no hay ningún registro, se indica con un mensaje
                                MessageBox.Show("El código introducido no existe");
                            }
                        }
                    }
                    else
                    {
                        //Si se ha metido un código negativo, se solicita otro.
                        MessageBox.Show("Introducir un código válido antes de consultar");
                    }
                }
                catch (Exception ex)
                { //Si se ha introducido un código no numérico, se solicita otro.
                    MessageBox.Show("Introducir un código antes de consultar");
                }
            }
            else
            {
                if (sAccion == "Alta")
                {

                    //Se realiza la inserción 
                    String sConsulta = "INSERT INTO PUNTOS (x1, y1, x2, y2, D) VALUES ('" + x_1.Text + "', '" + y_1.Text + "', '"+ x_2.Text+ "', '"+y_2.Text+ "', '"+resultado.Text+"')";
                    OleDbCommand oleComando = new OleDbCommand();
                    oleComando.CommandType = CommandType.Text;
                    oleComando.CommandText = sConsulta;
                    oleComando.Connection = conBD;

                    //Se ejecuta el comando de inserción
                    oleComando.ExecuteNonQuery();

                    //Se borran las cajas de texto
                    txtCodigo.Text = "";
                    x_1.Text = "";
                    y_1.Text = "";
                    x_2.Text = "";
                    y_2.Text = "";
                    resultado.Text = "";

                }
                else
                {
                    if (sAccion == "Baja")
                    {
                        try
                        {
                            //Se realiza la eliminación
                            String sConsulta = "DELETE FROM PUNTOS WHERE tb_codigo=" + txtCodigo.Text;
                            OleDbCommand oleComando = new OleDbCommand();
                            oleComando.CommandType = CommandType.Text;
                            oleComando.CommandText = sConsulta;
                            oleComando.Connection = conBD;
                            //Se ejecuta el comando de eliminación
                            oleComando.ExecuteNonQuery();
                            //Se borran las cajas de texto
                            txtCodigo.Text = "";
                            x_1.Text = "";
                            y_1.Text = "";
                            x_2.Text = "";
                            y_2.Text = "";
                            resultado.Text = "";

                        }
                        catch (Exception ex)
                        {
                            //Si se ha producido un error, se muestra un mensaje.
                            MessageBox.Show("Error en el borrado");
                        }
                    }
                    else
                    {
                       /* try
                        {*/
                            //Se realiza la modificación
                            String sConsulta = "UPDATE PUNTOS SET x1='" + x_1.Text + "', y1='" + y_1.Text + "', x2='" + x_2.Text + "', y2='" + y_2.Text + "', D='" + resultado.Text + "' WHERE tb_codigo=" + txtCodigo.Text;
                            OleDbCommand oleComando = new OleDbCommand();
                            oleComando.CommandType = CommandType.Text;
                            oleComando.CommandText = sConsulta;
                            oleComando.Connection = conBD;
                            //Se ejecuta el comando de modificación

                            oleComando.ExecuteNonQuery();
                            //Se borran las cajas de texto
                            txtCodigo.Text = "";
                            x_1.Text = "";
                            y_1.Text = "";
                            x_2.Text = "";
                            y_2.Text = "";
                            resultado.Text = "";
                        /*}
                        catch (Exception ex)
                        {
                            //Si se ha producido un error, se muestra un mensaje.
                            MessageBox.Show("Error al modificar");
                        }*/
                    }
                }
                //Se termina la acción realizada
                sAccion = "";
                //Se activan y desactivan los botones correspondientes.
                activarAcciones();
            }
        }

        private void butAlta_Click(object sender, EventArgs e)
        {
            //Se indica la acción que hay que realizar
            sAccion = "Alta";
            //Se activan y desactivan los botones correspondientes.
            desactivarAcciones();
        }

        private void butConsulta_Click(object sender, EventArgs e)
        {

            //Se indica la acción que hay que realizar
            sAccion = "Consulta";
            //Se activan y desactivan los botones correspondientes.
            desactivarAcciones();
        }

        private void butSalir_Click(object sender, EventArgs e)
        {
            //Se cierra la conexión antes de terminar
            cerrarConexion();
            //Se finaliza el programa
            this.Close();
        }

        private void calcular_Click(object sender, EventArgs e)
        {
            try
            {
                x1 = Convert.ToDouble(x_1.Text);
            y1 = Convert.ToDouble(y_1.Text);
            x2 = Convert.ToDouble(x_2.Text);
            y2 = Convert.ToDouble(y_2.Text);
            D = Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));
            resultado.Text =D.ToString("0.00");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Introducir un número válido ");
            }
        }

      
            
        
    }
}

