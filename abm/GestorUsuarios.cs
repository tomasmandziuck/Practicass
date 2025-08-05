using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace abm
{
    public class GestorUsuarios
    {
        string archivo = "lista.txt";

        public void alta(Usuario usuario) 
        {
            FileStream fs = new FileStream(archivo, FileMode.Append,FileAccess.Write);

            using (StreamWriter writer = new StreamWriter(fs)) 
            {
                writer.WriteLine(usuario.GenerarRegistro());
            }
            fs.Close();
        }

        public List<Usuario> listar()
        {
            List <Usuario> usuariosList = new List <Usuario>();

            FileStream fs = new FileStream(archivo, FileMode.OpenOrCreate, FileAccess.Read);

            using (StreamReader reader = new StreamReader(fs))
            {
                string linea = reader.ReadLine();
                while (linea != null)
                {
                    Console.WriteLine(linea);
                    Usuario nuevoUsuario = new Usuario(linea);
                    usuariosList.Add(nuevoUsuario);
                    linea = reader.ReadLine();
                }
                
            }
            fs.Close ();
            return usuariosList;
        }

        public void baja(Usuario usuarioBaja)
        {
            string output = string.Empty;

            FileStream fs = new FileStream(archivo, FileMode.OpenOrCreate, FileAccess.Read);

            using (StreamReader reader = new StreamReader(fs))
            {
                string linea = reader.ReadLine();

                while (linea != null)
                {
                 
                    Usuario nuevoUsuario = new Usuario(linea);
                    if (nuevoUsuario.DNI != usuarioBaja.DNI)
                    {
                        output += linea + Environment.NewLine;
                    }
                    
                    
                    linea = reader.ReadLine();
                }

            }
            fs.Close();

            fs = new FileStream(archivo, FileMode.Truncate, FileAccess.Write);

            using (StreamWriter writer = new StreamWriter(fs))
            {
                writer.Write(output);
            }
            fs.Close();
        }


        public void modificar(Usuario usuarioMod)
        {
            string output = string.Empty;

            FileStream fs = new FileStream(archivo, FileMode.OpenOrCreate, FileAccess.Read);

            using (StreamReader reader = new StreamReader(fs))
            {
                string linea = reader.ReadLine();

                while (linea != null)
                {

                    Usuario nuevoUsuario = new Usuario(linea);
                    if (nuevoUsuario.DNI != usuarioMod.DNI)
                    {
                        output += linea + Environment.NewLine;
                    }
                    if (nuevoUsuario.DNI == usuarioMod.DNI)
                    {
                        output += usuarioMod.GenerarRegistro() + Environment.NewLine;
                    }


                    linea = reader.ReadLine();
                }

            }
            fs.Close();

            fs = new FileStream(archivo, FileMode.Truncate, FileAccess.Write);

            using (StreamWriter writer = new StreamWriter(fs))
            {
                writer.Write(output);
            }
            fs.Close();
        }

        public bool validarDatos(string dni, string nombre, string apellido, string categoria, string deuda, DateTime fechaNacimiento, string metodo) 
        {
            if (dni.Length != 5)
            {
                MessageBox.Show("Mal dni");
                return false;
            }
            else 
            {
                foreach (char d in dni.Substring(0,2))
                {
                    if (!char.IsLetter(d)) 
                    {
                        MessageBox.Show("Mal letra dni");
                        return false;
                    }
                }
                foreach (char d in dni.Substring(2, 3))
                {
                    if (!char.IsDigit(d))
                    {
                        MessageBox.Show("Mal digito dni");
                        return false;
                    }
                }
            }
            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(apellido) || string.IsNullOrEmpty(categoria) || string.IsNullOrEmpty(deuda)) 
            {
                MessageBox.Show("campos vacios");
                return false;
            }

            if (fechaNacimiento.Year > DateTime.Today.Year) 
            {
                MessageBox.Show("mal año");
                return false ;   
            }

            if (metodo == "A" && duplicados(dni) == true )
            {
                MessageBox.Show("ya existe");
                return false;
            }

            return true;
        }

        public bool duplicados(string dniCheck) 
        {
            bool existe = false;

            FileStream fs = new FileStream(archivo, FileMode.OpenOrCreate, FileAccess.Read);

            using (StreamReader reader = new StreamReader(fs))
            {
                string linea = reader.ReadLine();

                while (linea != null)
                {

                    Usuario nuevoUsuario = new Usuario(linea);
                    if (nuevoUsuario.DNI == dniCheck)
                    {
                        existe = true;
                    }


                    linea = reader.ReadLine();
                }

            }
            fs.Close();


            return existe;
        }

        public void ordenar(string param)
        {
            List<Usuario> ListaUsuarios = new List<Usuario>();
            List<Usuario> ListaOdenadaUsuarios = new List<Usuario>();

            FileStream fs = new FileStream(archivo, FileMode.OpenOrCreate, FileAccess.Read);

            using (StreamReader reader = new StreamReader(fs))
            {
                string linea = reader.ReadLine();

                while (linea != null)
                {
                    Usuario usuario = new Usuario(linea);
                    ListaUsuarios.Add(usuario);
                    linea = reader.ReadLine();
                }

            }
            fs.Close();

            if (param == "a")
            {
                ListaOdenadaUsuarios = ListaUsuarios.OrderBy(a => a.DNI).ToList();
            }
            else 
            {
                ListaOdenadaUsuarios = ListaUsuarios.OrderBy(a => a.Categoria).ToList();
            }

            fs = new FileStream(archivo, FileMode.Truncate, FileAccess.Write);

            using (StreamWriter writer = new StreamWriter(fs))
            {
                foreach (var item in ListaOdenadaUsuarios) 
                {
                    writer.WriteLine($"{item.DNI},{item.Nombre},{item.Apellido},{item.Categoria},{item.Deuda},{item.FechaNacimiento}");
                }
            }
            fs.Close();
        }

        public List<Usuario> corteControl()
        {
            List<Usuario> ListaUsuarios = new List<Usuario>();

            FileStream fs = new FileStream(archivo, FileMode.OpenOrCreate, FileAccess.Read);
            bool esprimer = true;
            string auxcategoria = "";
            Int32 totalGral = 0;
            Int32 totalDeuda = 0;

            using (StreamReader reader = new StreamReader(fs))
            {
                Usuario subtotales;
                string linea = reader.ReadLine();

                while (linea != null)
                {
                    string[] registro = linea.Split(',');
                    if (esprimer)
                    {
                        auxcategoria = registro[3];
                        totalDeuda += Convert.ToInt32(registro[4]);
                        esprimer = false;
                    }
                    else 
                    {
                        if (auxcategoria == registro[3])
                        {
                            totalDeuda += Convert.ToInt32(registro[4]);
                        }
                        else 
                        {
                            subtotales = new Usuario($" , , ,Subototal:, ,{totalDeuda} ");
                            ListaUsuarios.Add(subtotales);
                            auxcategoria = registro[3];
                            totalGral += totalDeuda;
                            totalDeuda = Convert.ToInt32(registro[4]);
                        }
                    }
                    Usuario usuario = new Usuario(linea);
                    ListaUsuarios.Add(usuario);
                    linea = reader.ReadLine();
                }
                subtotales = new Usuario($" , , ,Subototal:, ,{totalDeuda} ");
                ListaUsuarios.Add(subtotales);
                totalGral += totalDeuda;
                Usuario totalfinal = new Usuario($" , , ,Total:, ,{totalGral} ");
                ListaUsuarios.Add(totalfinal);

            }
            fs.Close();

            return ListaUsuarios;
        }
    }
}
