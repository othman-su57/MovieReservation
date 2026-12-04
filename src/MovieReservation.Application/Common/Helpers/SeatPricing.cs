namespace MovieReservation.Application.Common.Helpers;

internal static class SeatPricing
{
  public static decimal CalculatePrice(decimal basePrice, decimal priceMultiplier) =>
      Math.Round(basePrice * priceMultiplier, 2, MidpointRounding.AwayFromZero);
}
