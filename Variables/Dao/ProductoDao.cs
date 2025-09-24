

using System;
using Registros.Modelos;

namespace Registros.Dao
{
    public class ProductoDao
    {
        //ok
        private static int TAM = 5;
        private int TAMAÑO = 10;
        private Producto[] carrito = new Producto[10];
        private int pos = 0;

        public void Agregar(Producto prod)
        {
            if (pos < TAMAÑO)
            {
                carrito[pos++] = prod;
            }
            else Console.WriteLine("No se puede agregar mas productos");
        }

        public Producto[] VerCarrito()
        {
            return carrito;
        }
    }
}
