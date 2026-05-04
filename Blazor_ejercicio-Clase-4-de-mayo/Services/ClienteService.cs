using Blazor_ejercicio.Models;
using System.Text.Json;

namespace Blazor_ejercicio.Services
{
    public class ClienteService
    {
        //Todo este código va dentro de public class ClienteService

        private readonly string _rutaArchivo = "clientes.json";

        public void Guardar(Cliente nuevoCliente)
        {
            //Leer la lista actual (o crear una nueva si el archivo no existe)
            List<Cliente> lista = new();
            if (File.Exists(_rutaArchivo))
            {
                var jsonExistente = File.ReadAllText(_rutaArchivo);
                lista = JsonSerializer.Deserialize<List<Cliente>>(jsonExistente) ?? new();
            }

            //Agregar el nuevo cliente a la lista
            lista.Add(nuevoCliente);

            //Serializar el Json y escribir en el disco
            var opciones = new JsonSerializerOptions { WriteIndented = true };
            var nuevoJson = JsonSerializer.Serialize(lista, opciones);
            File.WriteAllText(_rutaArchivo, nuevoJson);
        }

        //Devuelve una lista de Clientes leidos desde el archivo
        public List<Cliente> Leer()
        {
            if (!File.Exists(_rutaArchivo))
                return new List<Cliente>();

            try
            {
                var json = File.ReadAllText(_rutaArchivo);
                return JsonSerializer.Deserialize<List<Cliente>>(json) ?? new List<Cliente>();
            }
            catch
            {
                return new List<Cliente>();
            }
        }

        // Elimina un cliente por su NIT
        public void Eliminar(string nit)
        {
            var lista = Leer();
            var cliente = lista.FirstOrDefault(c => c.Nit == nit);
            if (cliente != null)
            {
                lista.Remove(cliente);
                GuardarTodo(lista);
            }
        }

        // Actualiza un cliente existente
        public void Actualizar(Cliente clienteActualizado)
        {
            var lista = Leer();
            var index = lista.FindIndex(c => c.Nit == clienteActualizado.Nit);
            if (index != -1)
            {
                lista[index] = clienteActualizado;
                GuardarTodo(lista);
            }
        }

        // Método privado para guardar la lista completa
        private void GuardarTodo(List<Cliente> lista)
        {
            var opciones = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(lista, opciones);
            File.WriteAllText(_rutaArchivo, json);
        }
    }
}
