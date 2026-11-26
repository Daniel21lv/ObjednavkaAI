using System;
using System.Collections.Generic;
using System.Text;

namespace ObjednavkaAI.Tridy
{
    public class Objednavka
    {
        public decimal CenaZbozi { get; set; }
        public int TypDopravy { get; set; }

        public Objednavka(decimal cenaZbozi, int typDopravy)
        {
            if (cenaZbozi < 0)
                throw new ArgumentOutOfRangeException(nameof(cenaZbozi), "Cena zboží nemůže být záporná.");

            CenaZbozi = cenaZbozi;
            TypDopravy = typDopravy;
        }

        public decimal VypocitejDopravu()
        {

            if (TypDopravy == 0)
            {
                if (CenaZbozi >= 1500)
                    return 0;

                return 99;
            }

            if (TypDopravy == 1)
                return 199;

            return 0;
        }
        public decimal VypocitejCelkem()
        {
            return (CenaZbozi - VypocitejSlevu()) + VypocitejDopravu();
        }

        public decimal VypocitejSlevu()
        {
            if (CenaZbozi > 2000 && CenaZbozi <= 5000)
                return CenaZbozi * 0.05m;

            if (CenaZbozi > 5000)
                return CenaZbozi * 0.10m;

            return 0;
        }

    }
}
