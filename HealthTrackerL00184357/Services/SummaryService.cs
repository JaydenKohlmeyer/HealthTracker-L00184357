using HealthTrackerL00184357.Models;

namespace HealthTrackerL00184357.Services;

public class SummaryService
{
    private readonly DatabaseService _database;

    public SummaryService(DatabaseService database)
    {
        _database = database;
    }

    public async Task<HealthSummary> GetSummaryAsync()
    {
        var activities = await _database.GetActivitiesAsync();
        var measurements = await _database.GetMeasurementsAsync();

        DateTime today = DateTime.Today;
        DateTime weekStart = today.AddDays(-(((int)today.DayOfWeek + 6) % 7)); // Monday

        double steps = measurements
            .Where(m => m.MeasurementType == MeasurementTypes.Steps && m.RecordedAt.Date == today)
            .Sum(m => m.Value);

        double water = measurements
            .Where(m => m.MeasurementType == MeasurementTypes.Water && m.RecordedAt.Date == today)
            .Sum(m => m.Value);

        var thisWeek = activities.Where(a => a.RecordedAt >= weekStart).ToList();

        double? latestWeight = measurements
            .FirstOrDefault(m => m.MeasurementType == MeasurementTypes.Weight)?.Value;

        return new HealthSummary(
            steps,
            water,
            thisWeek.Sum(a => a.DurationMinutes),
            thisWeek.Count,
            latestWeight);
    }

    public async Task<TrendData> GetTrendsAsync()
    {
        var activities = await _database.GetActivitiesAsync();
        var measurements = await _database.GetMeasurementsAsync();

        DateTime today = DateTime.Today;
        var days = Enumerable.Range(0, 7).Select(i => today.AddDays(i - 6)).ToList();

        double DailyTotal(string type, DateTime day) => measurements
            .Where(m => m.MeasurementType == type && m.RecordedAt.Date == day)
            .Sum(m => m.Value);

        var steps = days
            .Select(d => new ChartPoint(d.ToString("ddd"), DailyTotal(MeasurementTypes.Steps, d)))
            .ToList();

        var minutes = days
            .Select(d => new ChartPoint(
                d.ToString("ddd"),
                activities.Where(a => a.RecordedAt.Date == d).Sum(a => a.DurationMinutes)))
            .ToList();

        var weight = measurements
            .Where(m => m.MeasurementType == MeasurementTypes.Weight)
            .OrderBy(m => m.RecordedAt)
            .TakeLast(10)
            .Select(m => new ChartPoint(m.RecordedAt.ToString("dd/MM"), m.Value))
            .ToList();

        var recent = activities.Where(a => a.RecordedAt.Date >= days[0]).ToList();

        return new TrendData(
            recent.Sum(a => a.DurationMinutes),
            recent.Count,
            steps.Average(p => p.Value),
            days.Average(d => DailyTotal(MeasurementTypes.Water, d)),
            steps,
            minutes,
            weight);
    }
}