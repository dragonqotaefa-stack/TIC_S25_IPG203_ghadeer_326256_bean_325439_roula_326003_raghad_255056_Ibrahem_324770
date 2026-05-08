using System;

namespace ConsoleApp.Utilities
{
    public static class ValidationUtils
    {
        public static bool ValidateName(string name)
        {
            return !string.IsNullOrWhiteSpace(name);
        }
        public static bool ValidateFuelConsumption(double value)
        {
            return value > 0 && value < 100;
        }
        public static bool ValidateDistance(double value)
        {
            return value > 0 && value < 10000;
        }
    }
}
