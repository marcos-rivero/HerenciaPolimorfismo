namespace HerenciaPolimorfismoPractica
{
    public class CuentaBancariaPremium
    {
        public string Titular { get; set; }

        // Propiedad para el saldo
        public decimal Saldo { get; private set; } // private set para controlar la modificación del saldo desde fuera

        // Propiedad para el número de cuenta
        public string NumeroCuenta { get; } // solo lectura después de la inicialización

        // Constructor para inicializar la cuenta
        public CuentaBancariaPremium(string titular, string numeroCuenta, decimal saldoInicial = 0)
        {
            Titular = titular;
            NumeroCuenta = numeroCuenta;
            Saldo = saldoInicial;
        }

        // Método para depositar dinero
        public void Depositar(decimal cantidad)
        {
            if (cantidad > 0)
            {
                Saldo += cantidad;
                Console.WriteLine($"Depósito de {cantidad} realizado. Saldo actual: {Saldo}");
            }
            else
            {
                Console.WriteLine("La cantidad a depositar debe ser positiva.");
            }
        }

        // Método para retirar dinero
        public bool Retirar(decimal cantidad)
        {
            if (cantidad > 0 && Saldo >= cantidad)
            {
                Saldo -= cantidad;
                Console.WriteLine($"Retiro de {cantidad} realizado. Saldo actual: {Saldo}");
                return true;
            }
            else if (cantidad <= 0)
            {
                Console.WriteLine("La cantidad a retirar debe ser positiva.");
                return false;
            }
            else
            {
                Console.WriteLine("Saldo insuficiente para realizar el retiro.");
                return false;
            }
        }
        // Método para retirar dinero
        public bool RetirarCajeroExterior(decimal cantidad)
        {
            decimal comision = cantidad * 0.05m; // 5% de comisión
            if (cantidad > 0 && Saldo >= cantidad + comision)
            {
                Saldo -= cantidad + comision;
                Console.WriteLine($"Retiro de {cantidad} realizado. Saldo actual: {Saldo}");
                return true;
            }
            else if (cantidad <= 0)
            {
                Console.WriteLine("La cantidad a retirar debe ser positiva.");
                return false;
            }
            else
            {
                Console.WriteLine("Saldo insuficiente para realizar el retiro.");
                return false;
            }
        }

        public override string ToString()
        {
            return $"Cuenta: {NumeroCuenta}, Titular: {Titular}, Saldo: {Saldo}";
        }
    }
}
