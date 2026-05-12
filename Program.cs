using POO_EJ2;

Perro perro1 = new Perro();

//se usan propiedades publicas, no se puede acceder directamente a los atributos private

perro1.Nombre = "Diego";
perro1.Raza = "Caniche";
perro1.Altura = "20cm";
perro1.Edad = "2 años";
perro1.Genero = "macho";

Perro perro2 = new Perro("Koda", "Ovejero", "65cm", "2 años", "macho");

Console.WriteLine("--- Perro 1 ---");

perro1.Dormir();

string resultadoComer = perro1.Comer("salchicha");
Console.WriteLine(resultadoComer);

Console.WriteLine("--- Perro 2 ---");

perro2.Ladrar();
Console.WriteLine(perro2.Comer("pollo"));

Console.WriteLine("Presione cualquier tecla para salir");
Console.ReadKey();