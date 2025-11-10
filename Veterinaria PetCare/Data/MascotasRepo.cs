using Veterinaria_PetCare.Models;

namespace Veterinaria_PetCare.Data
{
    public class MascotasRepo
    {
        private static readonly List<Mascota> _mascotas = new();

        private static int _nextId = 1;

        public static IReadOnlyList<Mascota> ObtenerTodos() => _mascotas.AsReadOnly();

        public static void Agregar(Mascota m)
        {
            m.Id = ++_nextId;
            _mascotas.Add(m);
        }
    }
}
