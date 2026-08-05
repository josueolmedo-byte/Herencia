using Herencia.Clases;

Persona objPersona1 = new Persona("0957874341", "Josué", "Olmedo", new DateOnly(2006, 10, 31));

Console.WriteLine("Persona 1");
objPersona1.Saludar();

Console.WriteLine();
Console.WriteLine("Estudiante 1");
Estudiante objEstudiante1 = new Estudiante("0957874341", "Josué", "Olmedo", new DateOnly(2006, 10, 31), "Desarrollo de Software", 2);
objEstudiante1.Saludar();
objEstudiante1.estudiar();

Console.WriteLine();
Console.WriteLine("Docente 1");
Docente objDocente1 = new Docente("0957874341", "Josué", "Olmedo", new DateOnly(2006, 10, 31), "Programación", 5);
objDocente1.Saludar();
objDocente1.enseñar();

Console.WriteLine();
Console.WriteLine("Director 1");
DirectorCarrera objDirectorCarrera = new DirectorCarrera("0957874134", "Josué", "Olmedo", new DateOnly(2006, 10, 31), "Programación", 5, "Ingeniería de Software");
objDirectorCarrera.Saludar();
objDirectorCarrera.enseñar();
objDirectorCarrera.dirigir();
Console.ReadLine();