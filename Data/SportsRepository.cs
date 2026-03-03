using OlympicsFlags.Models;

namespace OlympicsFlags.Data
{
    public static class SportsRepository
    {
        public static List<CountrySport> All => new()
        {
            new CountrySport { Country="Canada", Game="Winter Olympics", Sport="Curling", Category="Indoor", FlagCode="ca" },
            new CountrySport { Country="Sweden", Game="Winter Olympics", Sport="Curling", Category="Indoor", FlagCode="se" },
            new CountrySport { Country="Great Britain", Game="Winter Olympics", Sport="Curling", Category="Indoor", FlagCode="gb" },
            new CountrySport { Country="Jamaica", Game="Winter Olympics", Sport="Bobsleigh", Category="Outdoor", FlagCode="jm" },
            new CountrySport { Country="Italy", Game="Winter Olympics", Sport="Bobsleigh", Category="Outdoor", FlagCode="it" },
            new CountrySport { Country="Japan", Game="Winter Olympics", Sport="Bobsleigh", Category="Outdoor", FlagCode="jp" },

            new CountrySport { Country="Germany", Game="Summer Olympics", Sport="Diving", Category="Indoor", FlagCode="de" },
            new CountrySport { Country="China", Game="Summer Olympics", Sport="Diving", Category="Indoor", FlagCode="cn" },
            new CountrySport { Country="Mexico", Game="Summer Olympics", Sport="Diving", Category="Indoor", FlagCode="mx" },
            new CountrySport { Country="Brazil", Game="Summer Olympics", Sport="Road Cycling", Category="Outdoor", FlagCode="br" },
            new CountrySport { Country="Netherlands", Game="Summer Olympics", Sport="Cycling", Category="Outdoor", FlagCode="nl" },
            new CountrySport { Country="USA", Game="Summer Olympics", Sport="Road Cycling", Category="Outdoor", FlagCode="us" },

            new CountrySport { Country="Thailand", Game="Paralympics", Sport="Archery", Category="Indoor", FlagCode="th" },
            new CountrySport { Country="Uruguay", Game="Paralympics", Sport="Archery", Category="Indoor", FlagCode="uy" },
            new CountrySport { Country="Ukraine", Game="Paralympics", Sport="Archery", Category="Indoor", FlagCode="ua" },
            new CountrySport { Country="Austria", Game="Paralympics", Sport="Canoe Sprint", Category="Outdoor", FlagCode="at" },
            new CountrySport { Country="Pakistan", Game="Paralympics", Sport="Canoe Sprint", Category="Outdoor", FlagCode="pk" },
            new CountrySport { Country="Zimbabwe", Game="Paralympics", Sport="Canoe Sprint", Category="Outdoor", FlagCode="zw" },

            new CountrySport { Country="France", Game="Youth Olympic Games", Sport="Breakdancing", Category="Indoor", FlagCode="fr" },
            new CountrySport { Country="Cyprus", Game="Youth Olympic Games", Sport="Breakdancing", Category="Indoor", FlagCode="cy" },
            new CountrySport { Country="Russia", Game="Youth Olympic Games", Sport="Breakdancing", Category="Indoor", FlagCode="ru" },
            new CountrySport { Country="Finland", Game="Youth Olympic Games", Sport="Skateboarding", Category="Outdoor", FlagCode="fi" },
            new CountrySport { Country="Slovakia", Game="Youth Olympic Games", Sport="Skateboarding", Category="Outdoor", FlagCode="sk" },
            new CountrySport { Country="Portugal", Game="Youth Olympic Games", Sport="Skateboarding", Category="Outdoor", FlagCode="pt" },
        };
    }
}