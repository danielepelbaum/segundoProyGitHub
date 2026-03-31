class progranm
{

static void main(string[] args)
{
    Dictionary<string, int> inventario = new Dictionary<string,int>();
    inventario.Add["madera", 5];
    inventario.Add["vidrio", 0];
    inventario.Add["oro", 10];
    int opcion;
    string recurso;
    int cantidad;
        do {
            Console.Clear();
            opcion = Funciones.IngresarNumero("Ingrese opción:");

            switch(opcion) {
                case 1:
                foreach(string item in inventario.Keys) {
                    Console.WriteLine("MATERIAL: " + item + ", STOCK: " + inventario[item]);
                }
                break;
                case 2:
                recurso = Funciones.IngresarTexto("Ingrese recurso:").ToLower();
                cantidad = Funciones.IngresarNumero("Ingrese cantidad a sumar:");
                if(inventario.ContainsKey(recurso)) {
                    inventario[recurso] += cantidad;
                } else {
                    inventario.Add(recurso, cantidad);
                }
                break;
                case 3:
                recurso = Funciones.IngresarTexto("Ingrese recurso:").ToLower();
                cantidad = Funciones.IngresarNumero("Ingrese cantidad a consumir:");
                if(inventario.ContainsKey(recurso) && inventario[recurso] - cantidad >= 0) {
                    inventario[recurso] -= cantidad;
                    Console.WriteLine("CONSUMICION COMPLETADA");
                    if (inventario[recurso] < 5){
                        Console.WriteLine("ALERTA: REABASTECER " + recurso);
                    }
                }
                else{
                    Console.WriteLine("No se pudo realizar la consumicion.");
                }
                break;
                case 4:
                break;
            }
            Console.ReadLine();

        } while(opcion != 5);

}
        static int IngresarNumero(string mensaje)
        {
            int num = 0;
            bool pude;
            do
            {
                Console.WriteLine(mensaje);
                pude = int.TryParse(Console.ReadLine(), out num);
                if (pude == false)
                {
                    Console.WriteLine("¡Te pedí un número che!");
                }
            }
            while (pude == false);
            return num;
        }
        static string IngresarTexto(string Mensaje)
        {
            string texto = "";
            while (texto == "")
            {
                Console.WriteLine(Mensaje);
                texto = Console.ReadLine();
            }
            return texto;
        }
        static int IngresarNumeroConRango(string mensaje, int desde, int hasta)
        {
            int num = desde;
            bool pude;
            if (num >= desde && num <= hasta)
            {
                do
                {
                    Console.WriteLine(mensaje);
                    pude = int.TryParse(Console.ReadLine(), out num);
                    if (pude == false)
                    {
                        Console.WriteLine("¡Te pedí un número che!");
                    }
                }
                while (pude == false || num < desde || num > hasta);
            }
            return num;
        }
}