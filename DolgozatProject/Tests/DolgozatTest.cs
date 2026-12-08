using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace DolgozatProject.Tests
{
    [TestFixture]
    internal class DolgozatTest
    {
        Dolgozat dol;
        [SetUp]
        public void SetUp()
        {
            dol = new Dolgozat();
        }

        [Test]
        public void ErvenyesPontFelvesz()
        {
            int uj_pont = 50;
            dol.PontFelvesz(uj_pont);
            Assert.That(() => dol.Pontok.Contains(uj_pont));
        }

        [Test]
        public void NemIrtTesztet()
        {
            int uj_pont = -1;
            dol.PontFelvesz(uj_pont);
            Assert.That(() => dol.Pontok.Contains(uj_pont));

        }

        [Test]
        public void HelytelenPontFelvesz()
        {
            int uj_pont = -123432;
            Assert.That(() => dol.PontFelvesz(uj_pont), Throws.TypeOf<ArgumentException>());

        }

        [Test]
        public void UresPontokLista()
        {
            Assert.That(() => dol.MindenkiMegirta(), Throws.TypeOf<InvalidOperationException>());
        }

        [Test]
        public void IgazMindenkiMegirta()
        {
            dol.PontFelvesz(50);
            dol.PontFelvesz(14);
            dol.PontFelvesz(84);
            dol.PontFelvesz(60);

            Assert.That(() => dol.MindenkiMegirta(), Is.True);
        }

        [Test]
        public void HamisMindenkiMegirta()
        {
            dol.PontFelvesz(50);
            dol.PontFelvesz(14);
            dol.PontFelvesz(84);
            dol.PontFelvesz(60);
            dol.PontFelvesz(-1);

            Assert.That(() => dol.MindenkiMegirta(), Is.False);
        }


        [Test]
        public void SenkiNemBukott()
        {
            dol.PontFelvesz(50);
            dol.PontFelvesz(74);
            dol.PontFelvesz(84);
            dol.PontFelvesz(60);

            Assert.That(() => dol.Bukas, Is.Zero);
        }

        [Test]
        public void VoltAkiBukott()
        {
            dol.PontFelvesz(25);
            dol.PontFelvesz(35);
            dol.PontFelvesz(65);
            dol.PontFelvesz(75);

            Assert.That(() => dol.Bukas, Is.EqualTo(2));
        }

        [Test]
        public void MindenkiBukott()
        {
            dol.PontFelvesz(49);
            dol.PontFelvesz(22);
            dol.PontFelvesz(34);
            dol.PontFelvesz(12);
            dol.PontFelvesz(40);
            dol.PontFelvesz(17);

            Assert.That(() => dol.Bukas, Is.EqualTo(dol.Pontok.Count));
        }

        [Test]
        public void UresListaBukas()
        {
            Assert.That(() => dol.Bukas, Throws.TypeOf<InvalidOperationException>());
        }

        [Test]
        public void NincsElegseges()
        {
            dol.PontFelvesz(49);
            dol.PontFelvesz(61);
            dol.PontFelvesz(20);
            dol.PontFelvesz(87);

            Assert.That(() => dol.Elegseges, Is.Zero);
        }

        [Test]
        public void VanElegseges()
        {
            dol.PontFelvesz(55);
            dol.PontFelvesz(20);
            dol.PontFelvesz(90);
            dol.PontFelvesz(10);

            Assert.That(() => dol.Elegseges, Is.EqualTo(1));
        }

        [Test]
        public void CsakElegseges()
        {
            dol.PontFelvesz(50);
            dol.PontFelvesz(53);
            dol.PontFelvesz(57);
            dol.PontFelvesz(60);

            Assert.That(() => dol.Elegseges, Is.EqualTo(dol.Pontok.Count));
        }

        [Test]
        public void UresListaElegseges()
        {
            Assert.That(() => dol.Elegseges, Throws.TypeOf<InvalidOperationException>());
        }

        [Test]
        public void NincsKozepes()
        {
            dol.PontFelvesz(49);
            dol.PontFelvesz(60);
            dol.PontFelvesz(71);
            dol.PontFelvesz(87);

            Assert.That(() => dol.Kozepes, Is.Zero);
        }

        [Test]
        public void VanKozepes()
        {
            dol.PontFelvesz(65);
            dol.PontFelvesz(20);
            dol.PontFelvesz(90);
            dol.PontFelvesz(10);

            Assert.That(() => dol.Kozepes, Is.EqualTo(1));
        }

        [Test]
        public void CsakKozepes()
        {
            dol.PontFelvesz(61);
            dol.PontFelvesz(63);
            dol.PontFelvesz(67);
            dol.PontFelvesz(70);

            Assert.That(() => dol.Kozepes, Is.EqualTo(dol.Pontok.Count));
        }

        [Test]
        public void UresListaKozepes()
        {
            Assert.That(() => dol.Kozepes, Throws.TypeOf<InvalidOperationException>());
        }

        [Test]
        public void NincsJo()
        {
            dol.PontFelvesz(49);
            dol.PontFelvesz(61);
            dol.PontFelvesz(20);
            dol.PontFelvesz(87);

            Assert.That(() => dol.Jo, Is.Zero);
        }

        [Test]
        public void VanJo()
        {
            dol.PontFelvesz(55);
            dol.PontFelvesz(75);
            dol.PontFelvesz(90);
            dol.PontFelvesz(10);

            Assert.That(() => dol.Jo, Is.EqualTo(1));
        }

        [Test]
        public void CsakJo()
        {
            dol.PontFelvesz(71);
            dol.PontFelvesz(73);
            dol.PontFelvesz(77);
            dol.PontFelvesz(80);

            Assert.That(() => dol.Jo, Is.EqualTo(dol.Pontok.Count));
        }

        [Test]
        public void UresListaJo()
        {
            Assert.That(() => dol.Jo, Throws.TypeOf<InvalidOperationException>());
        }

        [Test]
        public void NincsJeles()
        {
            dol.PontFelvesz(49);
            dol.PontFelvesz(61);
            dol.PontFelvesz(20);
            dol.PontFelvesz(80);

            Assert.That(() => dol.Jeles, Is.Zero);
        }

        [Test]
        public void VanJeles()
        {
            dol.PontFelvesz(55);
            dol.PontFelvesz(75);
            dol.PontFelvesz(90);
            dol.PontFelvesz(10);

            Assert.That(() => dol.Jeles, Is.EqualTo(1));
        }

        [Test]
        public void CsakJeles()
        {
            dol.PontFelvesz(81);
            dol.PontFelvesz(83);
            dol.PontFelvesz(87);
            dol.PontFelvesz(90);
            dol.PontFelvesz(100);

            Assert.That(() => dol.Jeles, Is.EqualTo(dol.Pontok.Count));
        }

        [Test]
        public void UresListaJeles()
        {
            Assert.That(() => dol.Jeles, Throws.TypeOf<InvalidOperationException>());
        }


        [Test]
        public void GyanusKivalokSzamaKisebbMintNulla()
        {
            Assert.That(() => dol.Gyanus(-132), Throws.TypeOf<ArgumentException>());
        }

        [Test]
        public void GyanusIgaz()
        {
            dol.PontFelvesz(81);
            dol.PontFelvesz(83);
            dol.PontFelvesz(87);
            dol.PontFelvesz(90);
            Assert.That(() => dol.Gyanus(3), Is.True);
        }

        [Test]
        public void GyanusHamis()
        {
            dol.PontFelvesz(81);
            dol.PontFelvesz(83);
            dol.PontFelvesz(87);
            dol.PontFelvesz(90);
            Assert.That(() => dol.Gyanus(5), Is.False);
        }


        [Test]
        public void ErvenytelenIgaz()
        {
            dol.PontFelvesz(-1);
            dol.PontFelvesz(-1);
            dol.PontFelvesz(30);
            dol.PontFelvesz(65);
            Assert.That(() => dol.Ervenytelen, Is.True);
        }

        [Test]
        public void ErvenytelenHamis()
        {
            dol.PontFelvesz(-1);
            dol.PontFelvesz(-1);
            dol.PontFelvesz(32);
            dol.PontFelvesz(56);
            dol.PontFelvesz(43);
            Assert.That(() => dol.Ervenytelen, Is.False);
        }

        [Test]
        public void ErvenytelenUresLista()
        {
            Assert.That(() => dol.Ervenytelen, Throws.TypeOf<InvalidOperationException>());
        }


    }
}
