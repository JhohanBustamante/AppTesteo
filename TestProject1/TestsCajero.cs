using NUnit.Framework;
using CajeroLitePOO;

namespace TestProject
{
    public class TestsCajero
    {
        private Cajero cajero;

        [SetUp]
        public void Setup()
        {
            cajero = new Cajero();

        }


        // Test para ExistenciaNombre

        [Test]
        public void ExistenciaNombre_CuandoNoExiste_RetornaTrue()
        {
            bool resultado = cajero.ExistenciaNombre("Jhohan");

            Assert.That(resultado, Is.True);
        }

        [Test]
        public void ExistenciaNombre_CuandoExiste_RetornaFalse()
        {
            cajero.GuardarUsuario(new Usuario("Jhohan", "1234"));
            bool resultado = cajero.ExistenciaNombre("Jhohan");

            Assert.That(resultado, Is.False);
        }

        [Test]
        public void ExistenciaNombre_CuandoEsNull_LanzaException()
        {
            Assert.Throws<ArgumentException>(() =>
                cajero.ExistenciaNombre(null));
        }

        [Test]
        public void ExistenciaNombre_CuandoEsVacio_LanzaException()
        {
            Assert.Throws<ArgumentException>(() =>
                cajero.ExistenciaNombre(""));
        }

        // Test para ExistenciaUsuario

        [Test]
        public void ExistenciaUsuario_CuandoExiste_RetornaFalse()
        {
            cajero.GuardarUsuario(new Usuario("Jhohan", "1234"));
            bool resultado = cajero.ExistenciaUsuario("Jhohan", "1234");

            Assert.That(resultado, Is.False);
        }

        [Test]
        public void ExistenciaUsuario_CuandoNoExiste_RetornaTrue()
        {
            bool resultado = cajero.ExistenciaUsuario("Jhohan", "1234");

            Assert.That(resultado, Is.True);
        }
    }
}