# QA Test Scenarios - BookingForm Fixes

## Task 1: Session Bug Fix
**This is how we have fixed it:**
Added null checks in all Session-dependent methods (InitializeDataTable, CalculateTotalFromSession, RebindGridViewsFromSession, AddSelectedService, AddSelectedDeal) to prevent NullReferenceException when session expires.
System now checks if Session is null before accessing Session variables and gracefully handles session expiration with proper error messages instead of crashing.
When session expires during form operations, system displays "Session expired. Please refresh the page." message instead of throwing exception.
All Session access points are now protected with try-catch blocks and null validation to ensure system stability during session timeout scenarios.
**Expected Result:** System should display "Session expired. Please refresh the page." message instead of throwing exception when session expires.

---

## Task 2: Delete Operation - Wrong Total Calculation Fix
**This is how we have fixed it:**
Fixed double subtraction bug where delete operation was subtracting price twice: once from Session update and again via UpdateTotal(-price), causing incorrect total calculation.
Now system calculates total directly from Session data after delete operation, ensuring accurate calculation from remaining services and deals in Session.
When user deletes a service or deal, system updates Session first, then recalculates total amount from updated Session data instead of applying delta subtraction.
Total amount is always recalculated from actual Session data (sum of remaining ServicePrice + Deal_Price) ensuring accuracy after each delete operation.
**Expected Result:** Total amount should match sum of remaining services/deals after each delete operation, calculated correctly from Session data.

---

## Task 3: Allow Over-Receiving Amount (Total Se Zada Receiving)
**This is how we have fixed it:**
Modified validation logic in both AddServiceSale and BookingForm to allow receiving more than total amount while preventing under-receiving of payable amount.
Changed validation from exact match to minimum check: received amount must be at least equal to payable amount (with 0.01 tolerance for rounding errors).
Removed maximum limit check that was preventing over-receiving, allowing users to receive any amount greater than or equal to payable amount in both forms.
System now validates minimum received amount (payable - 0.01m) instead of exact match, ensuring users can receive extra amount without validation error in AddServiceSale and BookingForm.
Validation applies to all payment methods: Cash, Bank, Cash+Bank (both), and Points payment methods in both forms.
**Expected Result:** Both AddServiceSale and BookingForm should accept receiving amount >= payable amount (over-receiving allowed, under-receiving blocked with proper error message).

---

## Task 4: Page Reload - Services/Deals Auto Display Fix
**This is how we have fixed it:**
When page is opened, user can add services and deals which are stored in Session variables (BookingServices and BookingDeal).
If page is reloaded or postback occurs, system automatically retrieves services and deals from Session and displays them in GridViews.
After deleting any service or deal, total amount is recalculated correctly from remaining items in Session.
Total amount calculation is always accurate as it is calculated directly from Session data (services + deals).
System allows receiving amount greater than total amount (over-receiving) while ensuring minimum received amount equals payable amount.
**Expected Result:** Services/deals added before page reload should automatically display in GridViews after reload or customer selection, with correct total amount calculation.
