using HerenciaPolimorfismoPractica;

namespace HerenciaPolimorfismoPracticaTests
{
    public class CuentaBancariaTests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void Depositar_cantidad_RetornaSaldoActualizado()
        {
            //Arrange
            var cuenta = new CuentaBancaria("Juan Perez", "123456789", 1000);
            var esperado = 1500;
            //Act
            cuenta.Depositar(500);
            //Assert
            Assert.That(cuenta.Saldo, Is.EqualTo(esperado));
        }
        [Test]
        public void Depositar_cantidadNegativa_RetornaMismoSaldo()
        {
            //Arrange
            var cuenta = new CuentaBancaria("Juan Perez", "123456789", 1000);
            var esperado = 1000;
            //Act
            cuenta.Depositar(-500);
            //Assert
            Assert.That(cuenta.Saldo, Is.EqualTo(esperado));
        }
        [Test]
        public void Retirar_cantidad_RetornaSaldoActualizado()
        {
            //Arrange
            var cuenta = new CuentaBancaria("Juan Perez", "123456789", 1000);
            var esperado = 500;
            var esperado2 = true;
            //Act
            var resultado = cuenta.Retirar(500);
            //Assert
            Assert.That(cuenta.Saldo, Is.EqualTo(esperado));
            Assert.That(resultado, Is.EqualTo(esperado2));
        }
        [Test]
        public void Retirar_cantidadNegativa_RetornaMismoSaldo()
        {
            //Arrange
            var cuenta = new CuentaBancaria("Juan Perez", "123456789", 1000);
            var esperado = 1000;
            var esperado2 = false;
            //Act
            var resultado = cuenta.Retirar(-500);
            //Assert
            Assert.That(cuenta.Saldo, Is.EqualTo(esperado));
            Assert.That(resultado, Is.EqualTo(esperado2));
        }
        [Test]
        public void Retirar_cantidadMayorAlSaldo_RetornaMismoSaldo()
        {
            //Arrange
            var cuenta = new CuentaBancaria("Juan Perez", "123456789", 1000);
            var esperado = 1000;
            var esperado2 = false;
            //Act
            var resultado = cuenta.Retirar(1500);
            //Assert
            Assert.That(cuenta.Saldo, Is.EqualTo(esperado));
            Assert.That(resultado, Is.EqualTo(esperado2));
        }
        [Test]
        public void RetirarCajeroExterior_cantidad_RetornaSaldoActualizado()
        {
            //Arrange
            var cuenta = new CuentaBancaria("Juan Perez", "123456789", 1000);
            var esperado = 465;
            var esperado2 = true;
            //Act
            var resultado = cuenta.RetirarCajeroExterior(500);
            //Assert
            Assert.That(cuenta.Saldo, Is.EqualTo(esperado));
            Assert.That(resultado, Is.EqualTo(esperado2));
        }
        [Test]
        public void RetirarCajeroExterior_cantidadTotal_RetornaSaldoActualizado()
        {
            //Arrange
            var cuenta = new CuentaBancaria("Juan Perez", "123456789", 1070);
            var esperado = 0;
            var esperado2 = true;
            //Act
            var resultado = cuenta.RetirarCajeroExterior(1000);
            //Assert
            Assert.That(cuenta.Saldo, Is.EqualTo(esperado));
            Assert.That(resultado, Is.EqualTo(esperado2));
        }
        [Test]
        public void RetirarCajeroExterior_cantidadNegativa_RetornaMismoSaldo()
        {
            //Arrange
            var cuenta = new CuentaBancaria("Juan Perez", "123456789", 1000);
            var esperado = 1000;
            var esperado2 = false;
            //Act
            var resultado = cuenta.RetirarCajeroExterior(-500);
            //Assert
            Assert.That(cuenta.Saldo, Is.EqualTo(esperado));
            Assert.That(resultado, Is.EqualTo(esperado2));
        }
        [Test]
        public void RetirarCajeroExterior_cantidadMayorAlSaldo_RetornaMismoSaldo()
        {
            //Arrange
            var cuenta = new CuentaBancaria("Juan Perez", "123456789", 1000);
            var esperado = 1000;
            var esperado2 = false;
            //Act
            var resultado = cuenta.RetirarCajeroExterior(1500);
            //Assert
            Assert.That(cuenta.Saldo, Is.EqualTo(esperado));
            Assert.That(resultado, Is.EqualTo(esperado2));
        }
        [Test]
        public void RetirarCajeroExterior_cantidadIgualAlSaldo_RetornaMismoSaldo()
        {
            //Arrange
            var cuenta = new CuentaBancaria("Juan Perez", "123456789", 1000);
            var esperado = 1000;
            var esperado2 = false;
            //Act
            var resultado = cuenta.RetirarCajeroExterior(1000);
            //Assert
            Assert.That(cuenta.Saldo, Is.EqualTo(esperado));
            Assert.That(resultado, Is.EqualTo(esperado2));
        }
    }
}