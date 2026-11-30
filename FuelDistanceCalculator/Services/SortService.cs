using FuelDistanceCalculator.Model;

namespace FuelDistanceCalculator.Services;

public static class SortService
{
    public static List<GasStation> SortStations(List<GasStation> stations, SortModeEnum sortMode)
    {
        return sortMode switch
        {
            SortModeEnum.fuelPrice => stations.OrderBy(gs => gs.FuelTypePrice).ThenBy(gs=>gs.Dist).ToList(),
            SortModeEnum.totalCost => stations.OrderBy(gs => gs.TotalCombinedCosts).ThenBy(gs=>gs.Dist).ToList(),
            SortModeEnum.distance => stations.OrderBy(gs => gs.Dist).ThenBy(gs=>gs.FuelTypePrice).ToList(),
            _ => stations
        };
    }
}