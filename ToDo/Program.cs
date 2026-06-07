
List<Tarea> tareasPendientes = new List<Tarea>();
List<Tarea> tareasRealizadas = new List<Tarea>();

// principal //
generarTarea(tareasPendientes);
string opcion ="0";
Console.WriteLine("Elija Una Opcion: ");
Tarea aux = new Tarea();
int num=0;
do{
  Console.WriteLine("|1)mover tarea|2)Mostar Listas|3)buscar descripcion|0)Salir");
  opcion = Console.ReadLine();
  if(opcion == "1")
  {
    Console.WriteLine("Ingrese Una Id de una tarea pendiente");
    opcion = Console.ReadLine();
    if(int.TryParse(opcion, out num)){
      aux = buscarPorId(tareasPendientes,num);
      if(aux!=null)
      {  
       moverTarea(aux,tareasPendientes,tareasRealizadas);
      }
    }
  }else if(opcion =="2")
  {
    mostrarLista(tareasPendientes,"Tareas Pendientes");
    mostrarLista(tareasRealizadas,"tareasRealizadas");
  }else if (opcion =="3")
  {
    Console.WriteLine("Ingrese una Descripcion");
    opcion = Console.ReadLine();
    aux = buscarPorDescripcion(tareasPendientes,opcion);
    if (aux!=null)
    {
        Console.WriteLine("resultado encontrado: ");
        mostrarTarea(aux);
    }
    
  }
}while(opcion !="0");


// funciones ///
void generarTarea(List<Tarea> salida)
{
  int num;
  Random rnd = new Random();
  int cantTareas;
  cantTareas = rnd.Next(1,10);
  Tarea[] generar = new Tarea[cantTareas];
  for (int i=0; i <cantTareas; i++)
  {
    num = rnd.Next(10);
    generar[i] = new Tarea();
    num = rnd.Next(10);
    generar[i].descripcion =DatosTareas.Descripciones[num];
    generar[i].id = 1000+i;
    generar[i].duracion= num;
    salida.Add(generar[i]);
  }
  Console.WriteLine("Cantidad de Tareas:"+cantTareas);
}
void mostrarTarea(Tarea entrada)
{
  Console.WriteLine($"Descripcion: {entrada.descripcion}");
  Console.WriteLine("Duracion: "+entrada.duracion);
  Console.WriteLine("ID"+entrada.id);
}
Tarea buscarPorId(List<Tarea> lista, int id)
{
  Tarea resultado = lista.Find(t => t.id == id);
  return resultado;
}
void moverTarea(Tarea mover, List<Tarea>entrada, List<Tarea> salida)
{
  entrada.Remove(mover);
  salida.Add(mover);
  Console.WriteLine("Se ha movido la tarea a tareas realizadas");
}
void mostrarLista(List<Tarea>lista,string encabezado)
{
  Console.WriteLine($"--------------------{encabezado}-----------------");
  foreach (Tarea item in lista)
  {
      mostrarTarea(item);
  }
  Console.WriteLine("---------------------------------------");
}
Tarea buscarPorDescripcion(List<Tarea> lista, string Descripcion)
{
  Tarea resultado = lista.Find(t => t.descripcion == Descripcion);
  return resultado;
}

