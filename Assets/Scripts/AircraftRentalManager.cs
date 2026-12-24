using System;
using UnityEngine;

namespace PlaneCrashSandbox
{
    public class AircraftRentalManager
    {
        public const int MaxRentalsPerDay = 2;
        public const double RentalDurationHours = 2.0;

        private const string RentalEndKey = "PCS_RENTAL_END_UTC";
        private const string RentalCountKey = "PCS_RENTAL_COUNT";
        private const string RentalDayKey = "PCS_RENTAL_DAY";

        public bool HasRental { get; private set; }
        public bool ReturnPending { get; private set; }
        public string RentedAircraft { get; private set; }

        private DateTime rentalEndUtc;
        private bool flightActive;

        public AircraftRentalManager()
        {
            string savedEnd = PlayerPrefs.GetString(RentalEndKey, "");
            if (DateTime.TryParse(savedEnd, null,
                System.Globalization.DateTimeStyles.RoundtripKind, out rentalEndUtc)
                && rentalEndUtc > DateTime.UtcNow)
            {
                HasRental = true;
                RentedAircraft = PlayerPrefs.GetString("PCS_RENTED_AIRCRAFT", "");
            }
            else
            {
                // If the app was closed after the rental expired, return it on next launch.
                ClearRental();
            }
        }

        public int RentalsUsedToday
        {
            get
            {
                ResetDailyCountIfNeeded();
                return PlayerPrefs.GetInt(RentalCountKey, 0);
            }
        }

        public bool TryRent(string aircraftName)
        {
            ResetDailyCountIfNeeded();

            if (HasRental || string.IsNullOrWhiteSpace(aircraftName)) return false;
            if (RentalsUsedToday >= MaxRentalsPerDay) return false;

            rentalEndUtc = DateTime.UtcNow.AddHours(RentalDurationHours);
            HasRental = true;
            ReturnPending = false;
            RentedAircraft = aircraftName;

            PlayerPrefs.SetString(RentalEndKey, rentalEndUtc.ToString("o"));
            PlayerPrefs.SetString("PCS_RENTED_AIRCRAFT", aircraftName);
            PlayerPrefs.SetInt(RentalCountKey, RentalsUsedToday + 1);
            PlayerPrefs.Save();
            return true;
        }

        // Call when a flight starts or ends.
        public void SetFlightActive(bool active)
        {
            flightActive = active;
            RefreshRentalState();
        }

        public void RefreshRentalState()
        {
            if (!HasRental || DateTime.UtcNow < rentalEndUtc) return;

            if (flightActive)
            {
                ReturnPending = true;
            }
            else
            {
                ClearRental();
            }
        }

        private void ResetDailyCountIfNeeded()
        {
            string today = DateTime.Now.ToString("yyyyMMdd");
            if (PlayerPrefs.GetString(RentalDayKey, "") != today)
            {
                PlayerPrefs.SetString(RentalDayKey, today);
                PlayerPrefs.SetInt(RentalCountKey, 0);
                PlayerPrefs.Save();
            }
        }

        private void ClearRental()
        {
            HasRental = false;
            ReturnPending = false;
            RentedAircraft = "";
            rentalEndUtc = DateTime.MinValue;
            PlayerPrefs.DeleteKey(RentalEndKey);
            PlayerPrefs.DeleteKey("PCS_RENTED_AIRCRAFT");
            PlayerPrefs.Save();
        }
    }
}
