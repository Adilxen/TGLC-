# FullCalendar Integration - Complete Analysis

## 📋 Overview
This document provides a comprehensive analysis of the FullCalendar integration in the Salon Portal project, with special focus on **Week View**, **Day View**, and **Time Slots Management**.

---

## 🎯 FullCalendar Version & Setup

### Version
- **FullCalendar v6.1.8** (Standard Bundle)
- Location: `Salon Portal/Cal/index.global.js`
- Global initialization: `FullCalendar.Calendar`

### Initialization
```javascript
// Location: dashboard.js, line 289-1231
function initCalendar() {
    var calendarEl = document.getElementById('bookingCalendar');
    calendar = new FullCalendar.Calendar(calendarEl, { ... });
    calendar.render();
}
```

---

## 📅 Calendar Configuration

### Basic Settings
```javascript
{
    headerToolbar: {
        left: 'prev,next today',
        center: 'title',
        right: 'dayGridMonth,timeGridWeek,timeGridDay'  // 3 views available
    },
    initialView: 'dayGridMonth',  // Default view
    initialDate: currentDate,
    navLinks: true,
    businessHours: true,
    editable: false,
    selectable: true,
    timeZone: 'local',  // CRITICAL: Uses local timezone
    eventOverlap: false,  // Prevents side-by-side stacking
    eventTimeFormat: {
        hour: '2-digit',
        minute: '2-digit',
        hour12: true  // 12-hour format (AM/PM)
    }
}
```

---

## 🕐 Time Slots Management - Week & Day Views

### Time Slot Configuration

#### Week View (`timeGridWeek`)
```javascript
timeGridWeek: {
    expandRows: true,              // Expand rows to fill available space
    slotDuration: '01:00:00',      // Each slot = 1 hour
    slotLabelInterval: '01:00:00', // Label every hour
    slotMinTime: '00:00:00',       // Start at midnight
    slotMaxTime: '24:00:00',       // End at midnight (24-hour display)
    eventOverlap: false,           // Only one event per slot
    allDaySlot: false              // Hide all-day row
}
```

#### Day View (`timeGridDay`)
```javascript
timeGridDay: {
    expandRows: true,              // Same as week view
    slotDuration: '01:00:00',      // Each slot = 1 hour
    slotLabelInterval: '01:00:00',  // Label every hour
    slotMinTime: '00:00:00',       // Start at midnight
    slotMaxTime: '24:00:00',       // End at midnight
    eventOverlap: false,           // Only one event per slot
    allDaySlot: false              // Hide all-day row
}
```

### Key Time Slot Properties Explained

1. **`slotDuration: '01:00:00'`**
   - Defines the duration of each time slot
   - Currently set to **1 hour** intervals
   - Format: `HH:mm:ss`
   - Can be changed to `'00:30:00'` for 30-minute slots, `'00:15:00'` for 15-minute slots, etc.

2. **`slotLabelInterval: '01:00:00'`**
   - Controls how often time labels appear on the left side
   - Currently shows label every **1 hour**
   - Should match or be a multiple of `slotDuration`

3. **`slotMinTime: '00:00:00'`**
   - Earliest time slot displayed
   - Currently starts at **midnight (00:00)**
   - Can be changed to business hours, e.g., `'09:00:00'` for 9 AM start

4. **`slotMaxTime: '24:00:00'`**
   - Latest time slot displayed
   - Currently ends at **midnight (24:00)**
   - Can be changed to business hours, e.g., `'22:00:00'` for 10 PM end

5. **`expandRows: true`**
   - Makes time slots expand to fill available vertical space
   - Ensures consistent slot heights

6. **`eventOverlap: false`**
   - Prevents multiple events from appearing side-by-side in the same slot
   - Forces events to stack vertically or group together

---

## 🔄 Event Grouping Logic (Week/Day Views)

### Hour-Based Grouping
For **week** and **day** views, events are grouped by hour to prevent overcrowding:

```javascript
// Location: dashboard.js, lines 914-1034

// Step 1: Group events by hour
var hourMap = {};
events.forEach(function(ev) {
    var key = getLocalHourKey(ev.start, ev);  // Format: "2026-02-27|13"
    if (!hourMap[key]) {
        hourMap[key] = [];
    }
    hourMap[key].push(ev);
});

// Step 2: Process each hour group
Object.keys(hourMap).forEach(function(k) {
    var group = hourMap[k];
    
    // Extract hour from key (format: "2026-02-27|13")
    var keyParts = k.split('|');
    var datePart = keyParts[0];  // "2026-02-27"
    var hourPart = keyParts[1];  // "13"
    
    // Snap to hour boundary
    var snappedStart = datePart + 'T' + hourPart.padStart(2, '0') + ':00:00';
    var nextHour = parseInt(hourPart) + 1;
    var snappedEnd = datePart + 'T' + String(nextHour).padStart(2, '0') + ':00:00';
    
    if (group.length === 1) {
        // Single event: snap to hour
        singleEvent.start = snappedStart;
        singleEvent.end = snappedEnd;
    } else {
        // Multiple events: group them
        first.extendedProps.hourBookings = group;
        first.extendedProps.moreCount = group.length - 1;
        first.start = snappedStart;
        first.end = snappedEnd;
    }
});
```

### Time Snapping to Hour Boundaries
- All events in week/day views are **snapped to hour boundaries** (minutes = 0)
- Example: Event at `12:08 PM` → Snapped to `12:00 PM - 1:00 PM`
- This ensures events align perfectly with 1-hour time slots

### Hour Key Generation
```javascript
function getLocalHourKey(dateInput, ev) {
    var d = new Date(dateInput);
    var y = d.getFullYear();
    var mo = String(d.getMonth() + 1).padStart(2, '0');
    var da = String(d.getDate()).padStart(2, '0');
    var h = String(d.getHours()).padStart(2, '0');
    return y + '-' + mo + '-' + da + '|' + h;  // "2026-02-27|13"
}
```

---

## 🎨 Event Rendering (Week/Day Views)

### Custom Event Content
```javascript
// Location: dashboard.js, lines 486-530

// For week/day views
if (viewType === 'timeGridWeek' || viewType === 'timeGridDay') {
    // Time display (snapped to hour)
    var timeDiv = document.createElement('div');
    timeDiv.className = 'fc-event-time';
    timeDiv.textContent = time;  // "12:00 PM"
    
    // Customer name
    var titleDiv = document.createElement('div');
    titleDiv.className = 'fc-event-title';
    titleDiv.textContent = customerName;
    
    // Booking number
    var bookingNoDiv = document.createElement('div');
    bookingNoDiv.className = 'fc-event-booking-no';
    bookingNoDiv.textContent = bookingno;
    
    // "+X more bookings" indicator
    if (moreCount > 0) {
        var moreDiv = document.createElement('div');
        moreDiv.className = 'fc-hour-more-bookings js-more-bookings';
        moreDiv.textContent = '+' + moreCount + ' more bookings';
    }
}
```

---

## 📊 Event Data Flow

### 1. Data Fetching
```javascript
// Location: dashboard.js, lines 543-1040

events: function (fetchInfo, successCallback, failureCallback) {
    // Fetch bookings from API
    $.ajax({
        url: 'GetBookingDataForCal.aspx',
        data: {
            start: fetchInfo.start.toISOString(),
            end: fetchInfo.end.toISOString(),
            includePast: checkbox.checked,
            includeClosed: checkbox.checked
        },
        success: function (response) {
            // Transform API data to FullCalendar events
            var events = response.map(function (item) {
                // Parse timezone-aware dates
                // Handle timezone conversion (Asia/Karachi)
                // Create event objects
            });
            
            // Group by hour (for week/day views only)
            if (activeViewType.startsWith("timeGrid")) {
                // Apply hour grouping logic
            }
            
            successCallback(finalEvents);
        }
    });
}
```

### 2. Timezone Handling
- **Backend**: Returns ISO strings with timezone offset: `"2026-02-27T12:08:00+05:00"`
- **Frontend**: Parses and converts to local timezone
- **FullCalendar**: Uses `timeZone: 'local'` to display times correctly

### 3. Event Transformation
- Original booking times are preserved in `extendedProps.rawBooking`
- For week/day views, times are snapped to hour boundaries
- Original times are still accessible for display in modals

---

## 🎯 CSS Styling for Time Slots

### Slot Height Configuration
```css
/* Location: dashboard.css, lines 1887-1966 */

/* Week & Day View Slot Heights */
.fc-timeGridWeek .fc-timegrid-slot,
.fc-timeGridDay .fc-timegrid-slot {
    height: 70px !important;
    min-height: 70px !important;
    max-height: 70px !important;
}

/* Event Height (slightly less than slot) */
.fc-timeGridWeek .fc-timegrid-event,
.fc-timeGridDay .fc-timegrid-event {
    max-height: 68px !important;
    height: auto !important;
    min-height: 50px !important;
}
```

### Key CSS Properties
- **Slot Height**: `70px` (fixed)
- **Event Max Height**: `68px` (prevents overflow)
- **Event Layout**: Flexbox column layout
- **Text Overflow**: Ellipsis for long text

---

## 🔍 Event Click Handling

### Week/Day View Click Behavior
```javascript
// Location: dashboard.js, lines 1100-1124

eventClick: function(info) {
    var viewType = info.view.type;
    
    if (viewType === 'timeGridWeek' || viewType === 'timeGridDay') {
        var hourBookings = info.event.extendedProps.hourBookings;
        
        if (hourBookings && hourBookings.length > 0) {
            // Open modal showing all bookings in that hour
            showTimeSlotBookingsLookup(hourBookings, info.event.start);
        } else {
            // Single booking - open booking details
            showBookingDetailsModal(bookingId);
        }
    }
}
```

---

## 📝 Key Functions Reference

### 1. `initCalendar()`
- Initializes FullCalendar instance
- Sets up all views, event handlers, and configurations

### 2. `getLocalHourKey(dateInput, ev)`
- Generates hour-based grouping key
- Format: `"YYYY-MM-DD|HH"`

### 3. `showTimeSlotBookingsLookup(bookings, date)`
- Opens modal showing all bookings in a specific hour slot
- Used when clicking grouped events in week/day views

### 4. `showBookingDetailsModal(bookingId)`
- Opens modal with full booking details
- Used for single bookings or month view clicks

---

## 🚀 Potential Improvements

### 1. Configurable Time Slots
- Make `slotDuration` configurable (15min, 30min, 1hr options)
- Add UI controls to change slot duration dynamically

### 2. Business Hours Configuration
- Make `slotMinTime` and `slotMaxTime` configurable
- Load from database/settings instead of hardcoded

### 3. Multiple Events Per Slot
- Currently `eventOverlap: false` prevents side-by-side events
- Could allow overlapping with different styling

### 4. Drag & Drop
- Currently `editable: false`
- Could enable drag-and-drop rescheduling

### 5. Time Slot Selection
- Currently `selectable: true` but no handler
- Could add handler to create new bookings on slot selection

---

## 📌 Important Notes

1. **Timezone**: Uses `timeZone: 'local'` - all times are displayed in browser's local timezone
2. **Hour Snapping**: Week/Day views snap all events to hour boundaries (minutes = 0)
3. **Event Grouping**: Only applies to week/day views, not month view
4. **Slot Height**: Fixed at 70px - change in CSS if needed
5. **Event Overlap**: Disabled globally - only one event per slot in week/day views

---

## 🔗 Related Files

- **JavaScript**: `Salon Portal/js/dashboard.js` (lines 288-1231)
- **CSS**: `Salon Portal/css/dashboard.css` (lines 1887-2095)
- **HTML**: `Salon Portal/Home.aspx` (line 179: `<div id="bookingCalendar"></div>`)
- **FullCalendar Library**: `Salon Portal/Cal/index.global.js`
- **API Endpoint**: `Salon Portal/GetBookingDataForCal.aspx`

---

## ✅ Summary

The FullCalendar integration is well-structured with:
- ✅ Proper time slot configuration (1-hour intervals)
- ✅ Hour-based event grouping for week/day views
- ✅ Time snapping to hour boundaries
- ✅ Custom event rendering with booking details
- ✅ Modal system for viewing grouped bookings
- ✅ Consistent CSS styling for slots and events
- ✅ Timezone-aware date handling

The system is production-ready but has room for enhancements like configurable slot durations and business hours.
