using NUnit.Framework;
using CajeroLitePOO;

namespace TestProject
{
    public class TestsCuenta
    {
        private Cuenta cuenta;

        [SetUp]
        public void Setup()
        {
            cuenta = new Cuenta();

        }

        [Test]
        public void Depositar_MontoValido_RetornaMensajeExitoso()
        {
            string resultado = cuenta.Depositar(1000);

            Assert.That(resultado, Is.EqualTo("Se pudo hacer el deposito."));
        }


        [Test]
        public void Depositar_MontoMayorAlValido_RetornaMensajeError()
        {
            string resultado = cuenta.Depositar(25000000);

            Assert.That(resultado, Is.EqualTo("El monto es superior al maximo para depositar, debe ser menor o igual a 2'500.000"));
        }

        [Test]
        public void Depositar_MontoNegativo_RetornaMensajeError()
        {
            string resultado = cuenta.Depositar(-123);

            Assert.That(resultado, Is.EqualTo("El monto no es suficiente para depositar"));
        }

        // Test para Retirar

        [Test]
        public void Retirar_MontoNegativo_RetornaMensajeError()
        {
            string resultado = cuenta.Retirar(-123);

            Assert.That(resultado, Is.EqualTo("El monto a retirar es invalido o superior al saldo actual de su cuenta"));
        }


    }
}
