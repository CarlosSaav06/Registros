using Variables.Modelos;


namespace Variables.Dao
{
    internal class ProductoDao
    {
        private ProductoDao[] carrito = new Producto[10];
            private int pos = 0;

        public ProductoDao() { }

        public void Agregar(ProductoDao prod)
        {
            carrito[pos++] = prod;
        }
    }
}
