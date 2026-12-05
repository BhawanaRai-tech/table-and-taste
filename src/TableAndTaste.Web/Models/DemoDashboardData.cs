namespace TableAndTaste.Web.Models;

public static class DemoDashboardData
{
    public static DashboardViewModel Create()
    {
        return new DashboardViewModel(
            GreetingName: "Aarati",
            ServiceDate: "Thursday, 3 December",
            ServiceNote: "Lunch and dinner service · 10:00 am – 9:00 pm · Birtamode, Jhapa",
            Stats:
            [
                new StatCard("Today's revenue", "Rs. 84,200", "+12.4% vs last Thursday", "12.4%", "currency-rupee"),
                new StatCard("Covers booked", "186", "+8.1% vs last week", "8.1%", "users"),
                new StatCard("Average bill", "Rs. 452", "+3.6% vs last week", "3.6%", "receipt"),
                new StatCard("Table occupancy", "82%", "18 of 22 tables seated", "4.2%", "armchair", IsDown: true)
            ],
            RevenueBars:
            [
                new RevenueBar("Sun", "Rs. 58k", 58, 50),
                new RevenueBar("Mon", "Rs. 64k", 64, 56),
                new RevenueBar("Tue", "Rs. 71k", 71, 61),
                new RevenueBar("Wed", "Rs. 84k", 84, 74),
                new RevenueBar("Thu", "Rs. 96k", 96, 88),
                new RevenueBar("Fri", "Rs. 101k", 100, 92),
                new RevenueBar("Sat", "Rs. 72k", 72, 68)
            ],
            Reservations:
            [
                new ReservationRow("Suman Rai", "SR", 2, "6:00 PM", "Table 4", "Window seat · anniversary", "Confirmed", "is-confirmed"),
                new ReservationRow("Binita Karki", "BK", 4, "6:15 PM", "Table 9", "No chilli, please", "Seated", "is-seated"),
                new ReservationRow("Prakash Shah", "PS", 6, "7:00 PM", "Table 12", "Birthday · cake at 8", "Confirmed", "is-confirmed"),
                new ReservationRow("Ramesh Gurung", "RG", 2, "7:15 PM", "Counter 2", "Walk-in", "Seated", "is-seated"),
                new ReservationRow("Anita Thapa", "AT", 3, "7:45 PM", "Table 7", "High chair requested", "Pending", string.Empty),
                new ReservationRow("Dipesh Limbu", "DL", 8, "8:00 PM", "Family cabin", "Thakali set for group", "Confirmed", "is-confirmed")
            ],
            PopularDishes:
            [
                new PopularDish("Steamed chicken momo", "Momo", 42, "Rs. 9,240", "dish-momo.jpg"),
                new PopularDish("Thakali khana set", "Thali", 38, "Rs. 20,900", "dish-thakali.jpg"),
                new PopularDish("Chicken chowmein", "Noodles", 26, "Rs. 7,280", "dish-chowmein.jpg")
            ],
            FloorZones:
            [
                new FloorZone("Main hall", 12, 14, "is-busy"),
                new FloorZone("Family cabins", 5, 8, "is-good"),
                new FloorZone("Counter seating", 7, 10, "is-open"),
                new FloorZone("Outdoor seating", 2, 6, "is-good")
            ],
            Activity:
            [
                new ActivityItem("users", "Aarati marked Table 9 as seated.", "2 min ago"),
                new ActivityItem("calendar-plus", "Suman Rai booked a table for 2.", "8 min ago"),
                new ActivityItem("credit-card", "Rs. 1,860 closed on Table 4.", "14 min ago"),
                new ActivityItem("chef-hat", "Kitchen marked Chicken chowmein as sold out.", "22 min ago"),
                new ActivityItem("armchair", "Family cabin set for 8 at 8:00 PM.", "35 min ago")
            ],
            QuickActions:
            [
                new QuickAction("New reservation", "calendar-plus", "#"),
                new QuickAction("Add walk-in", "user-plus", "#"),
                new QuickAction("Send floor note", "message-circle", "#"),
                new QuickAction("View reports", "chart-bar", "#")
            ]);
    }
}
