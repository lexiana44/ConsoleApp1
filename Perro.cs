using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace POO_EJ2
{
    public class Perro
    {
        // Encapsulamiento: los atributos son private y no pueden accederse directament desde otra clase.

        private string nombre;
        private string raza;
        private string altura;
        private string edad;
        private string genero;

        // propiedades publicas para acceder a los atrbutos privados

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        public string Raza
        {
            get { return raza; }
            set { raza = value; }
        }

        public string Altura
        {
            get { return altura; }
            set { altura = value; }
        }

        public string Edad
        {
            get { return edad; }
            set { edad = value; }
        }

        public string Genero
        {
            get { return genero; }
            set { genero = value; }
        }

        public Perro() { }

        public Perro(string nombre, string raza, string altura, string edad, string genero)
        {
            this.nombre = nombre;
            this.raza = raza;
            this.altura = altura;
            this.edad = edad;
            this.genero = genero;
        }

        public void Dormir()
        {
            Console.WriteLine($"{nombre} está durmiendo... Zzz");
        }

        public void Ladrar()
        {
            Console.WriteLine($"{nombre} dice: Guau guau");
        }

        public string Comer(string carne)
        {
            return $"{nombre} mide {altura} y comerá {carne}";
        }
    }
}