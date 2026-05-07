# Week View - Event Grouping Diagram
## Example: 6 Bookings on 27th Feb, 12:01 PM - 12:59 PM

---

## 📊 Scenario
**Date**: 27 February 2026  
**Time Range**: 12:01 PM - 12:59 PM  
**Total Bookings**: 6

### Original Bookings (Before Grouping)
```
Booking 1: 12:01 PM - 12:30 PM (Customer: Ali)
Booking 2: 12:05 PM - 12:45 PM (Customer: Sara)
Booking 3: 12:15 PM - 1:00 PM  (Customer: Ahmed)
Booking 4: 12:20 PM - 12:50 PM (Customer: Fatima)
Booking 5: 12:35 PM - 1:15 PM  (Customer: Hassan)
Booking 6: 12:55 PM - 1:30 PM  (Customer: Zainab)
```

---

## 🔄 Grouping Process

### Step 1: Hour Key Generation
```
All bookings fall in hour 12 (12:00 PM - 12:59 PM)
Hour Key: "2026-02-27|12"
```

### Step 2: Group Creation
```
hourMap["2026-02-27|12"] = [
    Booking 1 (12:01 PM),
    Booking 2 (12:05 PM),
    Booking 3 (12:15 PM),
    Booking 4 (12:20 PM),
    Booking 5 (12:35 PM),
    Booking 6 (12:55 PM)
]
```

### Step 3: Time Snapping
```
Original Start Times → Snapped to Hour Boundary
12:01 PM → 12:00 PM
12:05 PM → 12:00 PM
12:15 PM → 12:00 PM
12:20 PM → 12:00 PM
12:35 PM → 12:00 PM
12:55 PM → 12:00 PM

All snapped to: 12:00 PM - 1:00 PM slot
```

### Step 4: Primary Event Selection
```
Sort by start time (earliest first):
1. Booking 1 (12:01 PM) ← PRIMARY EVENT
2. Booking 2 (12:05 PM)
3. Booking 3 (12:15 PM)
4. Booking 4 (12:20 PM)
5. Booking 5 (12:35 PM)
6. Booking 6 (12:55 PM)

Primary Event = Booking 1 (Ali)
More Count = 5 (remaining bookings)
```

---

## 🎨 Visual Display in Week View

### Week View Calendar Layout
```
┌─────────────────────────────────────────────────────────────────┐
│  Week View - February 24 - March 2, 2026                        │
├──────────┬──────────┬──────────┬──────────┬──────────┬──────────┤
│   Mon    │   Tue    │   Wed    │   Thu    │   Fri    │   Sat    │
│   24     │   25     │   26     │   27     │   28     │   29     │
├──────────┼──────────┼──────────┼──────────┼──────────┼──────────┤
│ 12:00 AM │          │          │          │          │          │
│  1:00 AM │          │          │          │          │          │
│  2:00 AM │          │          │          │          │          │
│   ...    │          │          │          │          │          │
│ 11:00 AM │          │          │          │          │          │
│ 12:00 PM │          │          │  ┌─────┐ │          │          │
│          │          │          │  │12:01│ │          │          │
│          │          │          │  │ Ali │ │          │          │
│          │          │          │  │#123 │ │          │          │
│          │          │          │  │+5   │ │          │          │
│          │          │          │  │more │ │          │          │
│          │          │          │  └─────┘ │          │          │
│  1:00 PM │          │          │          │          │          │
│  2:00 PM │          │          │          │          │          │
│   ...    │          │          │          │          │          │
└──────────┴──────────┴──────────┴──────────┴──────────┴──────────┘
```

---

## 📱 Detailed Event Card Display

### What User Sees in Week View (Thursday, 27th Feb, 12:00 PM slot)

```
┌─────────────────────────────────────┐
│ 12:01 PM                            │  ← Time (from primary booking)
│                                     │
│ Ali                                 │  ← Customer Name (primary)
│                                     │
│ #12345                              │  ← Booking Number (primary)
│                                     │
│ +5 more bookings                    │  ← Indicator (clickable)
└─────────────────────────────────────┘
     ↑
     │
  This single event represents all 6 bookings
  in the 12:00 PM - 1:00 PM time slot
```

---

## 🔍 Event Data Structure

### Final Event Object (What FullCalendar Receives)
```javascript
{
    id: "booking_12345",
    title: "Ali",  // Primary booking customer name
    start: "2026-02-27T12:00:00",  // Snapped to hour boundary
    end: "2026-02-27T13:00:00",     // Next hour
    allDay: false,
    extendedProps: {
        bookingid: 12345,
        bookingno: "12345",
        customerName: "Ali",
        hourBookings: [  // ALL 6 BOOKINGS STORED HERE
            {
                id: "booking_12345",
                title: "Ali",
                start: "2026-02-27T12:01:00",  // Original time
                extendedProps: { bookingno: "12345", ... }
            },
            {
                id: "booking_12346",
                title: "Sara",
                start: "2026-02-27T12:05:00",  // Original time
                extendedProps: { bookingno: "12346", ... }
            },
            {
                id: "booking_12347",
                title: "Ahmed",
                start: "2026-02-27T12:15:00",  // Original time
                extendedProps: { bookingno: "12347", ... }
            },
            {
                id: "booking_12348",
                title: "Fatima",
                start: "2026-02-27T12:20:00",  // Original time
                extendedProps: { bookingno: "12348", ... }
            },
            {
                id: "booking_12349",
                title: "Hassan",
                start: "2026-02-27T12:35:00",  // Original time
                extendedProps: { bookingno: "12349", ... }
            },
            {
                id: "booking_12350",
                title: "Zainab",
                start: "2026-02-27T12:55:00",  // Original time
                extendedProps: { bookingno: "12350", ... }
            }
        ],
        moreCount: 5  // Number of additional bookings
    }
}
```

---

## 🖱️ User Interaction Flow

### When User Clicks the Event Card

```
User Clicks Event Card
         ↓
Check: hourBookings exists?
         ↓ YES
    [6 bookings found]
         ↓
Open Time Slot Bookings Modal
         ↓
┌─────────────────────────────────────────┐
│ Time Slot: 12:00 PM - 1:00 PM          │
│ Thursday, February 27, 2026            │
├─────────────────────────────────────────┤
│ 🔍 Search: [________________]          │
├─────────────────────────────────────────┤
│ 1. Ali - #12345                         │
│    12:01 PM - 12:30 PM                 │
│    Status: Pending                     │
├─────────────────────────────────────────┤
│ 2. Sara - #12346                       │
│    12:05 PM - 12:45 PM                 │
│    Status: Confirmed                   │
├─────────────────────────────────────────┤
│ 3. Ahmed - #12347                      │
│    12:15 PM - 1:00 PM                  │
│    Status: Pending                     │
├─────────────────────────────────────────┤
│ 4. Fatima - #12348                     │
│    12:20 PM - 12:50 PM                 │
│    Status: Confirmed                   │
├─────────────────────────────────────────┤
│ 5. Hassan - #12349                     │
│    12:35 PM - 1:15 PM                  │
│    Status: Pending                     │
├─────────────────────────────────────────┤
│ 6. Zainab - #12350                     │
│    12:55 PM - 1:30 PM                  │
│    Status: Confirmed                   │
└─────────────────────────────────────────┘
```

---

## 📐 Code Flow Diagram

```
┌─────────────────────────────────────────────────────────────┐
│ 1. API Returns 6 Bookings                                  │
│    - All between 12:01 PM - 12:59 PM                        │
└────────────────────┬────────────────────────────────────────┘
                     ↓
┌─────────────────────────────────────────────────────────────┐
│ 2. Parse & Transform Dates                                  │
│    - Convert timezone                                        │
│    - Create event objects                                    │
└────────────────────┬────────────────────────────────────────┘
                     ↓
┌─────────────────────────────────────────────────────────────┐
│ 3. Check View Type = timeGridWeek?                           │
│    YES → Proceed to grouping                                 │
└────────────────────┬────────────────────────────────────────┘
                     ↓
┌─────────────────────────────────────────────────────────────┐
│ 4. Generate Hour Keys                                        │
│    getLocalHourKey() for each event                          │
│    Result: "2026-02-27|12" (all 6 events)                  │
└────────────────────┬────────────────────────────────────────┘
                     ↓
┌─────────────────────────────────────────────────────────────┐
│ 5. Group Events by Hour Key                                  │
│    hourMap["2026-02-27|12"] = [6 events]                    │
└────────────────────┬────────────────────────────────────────┘
                     ↓
┌─────────────────────────────────────────────────────────────┐
│ 6. Sort Group by Start Time                                  │
│    Earliest = Booking 1 (12:01 PM) = PRIMARY                │
└────────────────────┬────────────────────────────────────────┘
                     ↓
┌─────────────────────────────────────────────────────────────┐
│ 7. Snap to Hour Boundary                                     │
│    start: "2026-02-27T12:00:00"                             │
│    end:   "2026-02-27T13:00:00"                              │
└────────────────────┬────────────────────────────────────────┘
                     ↓
┌─────────────────────────────────────────────────────────────┐
│ 8. Attach All Bookings to Primary Event                     │
│    primaryEvent.extendedProps.hourBookings = [6 events]     │
│    primaryEvent.extendedProps.moreCount = 5                  │
└────────────────────┬────────────────────────────────────────┘
                     ↓
┌─────────────────────────────────────────────────────────────┐
│ 9. Pass to FullCalendar                                     │
│    successCallback([primaryEvent])                          │
│    Only 1 event passed (not 6)                               │
└────────────────────┬────────────────────────────────────────┘
                     ↓
┌─────────────────────────────────────────────────────────────┐
│ 10. FullCalendar Renders                                     │
│     Single event card in 12:00 PM slot                      │
│     Shows: Time, Name, Booking #, "+5 more"                  │
└─────────────────────────────────────────────────────────────┘
```

---

## 🎯 Key Points

### ✅ What Happens
1. **6 separate bookings** → **1 grouped event** in week view
2. All bookings **snapped to 12:00 PM - 1:00 PM** slot
3. **Primary booking** (earliest) shown as main event
4. **"+5 more bookings"** indicator shows additional count
5. **All 6 bookings** stored in `extendedProps.hourBookings` array
6. **Original times preserved** in `hourBookings` array

### ❌ What Does NOT Happen
1. ❌ 6 separate event cards (not shown individually)
2. ❌ Side-by-side events (eventOverlap: false)
3. ❌ Original times displayed (snapped to hour)
4. ❌ Stacked vertically (grouped into one)

### 🔍 Where Original Data Is
- **Display**: Only primary booking shown
- **Storage**: All 6 bookings in `event.extendedProps.hourBookings`
- **Access**: Click event → Modal shows all 6 bookings with original times

---

## 📊 Comparison: Before vs After Grouping

### Before Grouping (Raw Data)
```
6 separate events:
- Event 1: 12:01 PM - 12:30 PM (Ali)
- Event 2: 12:05 PM - 12:45 PM (Sara)
- Event 3: 12:15 PM - 1:00 PM  (Ahmed)
- Event 4: 12:20 PM - 12:50 PM (Fatima)
- Event 5: 12:35 PM - 1:15 PM  (Hassan)
- Event 6: 12:55 PM - 1:30 PM  (Zainab)
```

### After Grouping (Week View Display)
```
1 grouped event:
- Event: 12:00 PM - 1:00 PM (Ali + 5 more)
  ├─ Primary: Ali (#12345) at 12:01 PM
  ├─ Sara (#12346) at 12:05 PM
  ├─ Ahmed (#12347) at 12:15 PM
  ├─ Fatima (#12348) at 12:20 PM
  ├─ Hassan (#12349) at 12:35 PM
  └─ Zainab (#12350) at 12:55 PM
```

---

## 🎨 Visual Representation in Actual Week View

```
Thursday, February 27, 2026
┌─────────────────────────────────────────┐
│ Time  │ Events                           │
├───────┼─────────────────────────────────┤
│ 11:00 │                                 │
│ 12:00 │ ┌───────────────────────────┐  │
│       │ │ 12:01 PM                  │  │
│       │ │ Ali                        │  │
│       │ │ #12345                     │  │
│       │ │ +5 more bookings            │  │
│       │ └───────────────────────────┘  │
│ 13:00 │                                 │
│ 14:00 │                                 │
└───────┴─────────────────────────────────┘
```

---

## 💡 Summary

**Question**: 27 date ko 12:01 PM se 12:59 PM tak 6 bookings hain, week view mein kaise show hongi?

**Answer**: 
- ✅ **1 single event card** show hogi (not 6 separate)
- ✅ **12:00 PM - 1:00 PM** slot mein display hogi
- ✅ **Primary booking** (earliest = Ali at 12:01 PM) show hoga
- ✅ **"+5 more bookings"** indicator show hoga
- ✅ Click karne par **modal mein all 6 bookings** with original times dikhengi
- ✅ **Original times preserved** hain `hourBookings` array mein

**Visual Result**: Ek event card with "+5 more" indicator, jise click karne par saari 6 bookings detail mein dikhengi.
