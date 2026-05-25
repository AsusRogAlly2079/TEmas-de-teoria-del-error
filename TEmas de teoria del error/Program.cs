using System;
using System.Globalization;

namespace MetodosNumericos
{
    internal class Program
    {
        // ================================================================
        // UTILIDAD: Evaluador Matematico Propio (Sin DLLs externas)
        // ================================================================
        static double Evaluar(string expresion, double valorX)
        {
            try
            {
                AnalizadorMatematico analizador = new AnalizadorMatematico(expresion, valorX);
                return analizador.Procesar();
            }
            catch
            {
                Console.WriteLine($"\n[Error de sintaxis en la expresion: {expresion}]");
                return double.NaN;
            }
        }

        static string LeerExpresion(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                string entrada = (Console.ReadLine() ?? "").Trim().ToLower();
                if (!string.IsNullOrEmpty(entrada)) return entrada;
                Console.WriteLine("La expresion no puede estar vacia.");
            }
        }

        static double LeerDouble(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                string entrada = (Console.ReadLine() ?? "").Trim();
                if (double.TryParse(entrada, NumberStyles.Float, CultureInfo.InvariantCulture, out double valor)) return valor;
                if (double.TryParse(entrada, NumberStyles.Float, CultureInfo.CurrentCulture, out valor)) return valor;
                Console.WriteLine("Valor invalido. Intenta de nuevo.");
            }
        }

        static int LeerEnteroPositivo(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                string entrada = (Console.ReadLine() ?? "").Trim();
                if (int.TryParse(entrada, out int valor) && valor > 0) return valor;
                Console.WriteLine("Debes ingresar un entero positivo.");
            }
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
        static int LeerEnteroMayorIgualDos(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                string entrada = (Console.ReadLine() ?? "").Trim();

                if (int.TryParse(entrada, out int valor) && valor >= 2)
                    return valor;

                Console.WriteLine("Debes ingresar un entero mayor o igual a 2.");
            }
        }

        static double[] LeerVector(int n, string nombre)
        {
            double[] v = new double[n];
            Console.WriteLine($"\nIngrese los valores del vector {nombre}:");
            for (int i = 0; i < n; i++)
                v[i] = LeerDouble($"{nombre}[{i + 1}]: ");
            return v;
        }

        static double[,] LeerMatriz(int n)
        {
            double[,] A = new double[n, n];
            Console.WriteLine("\nIngrese los coeficientes de la matriz A:");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    A[i, j] = LeerDouble($"A[{i + 1},{j + 1}]: ");
                }
            }
            return A;
        }

        static bool EsDiagonalDominante(double[,] A)
        {
            int n = A.GetLength(0);

            for (int i = 0; i < n; i++)
            {
                double suma = 0;
                for (int j = 0; j < n; j++)
                {
                    if (i != j) suma += Math.Abs(A[i, j]);
                }

                if (Math.Abs(A[i, i]) < suma)
                    return false;
            }

            return true;
        }

        static void ImprimirVector(double[] x)
        {
            for (int i = 0; i < x.Length; i++)
                Console.WriteLine($"x{i + 1} = {x[i]:F10}");
        }

        // ================================================================
        // MAIN
        // ================================================================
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
                Console.WriteLine("6. Jacobi");
                Console.WriteLine("7. Gauss-Seidel");
                Console.WriteLine("0. Salir");
                Console.WriteLine();
                Console.Write("Elige una opcion: ");
                string opcion = (Console.ReadLine() ?? "").Trim();

                switch (opcion)
                {
                    case "1": MetodoBiseccion(); break;
                    case "2": MetodoNewtonRaphson(); break;
                    case "3": MetodoPuntoFijo(); break;
                    case "4": MetodoFalsaPosicion(); break;
                    case "5": MetodoSecante(); break;
                    case "6": MetodoJacobi(); break;
                    case "7": MetodoGaussSeidel(); break;
                    case "0": salir = true; continue;
                    default:
                        Console.WriteLine("Opcion invalida.");
                        break;
                }

                Console.WriteLine();
                Console.WriteLine("Presiona ENTER para volver al menu...");
                Console.ReadLine();
            }
        }

        // ================================================================
        // METODOS NUMERICOS
        // ================================================================
        static void MetodoGaussSeidel()
        {
            Console.Clear();
            Console.WriteLine("===== METODO DE GAUSS-SEIDEL =====");

            int n = LeerEnteroMayorIgualDos("Ingrese el numero de ecuaciones: ");
            double[,] A = LeerMatriz(n);
            double[] b = LeerVector(n, "b");
            double[] x = LeerVector(n, "x0");
            double tolerancia = LeerDouble("Ingrese tolerancia: ");
            int maxIter = LeerEnteroPositivo("Ingrese maximo de iteraciones: ");

            if (!EsDiagonalDominante(A))
            {
                Console.WriteLine("\nADVERTENCIA: la matriz no es diagonal dominante; el metodo podria no converger.");
            }

            for (int i = 0; i < n; i++)
            {
                if (Math.Abs(A[i, i]) < 1e-14)
                {
                    Console.WriteLine($"\nERROR: A[{i + 1},{i + 1}] = 0. No se puede dividir por cero.");
                    return;
                }
            }

            Console.WriteLine();
            bool convergio = false;

            for (int iter = 1; iter <= maxIter; iter++)
            {
                double errorMax = 0;

                for (int i = 0; i < n; i++)
                {
                    double suma = 0;
                    for (int j = 0; j < n; j++)
                    {
                        if (i != j) suma += A[i, j] * x[j];
                    }

                    double anterior = x[i];
                    x[i] = (b[i] - suma) / A[i, i];

                    double err = Math.Abs(x[i] - anterior);
                    if (err > errorMax) errorMax = err;
                }

                Console.Write($"Iter {iter}: ");
                for (int i = 0; i < n; i++)
                    Console.Write($"x{i + 1}={x[i]:F6}  ");
                Console.WriteLine($"Error={errorMax:F10}");

                if (errorMax < tolerancia)
                {
                    convergio = true;
                    break;
                }
            }

            Console.WriteLine();
            if (convergio)
                Console.WriteLine("Convergio correctamente.");
            else
                Console.WriteLine("No convergio en el numero maximo de iteraciones.");

            ImprimirVector(x);
        }
        static void MetodoJacobi()
        {
            Console.Clear();
            Console.WriteLine("===== METODO DE JACOBI =====");

            int n = LeerEnteroMayorIgualDos("Ingrese el numero de ecuaciones: ");
            double[,] A = LeerMatriz(n);
            double[] b = LeerVector(n, "b");
            double[] x = LeerVector(n, "x0");
            double tolerancia = LeerDouble("Ingrese tolerancia: ");
            int maxIter = LeerEnteroPositivo("Ingrese maximo de iteraciones: ");

            if (!EsDiagonalDominante(A))
            {
                Console.WriteLine("\nADVERTENCIA: la matriz no es diagonal dominante; el metodo podria no converger.");
            }

            for (int i = 0; i < n; i++)
            {
                if (Math.Abs(A[i, i]) < 1e-14)
                {
                    Console.WriteLine($"\nERROR: A[{i + 1},{i + 1}] = 0. No se puede dividir por cero.");
                    return;
                }
            }

            Console.WriteLine();
            double[] xNuevo = new double[n];
            bool convergio = false;

            for (int iter = 1; iter <= maxIter; iter++)
            {
                for (int i = 0; i < n; i++)
                {
                    double suma = 0;
                    for (int j = 0; j < n; j++)
                    {
                        if (i != j) suma += A[i, j] * x[j];
                    }

                    xNuevo[i] = (b[i] - suma) / A[i, i];
                }

                double errorMax = 0;
                Console.Write($"Iter {iter}: ");
                for (int i = 0; i < n; i++)
                {
                    double err = Math.Abs(xNuevo[i] - x[i]);
                    if (err > errorMax) errorMax = err;

                    Console.Write($"x{i + 1}={xNuevo[i]:F6}  ");
                }
                Console.WriteLine($"Error={errorMax:F10}");

                if (errorMax < tolerancia)
                {
                    convergio = true;
                    x = (double[])xNuevo.Clone();
                    break;
                }

                x = (double[])xNuevo.Clone();
            }

            Console.WriteLine();
            if (convergio)
                Console.WriteLine("Convergio correctamente.");
            else
                Console.WriteLine("No convergio en el numero maximo de iteraciones.");

            ImprimirVector(x);
        }
        static void MetodoBiseccion()
        {
            Console.Clear();
            Console.WriteLine("===== METODO DE BISECCION =====");
            Console.WriteLine("Ejemplos: x^2 - 4  |  sqrt(x+2) - x  |  cos(x) - x");
            Console.WriteLine("Nota: Usa siempre el asterisco para multiplicar, ej: 2*x\n");

            string exprF = LeerExpresion("Ingrese f(x): ");
            double a = LeerDouble("Ingrese a: ");
            double b = LeerDouble("Ingrese b: ");
            double tolerancia = LeerDouble("Ingrese tolerancia: ");
            int maxIter = LeerEnteroPositivo("Ingrese maximo de iteraciones: ");

            double fa = Evaluar(exprF, a);
            double fb = Evaluar(exprF, b);

            if (double.IsNaN(fa) || double.IsNaN(fb)) return;

            if (fa * fb >= 0)
            {
                Console.WriteLine("\nERROR: f(a) y f(b) deben tener signos opuestos.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("{0,-5}{1,-15}{2,-15}{3,-15}{4,-15}{5,-15}", "Iter", "a", "b", "c", "f(c)", "Error");

            double c = 0, fc = 0;
            bool convergio = false;

            for (int i = 1; i <= maxIter; i++)
            {
                c = (a + b) / 2.0;
                fc = Evaluar(exprF, c);
                double error = Math.Abs(b - a) / 2.0;

                Console.WriteLine("{0,-5}{1,-15:F8}{2,-15:F8}{3,-15:F8}{4,-15:F8}{5,-15:F8}", i, a, b, c, fc, error);

                if (Math.Abs(fc) < tolerancia || error < tolerancia) { convergio = true; break; }

                if (fa * fc < 0) { b = c; fb = fc; }
                else { a = c; fa = fc; }
            }
            MostrarResultado(convergio, c, fc);
        }

        static void MetodoNewtonRaphson()
        {
            Console.Clear();
            Console.WriteLine("===== METODO DE NEWTON-RAPHSON =====\n");

            string exprF = LeerExpresion("Ingrese f(x)         : ");
            string exprDF = LeerExpresion("Ingrese f'(x)        : ");
            double x0 = LeerDouble("Ingrese x0: ");
            double tolerancia = LeerDouble("Ingrese tolerancia: ");
            int maxIter = LeerEnteroPositivo("Ingrese maximo de iteraciones: ");

            Console.WriteLine();
            Console.WriteLine("{0,-5}{1,-15}{2,-15}{3,-15}{4,-15}", "Iter", "x0", "x1", "f(x1)", "Error");

            double x1 = x0, fx1 = Evaluar(exprF, x0);
            bool convergio = false;

            for (int i = 1; i <= maxIter; i++)
            {
                double dfx0 = Evaluar(exprDF, x0);
                if (Math.Abs(dfx0) < 1e-14)
                {
                    Console.WriteLine("\nERROR: la derivada es cero. El metodo no puede continuar.");
                    return;
                }

                x1 = x0 - Evaluar(exprF, x0) / dfx0;
                fx1 = Evaluar(exprF, x1);
                double error = Math.Abs(x1 - x0);

                Console.WriteLine("{0,-5}{1,-15:F8}{2,-15:F8}{3,-15:F8}{4,-15:F8}", i, x0, x1, fx1, error);

                if (Math.Abs(fx1) < tolerancia || error < tolerancia) { convergio = true; break; }
                x0 = x1;
            }
            MostrarResultado(convergio, x1, fx1);
        }

        static void MetodoPuntoFijo()
        {
            Console.Clear();
            Console.WriteLine("===== METODO DE PUNTO FIJO =====\n");

            string exprF = LeerExpresion("Ingrese f(x)         : ");
            string exprG = LeerExpresion("Ingrese g(x)         : ");
            double x0 = LeerDouble("Ingrese x0: ");
            double tolerancia = LeerDouble("Ingrese tolerancia: ");
            int maxIter = LeerEnteroPositivo("Ingrese maximo de iteraciones: ");

            Console.WriteLine();
            Console.WriteLine("{0,-5}{1,-15}{2,-15}{3,-15}{4,-15}", "Iter", "x0", "x1", "f(x1)", "Error");

            double x1 = x0, fx1 = 0;
            bool convergio = false;

            for (int i = 1; i <= maxIter; i++)
            {
                x1 = Evaluar(exprG, x0);
                fx1 = Evaluar(exprF, x1);
                double error = Math.Abs(x1 - x0);

                Console.WriteLine("{0,-5}{1,-15:F8}{2,-15:F8}{3,-15:F8}{4,-15:F8}", i, x0, x1, fx1, error);

                if (Math.Abs(fx1) < tolerancia || error < tolerancia) { convergio = true; break; }
                x0 = x1;
            }
            MostrarResultado(convergio, x1, fx1);
        }

        static void MetodoFalsaPosicion()
        {
            Console.Clear();
            Console.WriteLine("===== METODO DE FALSA POSICION =====\n");

            string exprF = LeerExpresion("Ingrese f(x): ");
            double a = LeerDouble("Ingrese a: ");
            double b = LeerDouble("Ingrese b: ");
            double tolerancia = LeerDouble("Ingrese tolerancia: ");
            int maxIter = LeerEnteroPositivo("Ingrese maximo de iteraciones: ");

            double fa = Evaluar(exprF, a);
            double fb = Evaluar(exprF, b);

            if (fa * fb >= 0)
            {
                Console.WriteLine("\nERROR: f(a) y f(b) deben tener signos opuestos.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("{0,-5}{1,-15}{2,-15}{3,-15}{4,-15}{5,-15}", "Iter", "a", "b", "c", "f(c)", "Error");

            double c = 0, fc = 0;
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
                fc = Evaluar(exprF, c);
                double error = Math.Abs(b - a);

                Console.WriteLine("{0,-5}{1,-15:F8}{2,-15:F8}{3,-15:F8}{4,-15:F8}{5,-15:F8}", i, a, b, c, fc, error);

                if (Math.Abs(fc) < tolerancia || error < tolerancia) { convergio = true; break; }

                if (fa * fc < 0) { b = c; fb = fc; }
                else { a = c; fa = fc; }
            }
            MostrarResultado(convergio, c, fc);
        }

        static void MetodoSecante()
        {
            Console.Clear();
            Console.WriteLine("===== METODO DE LA SECANTE =====\n");

            string exprF = LeerExpresion("Ingrese f(x): ");
            double x0 = LeerDouble("Ingrese x0: ");
            double x1 = LeerDouble("Ingrese x1: ");
            double tolerancia = LeerDouble("Ingrese tolerancia: ");
            int maxIter = LeerEnteroPositivo("Ingrese maximo de iteraciones: ");

            Console.WriteLine();
            Console.WriteLine("{0,-5}{1,-15}{2,-15}{3,-15}{4,-15}", "Iter", "x0", "x1", "x2", "Error");

            double fx0 = Evaluar(exprF, x0);
            double fx1 = Evaluar(exprF, x1);
            double x2 = x1, fx2 = fx1;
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
                fx2 = Evaluar(exprF, x2);
                double error = Math.Abs(x2 - x1);

                Console.WriteLine("{0,-5}{1,-15:F8}{2,-15:F8}{3,-15:F8}{4,-15:F8}", i, x0, x1, x2, error);

                if (Math.Abs(fx2) < tolerancia || error < tolerancia) { convergio = true; break; }

                x0 = x1; fx0 = fx1;
                x1 = x2; fx1 = fx2;
            }
            MostrarResultado(convergio, x2, fx2);
        }
    }

    // ================================================================
    // MOTOR MATEMATICO INT(Sin librerias externas)
    // Soporta: +, -, *, /, ^, sqrt, sin, cos, tan, exp, ln, log
    // ================================================================
    class AnalizadorMatematico
    {
        int pos = 0;
        string str;
        double xVal;

        public AnalizadorMatematico(string expresion, double x)
        {
            str = expresion.Replace(" ", "").ToLower();
            xVal = x;
        }

        public double Procesar() { return ParseAddSub(); }

        double ParseAddSub()
        {
            double val = ParseMulDiv();
            while (pos < str.Length)
            {
                if (str[pos] == '+') { pos++; val += ParseMulDiv(); }
                else if (str[pos] == '-') { pos++; val -= ParseMulDiv(); }
                else break;
            }
            return val;
        }

        double ParseMulDiv()
        {
            double val = ParseUnary();
            while (pos < str.Length)
            {
                if (str[pos] == '*') { pos++; val *= ParseUnary(); }
                else if (str[pos] == '/') { pos++; val /= ParseUnary(); }
                else break;
            }
            return val;
        }

        double ParseUnary()
        {
            if (pos >= str.Length) return 0;
            if (str[pos] == '+') { pos++; return ParseUnary(); }
            if (str[pos] == '-') { pos++; return -ParseUnary(); }
            return ParsePow();
        }

        double ParsePow()
        {
            double val = ParseFactor();
            while (pos < str.Length && str[pos] == '^')
            {
                pos++;
                val = Math.Pow(val, ParseUnary());
            }
            return val;
        }

        double ParseFactor()
        {
            if (pos >= str.Length) return 0;

            if (str[pos] == '(')
            {
                pos++;
                double val = ParseAddSub();
                if (pos < str.Length && str[pos] == ')') pos++;
                return val;
            }

            if (str[pos] == 'x') { pos++; return xVal; }
            if (str[pos] == 'e') { pos++; return Math.E; }
            if (Match("pi")) return Math.PI;

            if (Match("sqrt")) return Math.Sqrt(ParseFactor());
            if (Match("sin")) return Math.Sin(ParseFactor());
            if (Match("cos")) return Math.Cos(ParseFactor());
            if (Match("tan")) return Math.Tan(ParseFactor());
            if (Match("exp")) return Math.Exp(ParseFactor());
            if (Match("ln")) return Math.Log(ParseFactor());
            if (Match("log")) return Math.Log10(ParseFactor());

            int start = pos;
            while (pos < str.Length && (char.IsDigit(str[pos]) || str[pos] == '.' || str[pos] == ',')) pos++;
            if (start < pos)
            {
                string numStr = str.Substring(start, pos - start).Replace(',', '.');
                return double.Parse(numStr, CultureInfo.InvariantCulture);
            }
            return 0;
        }

        bool Match(string s)
        {
            if (pos + s.Length <= str.Length && str.Substring(pos, s.Length) == s)
            {
                pos += s.Length;
                return true;
            }
            return false;
        }
    }
}