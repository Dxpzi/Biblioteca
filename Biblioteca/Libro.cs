using System;

namespace Biblioteca
{
    internal class Libro
    {
        public int Codigo;
        public string Nombre;
        public string Autor;
        public DateTime Fecha;
        public bool Prestado;

        
        public Libro()
        {

        }
        public Libro(int codigo, string nombre, string autor, DateTime fecha, bool prestado)
        {
            Codigo = codigo;
            Nombre = nombre;
            Autor = autor;
            Fecha = fecha;
            Prestado = prestado;
        }
        public int GetCodigo()
        {
            return Codigo;
        }

        public void SetCodigo(int codigo)
        {
            Codigo = codigo;
        }

        public string GetNombre()
        {
            return Nombre;
        }

        public void SetNombre(string nombre)
        {
            Nombre = nombre;
        }
        public string GetAutor()
        {
            return Autor;
        }

        public void SetAutor(string autor)
        {
            Autor = autor;
        }
        public DateTime GetFecha()
        {
            return Fecha;
        }

        public void SetFecha(DateTime fecha)
        {
            Fecha = fecha;
        }

        public bool GetPrestado()
        {
            return Prestado;
        }

        public void SetPrestado(bool prestado)
        {
            Prestado = prestado;
        }
    }
}