namespace TableAndTaste.Web.Models;

public sealed record DashboardViewModel(
    string GreetingName,
    string ServiceDate,
    string ServiceNote,
    IReadOnlyList<StatCard> Stats,
    IReadOnlyList<RevenueBar> RevenueBars,
    IReadOnlyList<ReservationRow> Reservations,
    IReadOnlyList<PopularDish> PopularDishes,
    IReadOnlyList<FloorZone> FloorZones,
    IReadOnlyList<ActivityItem> Activity,
    IReadOnlyList<QuickAction> QuickActions);

public sealed record StatCard(
    string Label,
    string Value,
    string Note,
    string Trend,
    string Icon,
    bool IsDown = false);

public sealed record RevenueBar(
    string Day,
    string Revenue,
    int CurrentPercent,
    int PreviousPercent);

public sealed record ReservationRow(
    string Guest,
    string Initials,
    int PartySize,
    string Time,
    string Table,
    string Note,
    string Status,
    string StatusClass);

public sealed record PopularDish(
    string Name,
    string Category,
    int Orders,
    string Revenue,
    string Image);

public sealed record FloorZone(
    string Name,
    int Occupied,
    int Total,
    string Tone);

public sealed record ActivityItem(
    string Icon,
    string Text,
    string Time);

public sealed record QuickAction(
    string Label,
    string Icon,
    string Url);
