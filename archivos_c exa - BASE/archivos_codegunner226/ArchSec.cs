using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace archivos_codegunner226
{
    class ArchSec
    {
        private string NArch;
        private int dato;

        private FileStream Stream;
        private BinaryWriter Writer1;
        private BinaryReader Reader1;

        public ArchSec()
        {
            NArch = "";
            dato = 0;
        }

        public void Abrir_Grabar(string NArch1)
        {
            NArch = NArch1;
            Stream = new FileStream(NArch, FileMode.CreateNew, FileAccess.Write);
            Writer1 = new BinaryWriter(Stream);
        }

        public void Grabar(int dato1)
        {
            dato = dato1;
            Writer1.Write(dato);
        }

        public void Cerrar_Grabar()
        {
            Writer1.Close();
            Stream.Close();
        }

        public void Abrir_Leer(string NArch1)
        {
            NArch = NArch1;
            Stream = new FileStream(NArch, FileMode.Open, FileAccess.Read);
            Reader1 = new BinaryReader(Stream);
        }

        public int Leer()
        {
            dato = Reader1.ReadInt32();
            return dato;
        }

        public void Cerrar_Leer()
        {
            Reader1.Close();
            Stream.Close();
        }


        public bool VerifiFin()
        {
            return Stream.Position == Stream.Length;
        }


        public string Descargar(string NArch1)
        {
            string res = "";
            Abrir_Leer(NArch1);
            while (!VerifiFin())
            {
                dato = Leer();
                res += dato + " | ";
            }
            Cerrar_Leer();
            return res;
        }


       



        public int LeerR(int m)
        {
            int p;
            p = (m - 1) * 4;
            Stream.Seek(p, SeekOrigin.Begin);
            dato = Reader1.ReadInt32();
            return dato;
        }



        public void GrabarR(int m, int dato1)
        {
            int p;
            p = (m - 1) * 4;
            Stream.Seek(p, SeekOrigin.Begin);
            Writer1.Write(dato1);
        }


        public int Tamaño()
        {
            return (int)Stream.Length / 4;
        }









        //examen


        //ejercicio 1
        // EJERCICIO 1: Unir dos archivos, solo elementos pares ordenados
        public void UnionPares(string NArch1, ref ArchSec A2,
                               string NArch2, ref ArchSec A3,
                               string NArch3)
        {
            int d1 = 0, d2 = 0;
            bool b1 = false, b2 = false;
            bool b = true;

            Abrir_Leer(NArch1);
            A2.Abrir_Leer(NArch2);
            A3.Abrir_Grabar(NArch3);

            while (b)
            {
                if (!b1)
                {
                    while (!VerifiFin() && !b1)
                    {
                        d1 = Leer();

                        if (d1 % 2 == 0)
                            b1 = true;
                    }
                }

                if (!b2)
                {
                    while (!A2.VerifiFin() && !b2)
                    {
                        d2 = A2.Leer();

                        if (d2 % 2 == 0)
                            b2 = true;
                    }
                }

                if (b1 && b2)
                {
                    if (d1 < d2)
                    {
                        A3.Grabar(d1);
                        b1 = false;
                    }
                    else
                    {
                        A3.Grabar(d2);
                        b2 = false;
                    }
                }
                else
                {
                    if (b1)
                    {
                        A3.Grabar(d1);
                        b1 = false;
                    }
                    else
                    {
                        if (b2)
                        {
                            A3.Grabar(d2);
                            b2 = false;
                        }
                        else
                            b = false;
                    }
                }
            }

            Cerrar_Leer();
            A2.Cerrar_Leer();
            A3.Cerrar_Grabar();
        }

        //ejercicio 2

        // EJERCICIO 2: Intercambiar solo elementos pares en el mismo archivo
        public void IntercambiarPares(string NArch1)
        {
            int i, j, x, y;

            Abrir_Modificar(NArch1);

            i = 1;
            j = Tamaño();

            while (i < j)
            {
                x = LeerR(i);

                while (i < j && x % 2 != 0)
                {
                    i++;
                    x = LeerR(i);
                }

                y = LeerR(j);

                while (i < j && y % 2 != 0)
                {
                    j--;
                    y = LeerR(j);
                }

                if (i < j)
                {
                    GrabarR(i, y);
                    GrabarR(j, x);

                    i++;
                    j--;
                }
            }

            Cerrar_Modificar();
        }

        public void Abrir_Modificar(string NArch1)
        {
            NArch = NArch1;
            Stream = new FileStream(NArch, FileMode.Open, FileAccess.ReadWrite);
            Reader1 = new BinaryReader(Stream, Encoding.UTF8, true);
            Writer1 = new BinaryWriter(Stream, Encoding.UTF8, true);
        }

        public void Cerrar_Modificar()
        {
            Writer1.Flush();
            Reader1.Close();
            Writer1.Close();
            Stream.Close();
        }


    }
}
