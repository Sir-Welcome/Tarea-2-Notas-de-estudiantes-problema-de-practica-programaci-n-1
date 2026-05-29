// See https://aka.ms/new-console-template for more information
using System;
using System.Collections.Generic;

//Console.WriteLine("Favor incerte el nombre del estudiante:");
//Console.ReadLine();

//Mi lista de estudiantes.
List<string> Estudiantes = new List<string>();

//Lista de notas.
List<string> Notas = new List<string>();

// LUEGO de la clase del JUEVES 28, agrege otras listas para poder guardar y luego imprimir todo lo que se pidio.
// Lista para guardar todas las notas numéricas.
List<List<int>> TodasLasNotas = new List<List<int>>();

// Lista para guardar promedios.
List<int> Promedios = new List<int>();

//Pedir el numero de estudiantes
Console.Write("¿Cuántos estudiantes deseas agregar?: ");
int Ne = int.Parse(Console.ReadLine());

//Pedir el total de Notas a ingresar.
Console.Write("¿Cuántos notas deseas agregar?: ");
int Nts = int.Parse(Console.ReadLine());

//Bucle for para pedir N cantidad de nombres de estudiantes
for (int i = 0; i < Ne; i++)
{
    Console.Write($"\nIngresa el nombre {i + 1}: ");
    string estudiante = Console.ReadLine();
    Estudiantes.Add(estudiante);

    // Lista temporal para las notas del estudiante
    List<int> notasEstudiante = new List<int>();


    //Bucle for para pedir N cantidad de calificaciones a promediar y una variable para que almacene el aumento de estas.
    int suma = 0;

    for (int j = 0; j < Nts; j++)
    {
        Console.Write($"Ingrese la nota {j + 1}: ");
        int nt = int.Parse(Console.ReadLine());

        suma = suma + nt;

        notasEstudiante.Add(nt);

    }

    // Guardar notas "Numericas" del/os estudiante(s).
    TodasLasNotas.Add(notasEstudiante);
    //Promedio.
    int promedio = suma / Nts;

    // Guardar promedio
    Promedios.Add(promedio);

    //Antiguas vaiables de calificaciones fijas que decidi cambiar por el incremento del bucle. Ya no son necesatias.
    // Console.WriteLine("Primera nota:");
    //N1 = int.Parse(Console.ReadLine());
    //Console.WriteLine("Segunda nota:");
    //N2 = int.Parse(Console.ReadLine());
    //Console.WriteLine("Tercera nota:");
    //N3 = int.Parse(Console.ReadLine());
    //Console.WriteLine("Cuarta nota:");
    //N4 = int.Parse(Console.ReadLine());
    //Console.WriteLine("Quinta nota:");
    //N5 = int.Parse(Console.ReadLine());

    string nota;

    //Mi condicional para la converción del promedio numerico a nota en letras
    if (promedio >= 90 && promedio <= 100)
    {
        // Console.WriteLine("Su calificación es: A");
        nota = "A";
    }
    else if (promedio >= 80 && promedio < 90)
    {

        //Console.WriteLine("Su calificación es: B");
        nota = "B";
    }
    else if (promedio >= 70 && promedio < 80)
    {

        // Console.WriteLine("Su calificación es: C");
        nota = "C";
    }
    else if (promedio < 70)
    {

        //Console.WriteLine("Su calificación es: F");
        nota = "F";
    }
    else
    {
        Console.WriteLine("Favor intente nuevamente pero con valores validos.");
        nota = "Error";

    }
    Notas.Add(nota);
}
// Imprimir resultados
//Console.WriteLine("\nEstudiantes y resultados:");
//for (int k = 0; k < Estudiantes.Count; k++)
//{
//    Console.WriteLine($"Nombre: {Estudiantes[k]} -- Literal final: {Notas[k]}");
//}
//Con console . clear podemos limpiar lo entrado anteriormente, pero en ese no lo usare.
Console.WriteLine("\t\tColegio Dios es bueno.");
Console.WriteLine("\t\tCalificaciones del cuatrimestre\n");

Console.WriteLine("====================================================================");

// Encabezados
Console.Write($"{"Nombre",-15}");

for (int i = 0; i < Nts; i++)
{
    Console.Write($"{"Nota " + (i + 1),-10}");
}

Console.Write($"{"Promedio",-12}{"Literal",-10}");
Console.WriteLine();

Console.WriteLine("====================================================================");

// Imprimir estudiantes
for (int k = 0; k < Estudiantes.Count; k++)
{
    Console.Write($"{Estudiantes[k],-15}");

    // Imprimir cada nota individual
    for (int l = 0; l < TodasLasNotas[k].Count; l++)
    {
        Console.Write($"{TodasLasNotas[k][l],-10}");
    }
    // Imprimir promedio y literal
    Console.Write($"{Promedios[k],-12}");
    Console.Write($"{Notas[k],-10}");

    Console.WriteLine();
}


//foreach (var estudiante in Estudiantes) 
//{
//  Console.WriteLine(estudiante);
//}

//Declarar mi promedio y variable de calificaciones

//Console.WriteLine("\n--- Lista de Nombres Ingresados ---");