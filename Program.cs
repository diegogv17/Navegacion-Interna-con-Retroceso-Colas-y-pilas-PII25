using Navegación_Interna_con_Retroceso.Navigation;

internal class Program
{
     static void Main(string[] args)
    {
            var navigation = new LinkedStack();

            Console.WriteLine("=== Simulación de Navegación ===");
            Visit(navigation, "Inicio");
            Visit(navigation, "Configuración");
            Visit(navigation, "Reportes");
            Visit(navigation, "Perfil");
            Visit(navigation, "Notificaciones");
            Visit(navigation, "Ayuda");

            Console.WriteLine("\n=== Retrocediendo 3 pasos ===");
            GoBack(navigation);
            GoBack(navigation);
            GoBack(navigation);

            Console.WriteLine("\n=== Estado Final ===");
            Console.WriteLine("Sección actual: " + navigation.Peek());

        static void Visit(LinkedStack stack, string name)
        {
            var section = new Section(name);
            stack.Push(section);
            Console.WriteLine("Ingresando a: " + section);
        }

        static void GoBack(LinkedStack stack)
        {
            Console.WriteLine("\nRetrocediendo...");
            stack.Pop();

            var current = stack.Peek();

            if (current != null)
                Console.WriteLine("Sección actual ahora es: " + current);
            else
                Console.WriteLine("No hay más secciones.");
        }

    }
}