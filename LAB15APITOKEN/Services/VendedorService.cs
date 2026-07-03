using System.Collections.Generic;

namespace LAB15APITOKEN.Services
{
    public class VendedorService
    {
        public List<Producto> ObtenerProductosDelVendedor()
        {
            return new List<Producto>
            {
                new Producto { Id = 1, Nombre = "Laptop de vendedor", Precio = 1200.00m },
                new Producto { Id = 2, Nombre = "Licencia de software", Precio = 50.00m },
                new Producto { Id = 3, Nombre = "Suscripción Premium", Precio = 120.00m }
            };
        }
    }
}