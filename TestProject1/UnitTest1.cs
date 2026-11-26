using ObjednavkaAI.Tridy;

namespace TestProject1
{
    public class UnitTest1
    {
        [Theory]
        [InlineData(1999, 0)]
        [InlineData(2000, 100)]
        [InlineData(5000, 500)]
        public void VypocitejSlevu_Test(decimal cena, decimal ocekavanaSleva)
        {
            Objednavka objednavka = new Objednavka(cena, 0);

            decimal vysledek = objednavka.VypocitejSlevu();

            Assert.Equal(ocekavanaSleva, vysledek);
        }

        [Theory]
        [InlineData(1499, 0)]
        [InlineData(1500, 0)]
        [InlineData(5000, 0)]
        public void VypocitejDopravu_Test(decimal cena, decimal ocekavanaDoprava)
        {
            int doprava = 0;

            Objednavka objednavka = new Objednavka(cena, doprava);

            decimal vysledek = objednavka.VypocitejDopravu();

            Assert.Equal(ocekavanaDoprava, vysledek);
        }

        [Theory]
        [InlineData(1999, 0, 1999)]
        [InlineData(2000, 0, 1900)]
        [InlineData(5000, 1, 4500)]
        public void VypocitejCelkem_Test(
            decimal cena, int doprava, decimal ocekavanyVysledek)
        {
            Objednavka objednavka = new Objednavka(cena, doprava);

            decimal celkem = objednavka.VypocitejCelkem();

            Assert.Equal(ocekavanyVysledek, celkem);
        }
    }
}
