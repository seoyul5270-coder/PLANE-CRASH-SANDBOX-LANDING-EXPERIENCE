using System;
using System.Collections.Generic;

namespace PlaneCrashSandbox
{
    public enum AircraftRating { SX, X, S, A, B, C, D, E, F, Z }

    [Serializable]
    public class AircraftEntry
    {
        public string displayName;
        public AircraftRating rating;

        public AircraftEntry(string name, AircraftRating tier)
        {
            displayName = name;
            rating = tier;
        }
    }

    public static class AircraftDatabase
    {
        // Ratings are fictional game categories, not real-world safety ratings.
        public static readonly List<AircraftEntry> All = new List<AircraftEntry>
        {
            new AircraftEntry("TU144", AircraftRating.SX),
            new AircraftEntry("777", AircraftRating.SX),
            new AircraftEntry("767", AircraftRating.SX),
            new AircraftEntry("757", AircraftRating.SX),
            new AircraftEntry("747", AircraftRating.SX),

            new AircraftEntry("737 NG", AircraftRating.X),
            new AircraftEntry("727", AircraftRating.X),
            new AircraftEntry("L-1011", AircraftRating.X),
            new AircraftEntry("A320 Family", AircraftRating.X),
            new AircraftEntry("A32N Family", AircraftRating.X),

            new AircraftEntry("SAAB 340", AircraftRating.S),
            new AircraftEntry("SAAB 2000", AircraftRating.S),

            new AircraftEntry("737 Classic", AircraftRating.A),
            new AircraftEntry("787", AircraftRating.A),
            new AircraftEntry("A350", AircraftRating.A),
            new AircraftEntry("A340", AircraftRating.A),
            new AircraftEntry("A330", AircraftRating.A),
            new AircraftEntry("A380", AircraftRating.A),

            new AircraftEntry("A310", AircraftRating.B),
            new AircraftEntry("A300", AircraftRating.B),
            new AircraftEntry("A220", AircraftRating.B),

            new AircraftEntry("E-Jet Family", AircraftRating.C),

            new AircraftEntry("717", AircraftRating.D),
            new AircraftEntry("707", AircraftRating.D),
            new AircraftEntry("7J7", AircraftRating.D),
            new AircraftEntry("TU-204", AircraftRating.D),
            new AircraftEntry("IL-112", AircraftRating.D),
            new AircraftEntry("747SP", AircraftRating.D),

            new AircraftEntry("MD-11", AircraftRating.E),
            new AircraftEntry("B720", AircraftRating.E),
            new AircraftEntry("Cessna 172", AircraftRating.E),
            new AircraftEntry("ATR 42", AircraftRating.E),
            new AircraftEntry("ATR 72", AircraftRating.E),

            new AircraftEntry("DC-10", AircraftRating.F),
            new AircraftEntry("Q100-400", AircraftRating.F),
            new AircraftEntry("Concorde", AircraftRating.F),

            new AircraftEntry("DC-10 Classic", AircraftRating.Z),
            new AircraftEntry("737 MAX", AircraftRating.Z),
            new AircraftEntry("Dassault Rafale", AircraftRating.Z),
            new AircraftEntry("SR22", AircraftRating.Z),
            new AircraftEntry("C182", AircraftRating.Z)
        };
    }
}
