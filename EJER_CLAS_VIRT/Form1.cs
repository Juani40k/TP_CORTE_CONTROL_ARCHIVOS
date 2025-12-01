using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;


namespace EJER_CLAS_VIRT
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {

            leoAlumnos();
            MessageBox.Show("Archivos generados correctamente en la carpeta Debug!! :D");

        }

        private void leoAlumnos()
        {

            //leo nombre, apellido e ID de alumno.
            FileStream FS = new FileStream("alumnos.txt", FileMode.Open, FileAccess.Read);
            StreamReader SR = new StreamReader(FS);

            string linea = "";
            string[] VC; //VECTOR VACIO

            linea = SR.ReadLine(); //lee cabeceras
            linea = SR.ReadLine(); // 1er linea util

            while (linea != null)
            {

                VC = linea.Split(',');

                string AuxIDAlumno = VC[0];
                string AuxNombreCompleto = VC[1] + " " + VC[2];
                

                leoIdMateria(AuxIDAlumno, AuxNombreCompleto);

                linea = SR.ReadLine();
            }

            SR.Close();
            FS.Close();
        }

        private void leoIdMateria(string AuxIDAlumno, string AuxNombreCompleto)
        {

            FileStream FS = new FileStream("alumnos-materia.txt", FileMode.Open, FileAccess.Read);
            StreamReader SR = new StreamReader (FS);

            string linea = ""; //valor vacio
            string[] VC;
            
            linea = SR.ReadLine(); // lee cabecera
            linea = SR.ReadLine(); // 1er linea util

            while (linea != null) 
            {
                VC = linea.Split(',');
                string AuxIDMateria = VC[1]; 

                if (AuxIDAlumno == VC[0])
                {
                    FileStream FS2 = new FileStream($"{AuxIDAlumno}_{AuxNombreCompleto}.txt", FileMode.OpenOrCreate, FileAccess.Write);
                    StreamWriter SW = new StreamWriter(FS2);

                    SW.WriteLine("Nombre: " + AuxNombreCompleto + Environment.NewLine);
                    
                    leoNombreMateria(AuxIDMateria, SW, AuxIDAlumno);

                    SW.Close();
                    FS2.Close();
                }
                linea = SR.ReadLine();
            }
        }

        private void leoNombreMateria(string IDMateria, StreamWriter SW, string AuxIDAlumno)
        {
            FileStream FS = new FileStream("materias.txt", FileMode.Open, FileAccess.Read);
            StreamReader SR = new StreamReader(FS);
            
            string linea = ""; //valor vacio
            linea = SR.ReadLine(); //lee cabecera
            string[] VC = new string[0];

            while (linea != null) 
            {
            
                VC = linea.Split(',');

                string auxCredito = VC[2];
                string auxProf = VC[3];

                if (IDMateria == VC[0])
                {
                    SW.WriteLine("Materia Cursando: " + VC[1] + Environment.NewLine);
                    SW.WriteLine("Puntaje: " + VC[2] + Environment.NewLine);
                    SW.WriteLine("Profesor: " + VC[3] + Environment.NewLine);
                }

                linea = SR.ReadLine();

            }

            SR.Close();
            FS.Close();


        }

    }
}
