using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MetadatosImagen
{
    //Formulario principal que maneja la lista de metadatos de imagenes 
    public partial class Form1 : Form
    {
        //Lista enlazada de metadatos de imagenes 
        LinkedList<ImagenMeta> lista = new LinkedList<ImagenMeta>();

        //Constructor del formulario 
        public Form1()
        {
            InitializeComponent();
        }

        //Boton insertar al inicio de la lista 
        private void btnInicio_Click(object sender, EventArgs e)
        {
            lista.AddFirst(new ImagenMeta(
                txtNombre.Text,
                txtFormato.Text,
                txtTamaño.Text));
            //Actualizar Data
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = lista.ToList();
        }
        
        //Boton insertar en medio segun posicion
        private void btnFinal_Click(object sender, EventArgs e)
        {
            lista.AddLast(new ImagenMeta(
                txtNombre.Text,
                txtFormato.Text,
                txtTamaño.Text));

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = lista.ToList();
        }

        private void btnMedio_Click(object sender, EventArgs e)
        {
            int pos = Convert.ToInt32(txtPosicion.Text);

            var nodo = lista.First;
            //Avanzar hasta la posicion indicada

            for (int i = 0; i < pos && nodo != null; i++)
            {
                nodo = nodo.Next;
            }
            //Insertar antes del nodo encontrado o al final si no existe
            if (nodo != null)
            {
                lista.AddBefore(nodo, new ImagenMeta(
                    txtNombre.Text,
                    txtFormato.Text,
                    txtTamaño.Text));
            }
            else
            {
                lista.AddLast(new ImagenMeta(
                    txtNombre.Text,
                    txtFormato.Text,
                    txtTamaño.Text));
            }

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = lista.ToList();
        }

        //Boton eliminar por nombre de la imagen 
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            foreach (var dato in lista)
            {
                if (dato.Nombre == txtBuscar.Text)
                {
                    lista.Remove(dato);
                    break;
                }
            }
            //Actualizar 
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = lista.ToList();
        }

        //Boton buscar por nombre de la imagen 
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            foreach (var dato in lista)
            {
                if (dato.Nombre == txtBuscar.Text)
                {
                    MessageBox.Show($"Imagen encontrada:\nNombre: {dato.Nombre}\nFormato: {dato.Formato}\nTamaño: {dato.Tamano}");
                    return;
                }
            }

            MessageBox.Show("Imagen no encontrada");
        }
    }
}