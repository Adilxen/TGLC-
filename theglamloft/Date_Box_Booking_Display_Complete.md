# Date Box Booking Display - Complete Knowledge
## Calendar View: Date Cell ke Andar Booking Show Hone ka Complete Analysis

---

## 📋 Overview
Yeh document calendar view ke **date box (day cell)** ke andar booking display ki complete knowledge provide karta hai - **CSS, ASPX, JavaScript** sab kuch cover karta hai.

---

## 🏗️ HTML Structure (ASPX)

### Calendar Container
```html
<!-- Location: Home.aspx, line 179 -->

<div id="bookingCalendar"></div>
```

**Key Points:**
- Simple `div` element with ID `bookingCalendar`
- FullCalendar iska use karke calendar render karta hai
- No additional HTML structure required

### FullCalendar Generated Structure
FullCalendar automatically generates this structure:

```html
<!-- FullCalendar generates this structure internally -->

<div id="bookingCalendar" class="fc fc-dayGridMonth">
    <div class="fc-daygrid-body">
        <table class="fc-scrollgrid-sync-table">
            <tbody>
                <tr>
                    <td class="fc-daygrid-day" role="gridcell">
                        <!-- DATE BOX STRUCTURE -->
                        <div class="fc-daygrid-day-frame">
                            <!-- Date Number (Top) -->
                            <div class="fc-daygrid-day-top">
                                <a class="fc-daygrid-day-number">27</a>
                            </div>
                            
                            <!-- Events Container -->
                            <div class="fc-daygrid-day-events">
                                <!-- BOOKING EVENT CARD -->
                                <div class="fc-daygrid-event-harness">
                                    <a class="fc-event fc-daygrid-event">
                                        <div class="fc-event-main-frame">
                                            <div class="fc-event-info">
                                                <div class="fc-event-time">12:01 PM</div>
                                                <div class="fc-event-title">Customer Name</div>
                                                <div class="fc-event-booking-no">#12345</div>
                                                <div class="fc-event-service">Service Name</div>
                                            </div>
                                        </div>
                                    </a>
                                </div>
                                
                                <!-- "+N more" link (if more events exist) -->
                                <div class="fc-daygrid-day-bottom">
                                    <a class="fc-more-link">+4 more</a>
                                </div>
                            </div>
                            
                            <!-- Background -->
                            <div class="fc-daygrid-day-bg"></div>
                        </div>
                    </td>
                    <!-- More date cells... -->
                </tr>
            </tbody>
        </table>
    </div>
</div>
```

---

## 🎨 CSS Styling - Complete Breakdown

### 1. Date Box (Day Cell) - Base Styling

```css
/* Location: dashboard.css, lines 381-392 */

.fc-dayGridMonth .fc-daygrid-day {
    border-color: var(--b1) !important;        /* Border color */
    padding: 8px 6px !important;               /* Internal padding */
    height: 150px !important;                  /* FIXED HEIGHT - Critical */
    min-height: 150px !important;
    max-height: 150px !important;
    background: transparent !important;        /* Transparent background */
    transition: background 0.2s;               /* Smooth hover transition */
    overflow: hidden !important;               /* Prevent content overflow */
    box-sizing: border-box !important;         /* Include padding in height */
    position: relative !important;             /* For absolute positioning */
}
```

**Key Properties:**
- **Fixed Height**: 150px (sab date boxes same height)
- **Padding**: 8px vertical, 6px horizontal
- **Overflow**: Hidden (content box se bahar nahi jayega)
- **Box-sizing**: Border-box (padding height mein include)

### 2. Date Box Hover Effect

```css
/* Location: dashboard.css, lines 394-396 */

.fc-dayGridMonth .fc-daygrid-day:hover {
    background: rgba(255,255,255,0.02) !important;  /* Subtle hover glow */
}
```

### 3. Other Month Dates (Previous/Next Month)

```css
/* Location: dashboard.css, lines 398-400 */

.fc-dayGridMonth .fc-daygrid-day.fc-day-other {
    opacity: 0.3;  /* Dimmed appearance for other month dates */
}
```

### 4. Date Box Frame (Container)

```css
/* Location: dashboard.css, lines 434-440 */

.fc-dayGridMonth .fc-daygrid-day-frame {
    height: 150px !important;                  /* Match date box height */
    min-height: 150px !important;
    max-height: 150px !important;
    overflow: hidden !important;               /* Prevent overflow */
    box-sizing: border-box !important;
}
```

**Structure:**
- Date box frame = outer container
- Contains: Date number, Events, Background

### 5. Date Number (Top Section)

```css
/* Location: dashboard.css, lines 456-460 */

.fc-daygrid-day-top {
    padding: 6px 8px 4px 8px !important;       /* Top section padding */
    flex-shrink: 0 !important;                 /* Don't shrink */
    min-height: 32px !important;                /* Minimum height */
}
```

**Contains:**
- Date number (e.g., "27")
- Month start indicator (if applicable)

### 6. Events Container

```css
/* Location: dashboard.css, lines 474-481, 560-577 */

.fc-daygrid-day-events {
    flex: 1 !important;                         /* Take remaining space */
    min-height: 0 !important;
    display: flex !important;
    flex-direction: column !important;          /* Stack events vertically */
    align-items: flex-start !important;         /* Left align */
    justify-content: flex-start !important;     /* Top align */
}

/* Month view specific */
.fc-dayGridMonth .fc-daygrid-day-events {
    position: relative;
    margin: 0 !important;
    padding: 0 !important;                      /* No padding - maximize width */
    align-items: stretch !important;           /* Stretch events to full width */
    overflow: hidden !important;
    width: 100% !important;
    max-width: 100% !important;
}
```

**Key Properties:**
- **Flex: 1**: Takes remaining space after date number
- **Flex-direction: column**: Events stack vertically
- **Align-items: stretch**: Events take full width
- **Padding: 0**: Maximum space for events

### 7. Booking Event Card - Base Styling

```css
/* Location: dashboard.css, lines 486-507 */

.fc-dayGridMonth .fc-event {
    background: rgba(255,255,255,0.07) !important;      /* Semi-transparent white */
    border: 1px solid rgba(255,255,255,0.13) !important; /* Subtle border */
    border-left: 3px solid #ffffff !important;          /* White left accent */
    border-radius: 6px !important;                        /* Rounded corners */
    cursor: pointer !important;                           /* Pointer cursor */
    transition: all var(--ease) !important;               /* Smooth transitions */
    margin: 2px 0 !important;                            /* Vertical margin only */
    padding: 8px 10px !important;                         /* Internal padding */
    height: fit-content !important;                        /* Auto height */
    width: 100% !important;                               /* Full width */
    max-width: 100% !important;
    display: flex !important;
    flex-direction: column !important;                     /* Vertical layout */
    overflow: hidden !important;
    box-sizing: border-box !important;
}
```

**Visual Properties:**
- **Background**: 7% white opacity (semi-transparent)
- **Border**: 1px solid with 3px white left accent
- **Border-radius**: 6px (rounded)
- **Width**: 100% (full width of date box)
- **Height**: Auto (content-based)

### 8. Event Hover Effect

```css
/* Location: dashboard.css, lines 509-527 */

/* Gradient overlay on hover */
.fc-dayGridMonth .fc-event::before {
    content: '';
    position: absolute;
    inset: 0;
    background: linear-gradient(135deg, rgba(255,255,255,0.05), transparent);
    opacity: 0;
    transition: opacity 0.2s;
}

.fc-dayGridMonth .fc-event:hover::before {
    opacity: 1;  /* Show gradient on hover */
}

/* Main hover effect */
.fc-dayGridMonth .fc-event:hover {
    background: rgba(255,255,255,0.13) !important;       /* Brighter background */
    border-color: rgba(255,255,255,0.3) !important;      /* More visible border */
    transform: translateX(1px) !important;               /* Slight right shift */
    box-shadow: 0 4px 16px rgba(255,255,255,0.05) !important; /* Subtle glow */
}
```

**Hover Effects:**
- Background brightness increases (7% → 13%)
- Border becomes more visible (13% → 30%)
- Slight right shift (1px)
- Subtle glow shadow

### 9. Event Main Frame (Content Container)

```css
/* Location: dashboard.css, lines 603-621 */

.fc-dayGridMonth .fc-event-main-frame {
    padding: 0 !important;
    display: flex !important;
    flex-direction: column !important;         /* Vertical stack */
    gap: 2px !important;                        /* Small gap between elements */
    width: 100% !important;
    max-width: 100% !important;
    height: fit-content !important;            /* Auto height */
    overflow: hidden !important;
    box-sizing: border-box !important;
}
```

**Contains:**
- Event info container
- All event content (time, name, booking #, service)

### 10. Event Info Container

```css
/* Location: dashboard.css, lines 638-653 */

.fc-dayGridMonth .fc-event-info {
    display: flex !important;
    flex-direction: column !important;          /* Vertical stack */
    gap: 0 !important;                          /* No gap (tight spacing) */
    flex: 1 !important;
    width: 100% !important;
    max-width: 100% !important;
    overflow: hidden !important;
}
```

**Contains:**
- Time div
- Title div (customer name)
- Booking number div
- Service div

### 11. Time Display Styling

```css
/* Location: dashboard.css, lines 655-664 */

.fc-dayGridMonth .fc-event-time {
    font-family: var(--font-b) !important;      /* DM Sans font */
    font-size: 10px !important;                 /* Small font */
    color: #aaaaaa !important;                  /* Gray color */
    font-weight: 600 !important;                /* Semi-bold */
    letter-spacing: 0.3px;                      /* Letter spacing */
    margin: 0 !important;
    padding: 0 !important;
    line-height: 1.1 !important;                /* Tight line height */
}
```

**Example:** "12:01 PM" (gray, small font)

### 12. Customer Name (Title) Styling

```css
/* Location: dashboard.css, lines 666-684 */

.fc-dayGridMonth .fc-event-title {
    font-family: var(--font-b) !important;      /* DM Sans font */
    font-size: 12px !important;                 /* Medium font */
    font-weight: 600 !important;                 /* Semi-bold */
    color: #ffffff !important;                   /* White color */
    white-space: nowrap !important;              /* Single line */
    overflow: hidden !important;                  /* Hide overflow */
    text-overflow: ellipsis !important;           /* Show "..." if truncated */
    width: 100% !important;
    line-height: 1.1 !important;
}
```

**Truncation:**
- Max 25 characters
- If longer: Truncate to 22 chars + "..."
- Uses `text-overflow: ellipsis`

### 13. Booking Number Styling

```css
/* Location: dashboard.css, lines 686-703 */

.fc-dayGridMonth .fc-event-booking-no {
    font-family: var(--font-b) !important;
    font-size: 9px !important;                   /* Very small font */
    color: rgba(255, 255, 255, 0.7) !important; /* 70% white opacity */
    font-weight: 500 !important;                 /* Medium weight */
    white-space: nowrap !important;
    overflow: hidden !important;
    text-overflow: ellipsis !important;
}
```

**Example:** "#12345" (small, semi-transparent white)

### 14. Service Name Styling

```css
/* Location: dashboard.css, lines 705-723 */

.fc-dayGridMonth .fc-event-service {
    font-family: var(--font-b) !important;
    font-size: 9px !important;                   /* Very small font */
    color: #666666 !important;                  /* Dark gray */
    white-space: nowrap !important;
    overflow: hidden !important;
    text-overflow: ellipsis !important;
    flex-shrink: 0 !important;                   /* Don't shrink */
}
```

**Truncation:**
- Single service: Max 35 characters
- Multiple services: First service max 30 chars + " & X more"

### 15. Table Row & Cell Height (Critical)

```css
/* Location: dashboard.css, lines 412-427, 2105-2122 */

/* Table rows */
.fc-dayGridMonth table.fc-scrollgrid-sync-table tbody tr {
    height: 150px !important;                   /* Fixed row height */
    min-height: 150px !important;
    max-height: 150px !important;
}

/* Table cells (td) */
.fc-dayGridMonth .fc-daygrid-body > table > tbody > tr > td {
    vertical-align: top !important;             /* Align content to top */
    overflow: hidden !important;
    height: 150px !important;                    /* Fixed cell height */
    min-height: 150px !important;
    max-height: 150px !important;
}
```

**Critical:** Sab jagah 150px fixed height ensure karta hai

---

## 💻 JavaScript - Event Rendering Logic

### 1. Calendar Initialization

```javascript
// Location: dashboard.js, lines 289-294

function initCalendar() {
    var calendarEl = document.getElementById('bookingCalendar');
    if (!calendarEl) {
        console.error('Calendar element not found');
        return;
    }
    // ... calendar initialization
}
```

### 2. Month View Configuration

```javascript
// Location: dashboard.js, lines 316-320

views: {
    dayGridMonth: {
        dayMaxEvents: 1,          // Show 1 event + "+N more" link
        dayMaxEventRows: 1,      // Limit to 1 row
        displayEventTime: false  // Custom rendering (not FullCalendar default)
    }
}
```

### 3. Event Content Rendering (Month View)

```javascript
// Location: dashboard.js, lines 428-495

// For month view
if (viewType === 'dayGridMonth') {
    // Create main container
    var infoContainer = document.createElement('div');
    infoContainer.className = 'fc-event-info';
    infoContainer.style.cssText = 'display: flex !important; flex-direction: column !important; gap: 2px !important; flex: 1 !important; min-height: 0 !important; max-height: 100% !important; overflow: hidden !important; box-sizing: border-box !important; width: 100% !important; max-width: 100% !important; min-width: 0 !important; word-wrap: break-word !important; word-break: break-word !important;';
    
    // 1. TIME
    if (time) {
        var timeDiv = document.createElement('div');
        timeDiv.className = 'fc-event-time';
        timeDiv.textContent = time;  // "12:01 PM"
        infoContainer.appendChild(timeDiv);
    }
    
    // 2. CUSTOMER NAME
    var customerName = event.title || 'No Title';
    if (customerName.length > 25) {
        customerName = customerName.substring(0, 22) + '...';  // Truncate
    }
    var titleDiv = document.createElement('div');
    titleDiv.className = 'fc-event-title';
    titleDiv.textContent = customerName;
    infoContainer.appendChild(titleDiv);
    
    // 3. BOOKING NUMBER
    if (event.extendedProps && event.extendedProps.bookingno) {
        var bookingNoDiv = document.createElement('div');
        bookingNoDiv.className = 'fc-event-booking-no';
        bookingNoDiv.textContent = '#' + event.extendedProps.bookingno;
        infoContainer.appendChild(bookingNoDiv);
    }
    
    // 4. SERVICE NAME
    if (event.extendedProps && event.extendedProps.servicenames) {
        var services = event.extendedProps.servicenames.split(',');
        var serviceText = '';
        if (services.length > 1) {
            var firstService = services[0];
            if (firstService.length > 30) {
                firstService = firstService.substring(0, 27) + '...';
            }
            serviceText = firstService + ' & ' + (services.length - 1) + ' more';
        } else {
            serviceText = services[0];
            if (serviceText.length > 35) {
                serviceText = serviceText.substring(0, 32) + '...';
            }
        }
        var serviceDiv = document.createElement('div');
        serviceDiv.className = 'fc-event-service';
        serviceDiv.textContent = serviceText;
        infoContainer.appendChild(serviceDiv);
    }
    
    // Append to main frame
    content.appendChild(infoContainer);
}
```

### 4. Time Formatting Logic

```javascript
// Location: dashboard.js, lines 365-408

// For month view: Use original time if available
if (viewType === 'dayGridMonth') {
    timeToDisplay = event.extendedProps && event.extendedProps.originalStart ? 
                    event.extendedProps.originalStart : 
                    event.start;
    
    if (timeToDisplay) {
        var startDate = new Date(timeToDisplay);
        // Format with minutes and AM/PM
        time = startDate.toLocaleTimeString('en-US', {
            hour: '2-digit',
            minute: '2-digit',
            hour12: true  // AM/PM format
        });
    }
}
```

**Result:** "12:01 PM", "02:30 PM", etc.

### 5. Event Click Handler

```javascript
// Location: dashboard.js, lines 1129-1144

eventClick: function(info) {
    var viewType = info.view.type;
    
    // Month view => open single booking details
    if (viewType === 'dayGridMonth') {
        var bookingId = info.event.extendedProps && info.event.extendedProps.bookingid;
        if (bookingId) {
            showBookingDetailsModal(bookingId);  // Open modal
        }
    }
}
```

### 6. "+N More" Link Handler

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

---

## 📐 Complete Structure Diagram

```
Date Box (150px height)
┌─────────────────────────────────────┐
│ Date Number (Top)                  │ ← 32px min height
│ ┌───────────────────────────────┐ │
│ │ 27                             │ │
│ └───────────────────────────────┘ │
├─────────────────────────────────────┤
│ Events Container (Flex: 1)         │ ← Remaining space
│ ┌───────────────────────────────┐ │
│ │ Booking Event Card             │ │
│ │ ┌───────────────────────────┐ │ │
│ │ │ 12:01 PM                  │ │ │ ← Time (10px, gray)
│ │ │ Customer Name             │ │ │ ← Title (12px, white)
│ │ │ #12345                    │ │ │ ← Booking # (9px, 70% white)
│ │ │ Service Name               │ │ │ ← Service (9px, gray)
│ │ └───────────────────────────┘ │ │
│ └───────────────────────────────┘ │
│                                     │
│ "+N more" link (if applicable)      │ ← FullCalendar auto-generated
└─────────────────────────────────────┘
```

---

## 🎯 Key CSS Variables

```css
/* Location: dashboard.css, lines 24-25 */

:root {
    --bg: #212529;                    /* Background color */
    --b1: rgba(255,255,255,0.07);     /* Border color */
    --b2: rgba(255,255,255,0.1);      /* Secondary border */
    --ease: 0.18s ease;               /* Transition timing */
    --font-b: "DM Sans", sans-serif;  /* Font family */
}
```

---

## 🔍 Critical CSS Rules Summary

### Height Management
- **Date Box**: 150px fixed
- **Table Row**: 150px fixed
- **Table Cell (td)**: 150px fixed
- **Day Frame**: 150px fixed
- **Event**: Auto height (fit-content)

### Width Management
- **Date Box**: Auto (table cell)
- **Event Card**: 100% width
- **Event Content**: 100% width
- **All Text Elements**: 100% width with ellipsis

### Overflow Handling
- **Date Box**: `overflow: hidden`
- **Event Card**: `overflow: hidden`
- **Text Elements**: `text-overflow: ellipsis`

### Layout
- **Events Container**: Flex column (vertical stack)
- **Event Card**: Flex column (vertical layout)
- **Event Info**: Flex column (vertical layout)

---

## 📱 Responsive Behavior

### Fixed Height System
- All date boxes maintain 150px height
- Events fit within available space
- Overflow is hidden (not scrollable)

### Text Truncation
- Customer name: Max 25 chars
- Service name: Max 35 chars (single) or 30 chars (multiple)
- All use `text-overflow: ellipsis`

### Event Limit
- Only 1 event shown per day
- Additional events trigger "+N more" link
- FullCalendar handles this automatically

---

## 🎨 Visual Hierarchy

1. **Date Number** (Top) - Most prominent
2. **Event Card** (Middle) - Main content
   - Time (Gray, small)
   - Customer Name (White, medium)
   - Booking # (Semi-transparent, small)
   - Service (Dark gray, small)
3. **"+N More" Link** (Bottom) - If applicable

---

## 🔧 Important Notes

### 1. Fixed Height System
- **150px** is critical - sab jagah same height
- Prevents layout shifts
- Ensures consistent appearance

### 2. No Hour Grouping
- Month view does NOT group events by hour
- Each booking is separate event
- Original times preserved

### 3. Custom Rendering
- FullCalendar's default rendering disabled
- Complete control over event appearance
- Custom `eventContent` function handles all

### 4. Overflow Prevention
- Multiple layers of `overflow: hidden`
- Text truncation with ellipsis
- No content spillover

### 5. Click Behavior
- Event click → Booking details modal
- "+N more" click → Day bookings modal
- Both modals show complete information

---

## 📊 File Locations Summary

### JavaScript
- **Main Logic**: `dashboard.js` (lines 289-495, 1129-1144, 340-353)
- **Event Rendering**: `dashboard.js` (lines 428-495)
- **Click Handlers**: `dashboard.js` (lines 1129-1144)

### CSS
- **Date Box**: `dashboard.css` (lines 381-392)
- **Event Card**: `dashboard.css` (lines 486-507)
- **Event Content**: `dashboard.css` (lines 603-723)
- **Table Structure**: `dashboard.css` (lines 412-427, 2105-2122)

### HTML/ASPX
- **Calendar Container**: `Home.aspx` (line 179)
- **Modal Structure**: `Home.aspx` (lines 188-345)

---

## ✅ Summary

**Date Box Structure:**
- ✅ Fixed 150px height (all date boxes)
- ✅ Date number at top (32px min)
- ✅ Events container (flex: 1, remaining space)
- ✅ Event cards (100% width, auto height)
- ✅ "+N more" link (if applicable)

**Event Card Content:**
- ✅ Time (10px, gray)
- ✅ Customer Name (12px, white, max 25 chars)
- ✅ Booking Number (9px, 70% white)
- ✅ Service Name (9px, gray, max 35 chars)

**Styling:**
- ✅ Semi-transparent white background
- ✅ White left accent border (3px)
- ✅ Rounded corners (6px)
- ✅ Hover effects (brightness, shift, glow)
- ✅ Text truncation with ellipsis

**JavaScript:**
- ✅ Custom event rendering
- ✅ Time formatting (AM/PM)
- ✅ Text truncation logic
- ✅ Click handlers (event & "+N more")

---

**Last Updated**: Complete analysis of date box booking display  
**Version**: FullCalendar v6.1.8
