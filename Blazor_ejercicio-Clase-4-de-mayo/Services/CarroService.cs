using Blazor_ejercicio.Models;
using System.Text.Json;

namespace Blazor_ejercicio.Services
{
    public class CarroService
    {
        private readonly string _rutaArchivo = "carros.json";

        public void Guardar(Carro nuevoCarro)
        {
            var lista = Leer();
            lista.Add(nuevoCarro);
            GuardarTodo(lista);
        }

        public List<Carro> Leer()
        {
            if (!File.Exists(_rutaArchivo))
                return new List<Carro>();

            try
            {
                var json = File.ReadAllText(_rutaArchivo);
                return JsonSerializer.Deserialize<List<Carro>>(json) ?? new List<Carro>();
            }
            catch
            {
                return new List<Carro>();
            }
        }

        public void Eliminar(string placa)
        {
            var lista = Leer();
            var carro = lista.FirstOrDefault(c => c.Placa == placa);
            if (carro != null)
            {
                lista.Remove(carro);
                GuardarTodo(lista);
            }
        }

        public void Actualizar(Carro carroActualizado)
        {
            var lista = Leer();
            var index = lista.FindIndex(c => c.Placa == carroActualizado.Placa);
            if (index != -1)
            {
                lista[index] = carroActualizado;
                GuardarTodo(lista);
            }
        }

        private void GuardarTodo(List<Carro> lista)
        {
            var opciones = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(lista, opciones);
            File.WriteAllText(_rutaArchivo, json);
        }
    }
}
