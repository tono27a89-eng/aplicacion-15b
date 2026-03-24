using System.Runtime.CompilerServices;

Dictionary<int,Producto>producto=new Dictionary<int, Producto>();

int opcion;
int cod;
do
{
    Console.WriteLine("menu:");
    Console.WriteLine("1. agregar producto");
    Console.WriteLine("2. modificar producto");
    Console.WriteLine("3. eliminar producto");
    Console.WriteLine("4. buscar producto");
    Console.WriteLine("5. mostrar producto");
    Console.WriteLine("6. registrar venta");
    Console.WriteLine("7. registrar compra");
    Console.WriteLine("8. mostrar el producto mas caro");
    Console.WriteLine("9. mostrar el producto con menor existencia");
    Console.WriteLine("10. mostrar el total de inventario");
    Console.WriteLine("11. salir");
    int.TryParse(Console.ReadLine(), out opcion);
    switch (opcion)
    {
        case 1:
            bool validar = false;
            while (validar != true)
            {
                Console.WriteLine("ingrese la cantidad de productos a registrar:");
                int.TryParse(Console.ReadLine(), out int lim);
                if (lim >0)
                {
                    validar = true;
                    for (int i = 0; i < lim; i++)
                    {
                        Producto p1 = new Producto();
                        Console.WriteLine("ingrese codigo: ");int.TryParse(Console.ReadLine(), out cod);
                        if (cod == 0 || producto.ContainsKey(cod)) { Console.WriteLine("codigo invalido");i--; }
                        else
                        {
                            p1.codigo= cod;
                            Console.WriteLine("ingrese nombre del producto: ");p1.nombre = Console.ReadLine();
                            Console.WriteLine("ingrese precio del producto: ");p1.precio= double.Parse(Console.ReadLine());
                            Console.WriteLine(" ingrese cantidad: "); p1.cantidad= double.Parse(Console.ReadLine());
                         producto[cod] = p1;
                           
                        }
                        
                    }
                }
                else
                {
                    Console.WriteLine("registro invalido");
                }
            }
    break;
            case 2:
            int canti = producto.Count;
            if (canti > 0)
            {
                Producto p = new Producto();
                Console.WriteLine("ingrese el codigo del producto a modificar: "); int.TryParse(Console.ReadLine(), out cod);
                if (cod != 0 || producto.ContainsKey(cod))
                {
                    p.codigo = cod;
                    Console.WriteLine("ingrese  nuevo nombre del producto: "); p.nombre = Console.ReadLine();
                    Console.WriteLine("ingrese nuevo  precio del producto: "); p.precio = double.Parse(Console.ReadLine());
                    Console.WriteLine("ingrese nueva cantidad del producto: "); p.cantidad = double.Parse(Console.ReadLine());
                    producto[cod] = p;
                }
                else
                {
                    Console.WriteLine("codigo invalido");
                }
            }
            else { Console.WriteLine("productos sin existencia"); }
            break;
        case 3:
            canti = producto.Count;
            if (canti > 0)
            {
                Console.WriteLine("ingrese codigo de producto a eliminar: "); int.TryParse(Console.ReadLine(), out cod);
                if (producto.ContainsKey(cod))
                {
                    producto.Remove(cod);
                    Console.WriteLine("producto eliminado");
                }
                else
                {
                    Console.WriteLine("codigo invalido");
                }
            }
            else { Console.WriteLine("producto sin existencia"); }
            break;
        case 4:
            Console.WriteLine("ingrese codigo de producto a buscar: "); int.TryParse(Console.ReadLine(), out cod);
            if ( producto.ContainsKey(cod)) { producto[cod].mostrar(); }
            else
            {               
                Console.WriteLine("codigo invalido");
            }

            break;
        case 5:
             canti = producto.Count;
            if (canti>0)
            {
                foreach (KeyValuePair<int,Producto>item in producto)
                {
                    int id= item.Key;
                    producto[id].mostrar();
                }
            }
            else
            {
                Console.WriteLine("no exite ningun producto");
            }
            break;
        case 6:
            Console.WriteLine("ingrese codigo de producto a vender: "); int.TryParse(Console.ReadLine(), out cod);
            if ( producto.ContainsKey(cod)) {
                Console.WriteLine("ingrese cantidad a vender"); double venta = double.Parse(Console.ReadLine());
                ;
                if (producto[cod].Existencia(venta))
                {
                    double subtotal = producto[cod].Venta(venta);
                    producto[cod].cantidad = producto[cod].VentaInv(venta);
                    Console.WriteLine("el subtotal de la venta es: "+subtotal);
                }
                else
                {
                    Console.WriteLine("producto inesistente");
                }
            }
            else
            {                
                Console.WriteLine("codigo invalido");
            }
            break;
        case 7:
            Console.WriteLine("ingrese codigo de producto comprado: "); int.TryParse(Console.ReadLine(), out cod);
            if ( producto.ContainsKey(cod))
            {
                Console.WriteLine("ingrese la cantidad de producto comprado"); double compra = double.Parse(Console.ReadLine());
                double nuevostock = producto[cod].Compra(compra);
                producto[cod].cantidad = nuevostock;
                Console.WriteLine($"la exitencia del producto es "); producto[cod].mostrar();
            }
            else
            {
               
                Console.WriteLine("producto inesistente");
            }
            break;
        case 8:
            canti= producto.Count;
            if (canti>0)
            {
                Producto mascaro = producto[0];
                for (int i = 1; i <= canti; i++)
                {
                    if (producto[i].precio > mascaro.precio)
                    {
                        mascaro= producto[i];
                    }
                }
                Console.WriteLine("mas caro es: ");
                mascaro.mostrar();
              }
            else
            { Console.WriteLine("productos sin existencia"); }
            break;
            case 9:
            canti = producto.Count;
            if (canti>0)
            {
                Producto menor= producto[0];
                for(int i = 1;i <= canti; i++)
                {
                    if (producto[i].cantidad < menor.cantidad)
                    {
                        menor= producto[i];
                    }
                }
                Console.WriteLine("menor stock: ");menor.mostrar();
            }
            else
            {
                Console.WriteLine("productos sin existencia");
            }
                break;
        case 10:
            canti=producto.Count;
            double totalinv = 0;
            if (canti>0)
            {
                for (int i = 1; i <= canti; i++)
                {
                    totalinv += producto[i].Valorinv();
                }
            }
            else { Console.WriteLine("sin existencia de productos"); }
            break;
            default:
            Console.WriteLine("ingrese opcion valida");
            break;
            
    }
} while (opcion!= 11);
Console.WriteLine("hasta luego");
class Producto
{
    public int codigo;
    public String nombre;
    public double precio;
    public double cantidad;
    public double Venta(double vent) { return vent * precio;  }
    public double VentaInv(double vent) { return cantidad- vent; }  
    public double Compra(double compa) {  return compa + cantidad; }
    public bool Existencia(double canti) { if (canti > cantidad) { return false; } else { return true; } }
    public void mostrar()
    {
        Console.WriteLine($"codigo: {codigo} | nombre:{nombre} | precio: {precio} | cantidad {cantidad} ");
    }
    public double Valorinv() { return precio * cantidad; }
}