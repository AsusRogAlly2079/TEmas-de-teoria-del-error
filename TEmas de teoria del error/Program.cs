
using System.Globalization;
using System.Text;

using System;


namespace MetodosNumericos
{
    internal class Program
    {  // Funciones f(x)
        static double F1(double x) => x * x - 4.0;
        static double F2(double x) => x * x * x - x - 2.0;
        static double F3(double x) => Math.Cos(x) - x;
        static double F4(double x) => Math.Exp(-x) - x;
        static double F5(double x) => x * x - 5.0;

        // Derivadas f'(x)
        static double DF1(double x) => 2.0 * x;
        static double DF2(double x) => 3.0 * x * x - 1.0;
        static double DF3(double x) => -Math.Sin(x) - 1.0;
        static double DF4(double x) => -Math.Exp(-x) - 1.0;
        static double DF5(double x) => 2.0 * x;

        // Funciones g(x) para Punto Fijo
        static double G2(double x) => Math.Pow(x + 2.0, 1.0 / 3.0);
        static double G3(double x) => Math.Cos(x);
        static double G4(double x) => Math.Exp(-x);
        static double G5(double x) => (x + 5.0 / x) / 2.0;
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            bool salir = false;

            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("==============================================");
                Console.WriteLine("   METODOS NUMERICOS - TEORIA DEL ERROR");
                Console.WriteLine("==============================================");
                Console.WriteLine("1. Biseccion");
                Console.WriteLine("2. Newton-Raphson");
                Console.WriteLine("3. Punto Fijo");
                Console.WriteLine("4. Falsa Posicion");
                Console.WriteLine("5. Secante");
                Console.WriteLine("0. Salir");
                Console.WriteLine();
                Console.Write("Elige una opcion: ");
                string opcion = (Console.ReadLine() ?? "").Trim();

                switch (opcion)
                {
                    case "1":
                        MetodoBiseccion();
                        break;
                    case "2":
                        MetodoNewtonRaphson();
                        break;
                    case "3":
                        MetodoPuntoFijo();
                        break;
                    case "4":
                        MetodoFalsaPosicion();
                        break;
                    case "5":
                        MetodoSecante();
                        break;
                    case "0":
                        salir = true;
                        continue;
                    default:
                        Console.WriteLine("Opcion invalida.");
                        break;
                }

                Console.WriteLine();
                Console.WriteLine("Presiona ENTER para volver al menu...");
                Console.ReadLine();
            }
        }

        static void MetodoBiseccion()
        {
            Console.Clear();
            Console.WriteLine("===== METODO DE BISECCION =====\n");

            var f = SeleccionarFuncion();
            if (f == null) return;

            double a = LeerDouble("Ingrese a: ");
            double b = LeerDouble("Ingrese b: ");
            double tolerancia = LeerDouble("Ingrese tolerancia: ");
            int maxIter = LeerEnteroPositivo("Ingrese maximo de iteraciones: ");

            double fa = f(a);
            double fb = f(b);

            if (fa * fb >= 0)
            {
                Console.WriteLine("\nERROR: f(a) y f(b) deben tener signos opuestos.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("{0,-5}{1,-15}{2,-15}{3,-15}{4,-15}{5,-15}", "Iter", "a", "b", "c", "f(c)", "Error");

            double c = 0;
            double fc = 0;
            bool convergio = false;

            for (int i = 1; i <= maxIter; i++)
            {
                c = (a + b) / 2.0;
                fc = f(c);
                double error = Math.Abs(b - a) / 2.0;

                Console.WriteLine("{0,-5}{1,-15:F8}{2,-15:F8}{3,-15:F8}{4,-15:F8}{5,-15:F8}", i, a, b, c, fc, error);

                if (Math.Abs(fc) < tolerancia || error < tolerancia)
                {
                    convergio = true;
                    break;
                }

                if (fa * fc < 0)
                {
                    b = c;
                    fb = fc;
                }
                else
                {
                    a = c;
                    fa = fc;
                }
            }

            MostrarResultado(convergio, c, fc);
        }

        static void MetodoNewtonRaphson()
        {
            Console.Clear();
            Console.WriteLine("===== METODO DE NEWTON-RAPHSON =====\n");

            int opcion = MostrarFuncionesYLeerOpcion();
            Func<double, double> f = ObtenerFuncion(opcion);
            Func<double, double> df = ObtenerDerivada(opcion);

            if (f == null || df == null)
            {
                Console.WriteLine("Opcion invalida.");
                return;
            }

            double x0 = LeerDouble("Ingrese x0: ");
            double tolerancia = LeerDouble("Ingrese tolerancia: ");
            int maxIter = LeerEnteroPositivo("Ingrese maximo de iteraciones: ");

            Console.WriteLine();
            Console.WriteLine("{0,-5}{1,-15}{2,-15}{3,-15}{4,-15}", "Iter", "x0", "x1", "f(x1)", "Error");

            double x1 = x0;
            double fx1 = f(x0);
            bool convergio = false;

            for (int i = 1; i <= maxIter; i++)
            {
                double dfx0 = df(x0);
                if (Math.Abs(dfx0) < 1e-14)
                {
                    Console.WriteLine("\nERROR: la derivada es cero. El metodo no puede continuar.");
                    return;
                }

                x1 = x0 - f(x0) / dfx0;
                fx1 = f(x1);
                double error = Math.Abs(x1 - x0);

                Console.WriteLine("{0,-5}{1,-15:F8}{2,-15:F8}{3,-15:F8}{4,-15:F8}", i, x0, x1, fx1, error);

                if (Math.Abs(fx1) < tolerancia || error < tolerancia)
                {
                    convergio = true;
                    break;
                }

                x0 = x1;
            }

            MostrarResultado(convergio, x1, fx1);
        }

        static void MetodoPuntoFijo()
        {
            Console.Clear();
            Console.WriteLine("===== METODO DE PUNTO FIJO =====\n");

            int opcion = MostrarFuncionesYLeerOpcion();
            Func<double, double> f = ObtenerFuncion(opcion);
            Func<double, double> g = ObtenerG(opcion);

            if (f == null || g == null)
            {
                Console.WriteLine("Opcion invalida o funcion no configurada para punto fijo.");
                return;
            }

            double x0 = LeerDouble("Ingrese x0: ");
            double tolerancia = LeerDouble("Ingrese tolerancia: ");
            int maxIter = LeerEnteroPositivo("Ingrese maximo de iteraciones: ");

            Console.WriteLine();
            Console.WriteLine("{0,-5}{1,-15}{2,-15}{3,-15}{4,-15}", "Iter", "x0", "x1", "f(x1)", "Error");

            double x1 = x0;
            double fx1 = f(x0);
            bool convergio = false;

            for (int i = 1; i <= maxIter; i++)
            {
                x1 = g(x0);
                fx1 = f(x1);
                double error = Math.Abs(x1 - x0);

                Console.WriteLine("{0,-5}{1,-15:F8}{2,-15:F8}{3,-15:F8}{4,-15:F8}", i, x0, x1, fx1, error);

                if (Math.Abs(fx1) < tolerancia || error < tolerancia)
                {
                    convergio = true;
                    break;
                }

                x0 = x1;
            }

            MostrarResultado(convergio, x1, fx1);
        }

        static void MetodoFalsaPosicion()
        {
            Console.Clear();
            Console.WriteLine("===== METODO DE FALSA POSICION =====\n");

            var f = SeleccionarFuncion();
            if (f == null) return;

            double a = LeerDouble("Ingrese a: ");
            double b = LeerDouble("Ingrese b: ");
            double tolerancia = LeerDouble("Ingrese tolerancia: ");
            int maxIter = LeerEnteroPositivo("Ingrese maximo de iteraciones: ");

            double fa = f(a);
            double fb = f(b);

            if (fa * fb >= 0)
            {
                Console.WriteLine("\nERROR: f(a) y f(b) deben tener signos opuestos.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("{0,-5}{1,-15}{2,-15}{3,-15}{4,-15}{5,-15}", "Iter", "a", "b", "c", "f(c)", "Error");

            double c = 0;
            double fc = 0;
            bool convergio = false;

            for (int i = 1; i <= maxIter; i++)
            {
                double denominador = fb - fa;
                if (Math.Abs(denominador) < 1e-14)
                {
                    Console.WriteLine("\nERROR: division por cero en la formula de falsa posicion.");
                    return;
                }

                c = b - (fb * (b - a)) / denominador;
                fc = f(c);
                double error = Math.Abs(b - a);

                Console.WriteLine("{0,-5}{1,-15:F8}{2,-15:F8}{3,-15:F8}{4,-15:F8}{5,-15:F8}", i, a, b, c, fc, error);

                if (Math.Abs(fc) < tolerancia || error < tolerancia)
                {
                    convergio = true;
                    break;
                }

                if (fa * fc < 0)
                {
                    b = c;
                    fb = fc;
                }
                else
                {
                    a = c;
                    fa = fc;
                }
            }

            MostrarResultado(convergio, c, fc);
        }

        static void MetodoSecante()
        {
            Console.Clear();
            Console.WriteLine("===== METODO DE LA SECANTE =====\n");

            var f = SeleccionarFuncion();
            if (f == null) return;

            double x0 = LeerDouble("Ingrese x0: ");
            double x1 = LeerDouble("Ingrese x1: ");
            double tolerancia = LeerDouble("Ingrese tolerancia: ");
            int maxIter = LeerEnteroPositivo("Ingrese maximo de iteraciones: ");

            Console.WriteLine();
            Console.WriteLine("{0,-5}{1,-15}{2,-15}{3,-15}{4,-15}", "Iter", "x0", "x1", "x2", "Error");

            double fx0 = f(x0);
            double fx1 = f(x1);
            double x2 = x1;
            double fx2 = fx1;
            bool convergio = false;

            for (int i = 1; i <= maxIter; i++)
            {
                double denominador = fx1 - fx0;
                if (Math.Abs(denominador) < 1e-14)
                {
                    Console.WriteLine("\nERROR: denominador muy cercano a cero en secante.");
                    return;
                }

                x2 = x1 - (fx1 * (x1 - x0)) / denominador;
                fx2 = f(x2);
                double error = Math.Abs(x2 - x1);

                Console.WriteLine("{0,-5}{1,-15:F8}{2,-15:F8}{3,-15:F8}{4,-15:F8}", i, x0, x1, x2, error);

                if (Math.Abs(fx2) < tolerancia || error < tolerancia)
                {
                    convergio = true;
                    break;
                }

                x0 = x1;
                fx0 = fx1;
                x1 = x2;
                fx1 = fx2;
            }

            MostrarResultado(convergio, x2, fx2);
        }

        static void MostrarResultado(bool convergio, double raiz, double fx)
        {
            Console.WriteLine();
            if (convergio)
                Console.WriteLine("Convergio correctamente.");
            else
                Console.WriteLine("No convergio en el numero maximo de iteraciones.");

            Console.WriteLine("Raiz aproximada: " + raiz.ToString("F10"));
            Console.WriteLine("f(raiz): " + fx.ToString("F10"));
        }

        static Func<double, double> SeleccionarFuncion()
        {
            int opcion = MostrarFuncionesYLeerOpcion();
            return ObtenerFuncion(opcion);
        }

        static int MostrarFuncionesYLeerOpcion()
        {
            Console.WriteLine("Funciones disponibles:");
            Console.WriteLine("1. f(x) = x^2 - 4");
            Console.WriteLine("2. f(x) = x^3 - x - 2");
            Console.WriteLine("3. f(x) = cos(x) - x");
            Console.WriteLine("4. f(x) = e^(-x) - x");
            Console.WriteLine("5. f(x) = x^2 - 5");
            Console.Write("Elige una funcion: ");
            int opcion;
            int.TryParse(Console.ReadLine(), out opcion);
            return opcion;
        }

        static Func<double, double> ObtenerFuncion(int opcion)
        {
            switch (opcion)
            {
                case 1: return F1;
                case 2: return F2;
                case 3: return F3;
                case 4: return F4;
                case 5: return F5;
                default: return null;
            }
        }

        static Func<double, double> ObtenerDerivada(int opcion)
        {
            switch (opcion)
            {
                case 1: return DF1;
                case 2: return DF2;
                case 3: return DF3;
                case 4: return DF4;
                case 5: return DF5;
                default: return null;
            }
        }

        static Func<double, double> ObtenerG(int opcion)
        {
            switch (opcion)
            {
                case 1: return x => 0.5 * (x + 4.0 / x);
                case 2: return G2;
                case 3: return G3;
                case 4: return G4;
                case 5: return G5;
                default: return null;
            }
        }

        static double LeerDouble(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                string entrada = (Console.ReadLine() ?? "").Trim();

                if (double.TryParse(entrada, NumberStyles.Float, CultureInfo.InvariantCulture, out double valor))
                    return valor;

                if (double.TryParse(entrada, NumberStyles.Float, CultureInfo.CurrentCulture, out valor))
                    return valor;

                Console.WriteLine("Valor invalido. Intenta de nuevo.");
            }
        }

        static int LeerEnteroPositivo(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                string entrada = (Console.ReadLine() ?? "").Trim();

                if (int.TryParse(entrada, out int valor) && valor > 0)
                    return valor;

                Console.WriteLine("Debes ingresar un entero positivo.");
            }
        }
    }
}
