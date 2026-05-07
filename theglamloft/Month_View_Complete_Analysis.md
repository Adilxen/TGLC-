# Month View - Complete Deep Analysis

## 📋 Overview
This document provides comprehensive analysis of the **Month View (dayGridMonth)** in FullCalendar integration, covering all aspects from configuration to event rendering, click handling, and styling.

---

## 🎯 Month View Configuration

### Basic Settings
```javascript
// Location: dashboard.js, lines 316-320

dayGridMonth: {
    dayMaxEvents: 1,          // Show 1 event + "+N more" link
    dayMaxEventRows: 1,      // Limit to 1 row of events
    displayEventTime: false  // FullCalendar's default time display disabled
}
```

### Key Configuration Properties

1. **`dayMaxEvents: 1`**
   - Maximum number of events to show per day
   - If more events exist, FullCalendar automatically shows "+N more" link
   - This is FullCalendar v6+ replacement for `eventLimit`

2. **`dayMaxEventRows: 1`**
   - Maximum number of rows of events to display
   - Currently set to 1 row
   - Additional events trigger "+N more" link

3. **`displayEventTime: false`**
   - Disables FullCalendar's default time display
   - Custom time rendering is handled in `eventContent` function

---

## 📅 Month View Initialization

### Default View
```javascript
// Location: dashboard.js, line 302
initialView: 'dayGridMonth',  // Month view is the default view
```

### Header Toolbar
```javascript
// Location: dashboard.js, line 300
right: 'dayGridMonth,timeGridWeek,timeGridDay'  // Month view button in header
```

---

## 🎨 Event Rendering in Month View

### Event Content Structure
```javascript
// Location: dashboard.js, lines 428-495

// Month view event structure:
<div class="fc-event-main-frame">
    <div class="fc-event-info">
        <div class="fc-event-time">12:01 PM</div>        // Time
        <div class="fc-event-title">Customer Name</div>  // Customer name (max 25 chars)
        <div class="fc-event-booking-no">#12345</div>    // Booking number
        <div class="fc-event-service">Service Name</div> // Service name (truncated)
    </div>
</div>
```

### Time Display Logic
```javascript
// Location: dashboard.js, lines 365-408

// For month view: Use original time if available
if (viewType === 'dayGridMonth') {
    timeToDisplay = event.extendedProps && event.extendedProps.originalStart ? 
                    event.extendedProps.originalStart : 
                    event.start;
    
    // Format with minutes and AM/PM
    time = startDate.toLocaleTimeString('en-US', {
        hour: '2-digit',
        minute: '2-digit',
        hour12: true  // AM/PM format
    });
}
```

**Key Points:**
- Uses `originalStart` if available (preserves original booking time)
- Falls back to `event.start` if `originalStart` not available
- Always shows time with minutes (e.g., "12:01 PM", not "12:00 PM")
- AM/PM format is used

### Customer Name Display
```javascript
// Location: dashboard.js, lines 442-453

var customerName = event.title || 'No Title';
if (customerName.length > 25) {
    customerName = customerName.substring(0, 22) + '...';  // Truncate to 25 chars
}
```

**Truncation Rules:**
- Max length: 25 characters
- If longer: Truncate to 22 chars + "..."
- Uses `text-overflow: ellipsis` for visual truncation

### Booking Number Display
```javascript
// Location: dashboard.js, lines 455-462

if (event.extendedProps && event.extendedProps.bookingno) {
    bookingNoDiv.textContent = '#' + event.extendedProps.bookingno;
}
```

**Format:** `#12345` (with # prefix)

### Service Name Display
```javascript
// Location: dashboard.js, lines 464-490

// Single service:
if (services.length === 1) {
    serviceText = services[0];
    if (serviceText.length > 35) {
        serviceText = serviceText.substring(0, 32) + '...';  // Max 35 chars
    }
}

// Multiple services:
if (services.length > 1) {
    var firstService = services[0];
    if (firstService.length > 30) {
        firstService = firstService.substring(0, 27) + '...';
    }
    serviceText = firstService + ' & ' + (services.length - 1) + ' more';
}
```

**Truncation Rules:**
- Single service: Max 35 characters
- Multiple services: First service max 30 chars + " & X more"

---

## 🖱️ Click Handling

### Event Click Behavior
```javascript
// Location: dashboard.js, lines 1129-1144

eventClick: function(info) {
    var viewType = info.view.type;
    
    // Month view => open single booking details
    if (viewType === 'dayGridMonth') {
        var bookingId = info.event.extendedProps && info.event.extendedProps.bookingid;
        if (bookingId) {
            showBookingDetailsModal(bookingId);  // Open booking details modal
        }
    }
}
```

**Behavior:**
- Clicking any event in month view opens booking details modal
- Uses `bookingId` from `extendedProps`
- Modal shows complete booking information

### "+N More" Link Click
```javascript
// Location: dashboard.js, lines 340-353

moreLinkClick: function(info) {
    // Prevent default behavior
    info.jsEvent.preventDefault();
    info.jsEvent.stopPropagation();
    
    // Get all events for that day
    var events = info.allSegs.map(function(seg) {
        return seg.event;
    });
    
    // Open day bookings lookup modal
    showDayBookingsLookup(events, info.date);
    
    return 'none';
}
```

**Behavior:**
- Clicking "+N more" link opens day bookings modal
- Shows all bookings for that specific date
- Events are sorted by time
- Modal displays all bookings in card format

---

## 📊 Day Bookings Modal (Month View)

### Modal Structure
```javascript
// Location: dashboard.js, lines 1477-1618

function showDayBookingsLookup(events, date) {
    // Format date: "February 27, 2026 — Thursday"
    var dateStr = monthName + ' ' + dayNum + ', ' + year + ' — ' + dayName;
    
    // Sort events by time
    events.sort(function (a, b) {
        return new Date(a.start) - new Date(b.start);
    });
    
    // Display each booking as a card
    events.forEach(function (event) {
        // Card shows: Time, Customer Name, Booking #, Service, Status
    });
}
```

### Card Display Format
Each booking card shows:
- **Time**: Formatted with AM/PM (e.g., "12:01 PM")
- **Customer Name**: Full name (not truncated)
- **Booking Number**: With # prefix
- **Service Name**: First service or "X services"
- **Status**: Color-coded badge
- **Click Action**: Opens booking details modal

---

## 🎨 CSS Styling for Month View

### Day Cell Styling
```css
/* Location: dashboard.css, lines 434-440 */

.fc-dayGridMonth .fc-daygrid-day-frame {
    height: 150px !important;      /* Fixed height per day */
    min-height: 150px !important;
    max-height: 150px !important;
    overflow: hidden !important;
    box-sizing: border-box !important;
}
```

**Key Properties:**
- Fixed height: 150px per day cell
- Overflow: Hidden to prevent content spillover
- Box-sizing: Border-box for consistent sizing

### Event Card Styling
```css
/* Location: dashboard.css, lines 486-507 */

.fc-dayGridMonth .fc-event {
    background: rgba(255,255,255,0.07) !important;
    border: 1px solid rgba(255,255,255,0.13) !important;
    border-left: 3px solid #ffffff !important;
    border-radius: 6px !important;
    cursor: pointer !important;
    margin: 2px 0 !important;
    padding: 8px 10px !important;
    width: 100% !important;
    max-width: 100% !important;
}
```

**Visual Properties:**
- Background: Semi-transparent white (7% opacity)
- Border: 1px solid with 3px left accent
- Border radius: 6px (rounded corners)
- Cursor: Pointer (indicates clickable)
- Width: 100% (full width of day cell)

### Event Hover Effect
```css
/* Location: dashboard.css, lines 522-527 */

.fc-dayGridMonth .fc-event:hover {
    background: rgba(255,255,255,0.13) !important;
    border-color: rgba(255,255,255,0.3) !important;
    transform: translateX(1px) !important;
    box-shadow: 0 4px 16px rgba(255,255,255,0.05) !important;
}
```

**Hover Effects:**
- Background: Increases to 13% opacity
- Border: Becomes more visible (30% opacity)
- Transform: Slight right shift (1px)
- Box shadow: Subtle glow effect

### Event Content Styling

#### Time Display
```css
/* Location: dashboard.css, lines 655-664 */

.fc-dayGridMonth .fc-event-time {
    font-size: 10px !important;
    color: #aaaaaa !important;
    font-weight: 600 !important;
    letter-spacing: 0.3px;
    line-height: 1.1 !important;
}
```

#### Customer Name
```css
/* Location: dashboard.css, lines 666-684 */

.fc-dayGridMonth .fc-event-title {
    font-size: 12px !important;
    font-weight: 600 !important;
    color: #ffffff !important;
    white-space: nowrap !important;
    overflow: hidden !important;
    text-overflow: ellipsis !important;
}
```

#### Booking Number
```css
/* Location: dashboard.css, lines 686-703 */

.fc-dayGridMonth .fc-event-booking-no {
    font-size: 9px !important;
    color: rgba(255, 255, 255, 0.7) !important;
    font-weight: 500 !important;
}
```

#### Service Name
```css
/* Location: dashboard.css, lines 705-723 */

.fc-dayGridMonth .fc-event-service {
    font-size: 9px !important;
    color: #666666 !important;
    white-space: nowrap !important;
    overflow: hidden !important;
    text-overflow: ellipsis !important;
}
```

---

## 🔄 Event Data Flow (Month View)

### Data Processing
```javascript
// Location: dashboard.js, lines 914-923

// Month view does NOT use hour grouping
if (!activeViewType || !activeViewType.startsWith("timeGrid")) {
    successCallback(events);  // Pass events directly (no grouping)
    return;
}
```

**Key Difference:**
- **Week/Day Views**: Events are grouped by hour and snapped to hour boundaries
- **Month View**: Events are passed directly without grouping or snapping
- **Original times preserved**: All events keep their original start/end times

### Event Transformation
```javascript
// Location: dashboard.js, lines 594-914

// Each booking is transformed to event object:
{
    id: bookingid,
    title: customerName,
    start: "2026-02-27T12:01:00",  // Original time (not snapped)
    end: "2026-02-27T13:00:00",
    allDay: false,
    extendedProps: {
        bookingid: ...,
        bookingno: ...,
        customerName: ...,
        phone: ...,
        totalamount: ...,
        bookingstatus: ...,
        servicenames: ...,
        rawBooking: { ... }  // Original booking data
    }
}
```

---

## 📋 "+N More" Link Behavior

### When "+N More" Appears
- **Condition**: When `dayMaxEvents` limit is exceeded
- **Current Setting**: Shows "+N more" if more than 1 event exists
- **Example**: If 5 bookings on a day, shows 1 event + "+4 more" link

### "+N More" Link Styling
```css
/* Location: dashboard.css, lines 841-847 */

.fc-dayGridMonth .fc-more-link,
.fc-dayGridMonth .fc-daygrid-more-link {
    /* FullCalendar's default "+N more" link styling */
    /* Custom styling can be added here if needed */
}
```

### Click Action
- Opens `showDayBookingsLookup()` modal
- Shows all bookings for that date
- Sorted by time (earliest first)

---

## 🎯 Month View vs Week/Day Views

### Key Differences

| Feature | Month View | Week/Day Views |
|---------|-----------|----------------|
| **Event Grouping** | ❌ No grouping | ✅ Hour-based grouping |
| **Time Snapping** | ❌ Original times | ✅ Snapped to hour boundaries |
| **Event Limit** | ✅ dayMaxEvents: 1 | ❌ No limit (all shown) |
| **"+N More" Link** | ✅ Automatic (FullCalendar) | ✅ Custom "+X more bookings" |
| **Click Behavior** | Opens booking details | Opens hour slot modal (if grouped) |
| **Time Display** | ✅ Shows original time | ✅ Shows original time (primary booking) |
| **Event Height** | Auto (fit-content) | Fixed (68px max) |

### Event Rendering Differences

**Month View:**
- Custom `eventContent` function creates full event structure
- Shows: Time, Name, Booking #, Service
- No grouping logic applied

**Week/Day Views:**
- Custom `eventContent` function creates event structure
- Shows: Time, Name, Booking #, "+X more" (if grouped)
- Hour grouping logic applied before rendering

---

## 🔍 Event Styling Details

### Event Container
```css
.fc-dayGridMonth .fc-event-main-frame {
    padding: 0 !important;
    display: flex !important;
    flex-direction: column !important;
    gap: 2px !important;
    width: 100% !important;
    overflow: hidden !important;
}
```

### Event Info Container
```css
.fc-dayGridMonth .fc-event-info {
    display: flex !important;
    flex-direction: column !important;
    gap: 0 !important;
    flex: 1 !important;
    overflow: hidden !important;
}
```

### Overflow Handling
- All text elements use `text-overflow: ellipsis`
- `overflow: hidden` prevents content spillover
- `white-space: nowrap` for single-line text
- `word-wrap: break-word` for long words

---

## 📱 Tooltip Display

### Tooltip Content
```javascript
// Location: dashboard.js, lines 1191-1199

var tooltip = 'Booking No: ' + (info.event.extendedProps.bookingno || 'N/A') + '\n' +
    'Customer: ' + info.event.title + '\n' +
    'Phone: ' + (info.event.extendedProps.phone || 'N/A') + '\n' +
    'Amount: Rs. ' + (parseFloat(info.event.extendedProps.totalamount || 0).toLocaleString()) + '\n' +
    'Status: ' + (info.event.extendedProps.bookingstatus || 'Pending');
info.el.setAttribute('title', tooltip);
```

**Tooltip Shows:**
- Booking Number
- Customer Name
- Phone Number
- Total Amount (formatted with commas)
- Booking Status

---

## 🎨 Visual Styling Summary

### Color Scheme
- **Background**: `rgba(255,255,255,0.07)` (7% white)
- **Border**: `rgba(255,255,255,0.13)` (13% white)
- **Left Accent**: `#ffffff` (white, 3px)
- **Text (Title)**: `#ffffff` (white)
- **Text (Time)**: `#aaaaaa` (gray)
- **Text (Booking #)**: `rgba(255,255,255,0.7)` (70% white)
- **Text (Service)**: `#666666` (dark gray)

### Typography
- **Font Family**: "DM Sans", sans-serif
- **Title Size**: 12px, weight 600
- **Time Size**: 10px, weight 600
- **Booking # Size**: 9px, weight 500
- **Service Size**: 9px, weight 400

---

## 🔧 Important Notes

### 1. No Hour Grouping
- Month view does **NOT** apply hour-based grouping
- Each booking is displayed as a separate event
- Original times are preserved (not snapped)

### 2. Event Limit
- Only 1 event shown per day (by default)
- Additional events trigger "+N more" link
- FullCalendar handles this automatically

### 3. Custom Rendering
- FullCalendar's default event rendering is disabled
- Custom `eventContent` function handles all rendering
- Full control over event appearance

### 4. Click Behavior
- Single event click → Opens booking details modal
- "+N more" click → Opens day bookings modal
- Both modals show complete booking information

### 5. Time Display
- Always shows original time with minutes
- AM/PM format used
- Time is prominently displayed at top of event card

---

## 📊 Event Structure Diagram

```
Month View Event Card
┌─────────────────────────────────────┐
│ 12:01 PM                            │ ← Time (original, with minutes)
│                                     │
│ Customer Name                       │ ← Customer (max 25 chars, truncated)
│                                     │
│ #12345                              │ ← Booking Number
│                                     │
│ Service Name                        │ ← Service (max 35 chars, or "X more")
└─────────────────────────────────────┘
     ↑
     │ Click → Opens Booking Details Modal
```

---

## 🚀 Potential Enhancements

### 1. Increase Event Limit
```javascript
dayMaxEvents: 3,  // Show up to 3 events per day
dayMaxEventRows: 2,  // Allow 2 rows
```

### 2. Custom "+N More" Styling
- Add custom CSS for FullCalendar's "+N more" link
- Match design with rest of application

### 3. Event Color Coding
- Different colors based on booking status
- Visual distinction for different service types

### 4. Quick Actions
- Add quick action buttons (Edit, Cancel) on hover
- Inline status updates

### 5. Event Drag & Drop
- Enable `editable: true` for rescheduling
- Drag events to different dates

---

## 📌 Summary

**Month View Features:**
- ✅ Default view (initialView)
- ✅ Shows 1 event per day + "+N more" link
- ✅ Custom event rendering with time, name, booking #, service
- ✅ Original times preserved (not snapped)
- ✅ Click opens booking details modal
- ✅ "+N more" opens day bookings modal
- ✅ Fixed day cell height (150px)
- ✅ Responsive event cards (100% width)
- ✅ Tooltip on hover
- ✅ No hour grouping (unlike week/day views)

**Key Files:**
- **JavaScript**: `dashboard.js` (lines 316-495, 1129-1144, 1477-1618)
- **CSS**: `dashboard.css` (lines 434-847)
- **HTML**: `Home.aspx` (line 179: calendar container)

---

**Last Updated**: Based on current codebase analysis  
**Version**: FullCalendar v6.1.8
