# Time Slots Management - Quick Reference Guide

## 🎯 Overview
This guide focuses specifically on **Time Slots Management** in FullCalendar's Week and Day views.

---

## ⚙️ Current Configuration

### Time Slot Settings (Week & Day Views)
```javascript
// Location: dashboard.js, lines 321-338

timeGridWeek: {
    slotDuration: '01:00:00',      // 1-hour slots
    slotLabelInterval: '01:00:00', // Label every hour
    slotMinTime: '00:00:00',       // Start: Midnight
    slotMaxTime: '24:00:00',       // End: Midnight (24-hour display)
    eventOverlap: false            // One event per slot
}

timeGridDay: {
    slotDuration: '01:00:00',      // Same as week view
    slotLabelInterval: '01:00:00',
    slotMinTime: '00:00:00',
    slotMaxTime: '24:00:00',
    eventOverlap: false
}
```

---

## 🔧 How to Change Time Slot Duration

### Option 1: 30-Minute Slots
```javascript
timeGridWeek: {
    slotDuration: '00:30:00',      // 30-minute slots
    slotLabelInterval: '01:00:00',  // Label every hour (or '00:30:00' for every 30min)
    // ... rest of config
}
```

### Option 2: 15-Minute Slots
```javascript
timeGridWeek: {
    slotDuration: '00:15:00',      // 15-minute slots
    slotLabelInterval: '00:30:00', // Label every 30 minutes (or '01:00:00' for every hour)
    // ... rest of config
}
```

### Option 3: Business Hours Only (9 AM - 9 PM)
```javascript
timeGridWeek: {
    slotDuration: '01:00:00',
    slotMinTime: '09:00:00',       // Start at 9 AM
    slotMaxTime: '21:00:00',       // End at 9 PM
    // ... rest of config
}
```

---

## 📊 Event Grouping by Hour

### How It Works
1. **All events are grouped by hour** (e.g., all bookings between 12:00 PM - 12:59 PM)
2. **Events are snapped to hour boundaries** (12:08 PM → 12:00 PM)
3. **Multiple bookings in same hour** → Show as single event with "+X more" indicator

### Grouping Logic
```javascript
// Location: dashboard.js, lines 920-941

function getLocalHourKey(dateInput, ev) {
    var d = new Date(dateInput);
    var y = d.getFullYear();
    var mo = String(d.getMonth() + 1).padStart(2, '0');
    var da = String(d.getDate()).padStart(2, '0');
    var h = String(d.getHours()).padStart(2, '0');
    return y + '-' + mo + '-' + da + '|' + h;  // "2026-02-27|13"
}

// Group events
var hourMap = {};
events.forEach(function(ev) {
    var key = getLocalHourKey(ev.start, ev);
    if (!hourMap[key]) {
        hourMap[key] = [];
    }
    hourMap[key].push(ev);
});
```

### Time Snapping
```javascript
// Location: dashboard.js, lines 973-991

// Extract hour from key: "2026-02-27|13"
var datePart = "2026-02-27";
var hourPart = "13";

// Snap to hour boundary
var snappedStart = datePart + 'T' + hourPart.padStart(2, '0') + ':00:00';
// Result: "2026-02-27T13:00:00"

var nextHour = parseInt(hourPart) + 1;
var snappedEnd = datePart + 'T' + String(nextHour).padStart(2, '0') + ':00:00';
// Result: "2026-02-27T14:00:00"
```

---

## 🎨 Visual Styling

### Slot Height
```css
/* Location: dashboard.css, lines 1889-1900 */

.fc-timeGridWeek .fc-timegrid-slot,
.fc-timeGridDay .fc-timegrid-slot {
    height: 70px !important;        /* Fixed height per slot */
    min-height: 70px !important;
    max-height: 70px !important;
}
```

### Event Height (within slot)
```css
/* Location: dashboard.css, lines 1957-1966 */

.fc-timeGridWeek .fc-timegrid-event,
.fc-timeGridDay .fc-timegrid-event {
    max-height: 68px !important;     /* Slightly less than slot */
    height: auto !important;
    min-height: 50px !important;
}
```

**To change slot height**, modify the `70px` value in CSS.

---

## 🔍 Event Display in Time Slots

### Single Event in Slot
- Shows: Time, Customer Name, Booking Number
- Full height of slot (up to 68px)

### Multiple Events in Same Hour
- Shows: Primary event + "+X more bookings" indicator
- Clicking opens modal with all bookings in that hour

### Event Content Structure
```javascript
// Location: dashboard.js, lines 486-530

<div class="fc-event-main-frame">
    <div class="fc-event-time">12:00 PM</div>
    <div class="fc-event-title">Customer Name</div>
    <div class="fc-event-booking-no">#12345</div>
    <div class="fc-hour-more-bookings">+2 more bookings</div>  // If multiple
</div>
```

---

## 🖱️ User Interactions

### Clicking a Time Slot Event

#### Single Booking
```javascript
// Opens booking details modal
showBookingDetailsModal(bookingId);
```

#### Multiple Bookings (Grouped)
```javascript
// Opens time slot bookings modal
showTimeSlotBookingsLookup(hourBookings, event.start);
```

### Time Slot Bookings Modal
- Shows all bookings in the selected hour
- Search functionality (by booking # or customer name)
- Click any booking to see full details

---

## 🔄 Data Flow for Time Slots

```
1. API Returns Bookings
   ↓
2. Parse & Transform Dates (Timezone handling)
   ↓
3. Check Active View Type
   ↓
4. If Week/Day View:
   ├─ Group events by hour (getLocalHourKey)
   ├─ Snap times to hour boundaries
   ├─ Create grouped events with hourBookings array
   └─ Pass to FullCalendar
   ↓
5. FullCalendar Renders Events in Time Slots
   ↓
6. User Clicks Event
   ↓
7. Open Modal (Single or Grouped)
```

---

## 🛠️ Common Modifications

### 1. Change Slot Duration to 30 Minutes
**File**: `dashboard.js` (lines 323, 332)
```javascript
slotDuration: '00:30:00',
slotLabelInterval: '01:00:00',  // Or '00:30:00' for every 30min label
```

**Note**: You may also need to adjust grouping logic to group by 30-minute intervals instead of hours.

### 2. Change Business Hours (9 AM - 6 PM)
**File**: `dashboard.js` (lines 325, 326, 334, 335)
```javascript
slotMinTime: '09:00:00',
slotMaxTime: '18:00:00',
```

### 3. Allow Multiple Events Side-by-Side
**File**: `dashboard.js` (lines 327, 336)
```javascript
eventOverlap: true,  // Change from false to true
```

**Note**: This will allow events to appear side-by-side in the same slot.

### 4. Change Slot Height
**File**: `dashboard.css` (lines 1897, 1959)
```css
height: 100px !important;  /* Change from 70px */
max-height: 98px !important;  /* Change from 68px */
```

### 5. Disable Hour Grouping
**File**: `dashboard.js` (lines 914-918)
```javascript
// Comment out or remove the grouping logic
// if (!activeViewType || !activeViewType.startsWith("timeGrid")) {
//     successCallback(events);
//     return;
// }
```

---

## 📝 Key Functions

### `getLocalHourKey(dateInput, ev)`
- **Purpose**: Generate hour-based grouping key
- **Input**: Date string or Date object
- **Output**: `"YYYY-MM-DD|HH"` format
- **Location**: `dashboard.js`, line 921

### `showTimeSlotBookingsLookup(events, time)`
- **Purpose**: Open modal showing all bookings in a time slot
- **Input**: Array of events, time/date
- **Location**: `dashboard.js`, line 1622

### Hour Grouping Logic
- **Location**: `dashboard.js`, lines 943-1034
- **Process**: Groups events by hour, snaps to boundaries, creates grouped events

---

## ⚠️ Important Notes

1. **Hour Snapping**: All events in week/day views are snapped to hour boundaries (minutes = 0)
2. **Grouping Only for Week/Day**: Month view does NOT use hour grouping
3. **Timezone**: Uses `timeZone: 'local'` - displays in browser's local timezone
4. **Slot Height**: Fixed at 70px - change in CSS if needed
5. **Event Overlap**: Currently disabled (`false`) - only one event per slot
6. **Original Times Preserved**: Original booking times stored in `extendedProps.rawBooking`

---

## 🐛 Debugging Time Slots

### Enable Debug Logs
The code already has debug logging. Look for console logs with:
- `🔑 HOUR GROUPING`
- `📊 HOUR GROUPING SUMMARY`
- `✅ FINAL EVENT`
- `⏰ TIME TRANSFORM`

### Check Time Slot Configuration
```javascript
// In browser console
calendar.view.activeStart  // Start of visible range
calendar.view.activeEnd    // End of visible range
calendar.view.type         // Current view type
```

### Verify Event Grouping
```javascript
// Check if events are grouped correctly
calendar.getEvents().forEach(function(event) {
    console.log('Event:', event.title);
    console.log('Start:', event.start);
    console.log('Hour Bookings:', event.extendedProps.hourBookings);
});
```

---

## 📚 Related Documentation

- **Full Analysis**: See `FullCalendar_Integration_Analysis.md`
- **FullCalendar Docs**: https://fullcalendar.io/docs/timegrid-view
- **Slot Duration**: https://fullcalendar.io/docs/slotDuration
- **Slot Min/Max Time**: https://fullcalendar.io/docs/slotMinTime

---

## ✅ Quick Checklist

- [ ] Time slots configured correctly (1-hour intervals)
- [ ] Business hours set (if needed)
- [ ] Event grouping working (hour-based)
- [ ] Time snapping to hour boundaries
- [ ] Slot heights consistent (70px)
- [ ] Event display correct (time, name, booking #)
- [ ] "+X more" indicator showing for grouped events
- [ ] Modal opens correctly on click
- [ ] Search functionality working in modal
- [ ] Timezone handling correct

---

**Last Updated**: Based on current codebase analysis
**Version**: FullCalendar v6.1.8
