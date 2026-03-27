# QA Checklist — Hotel Booking System

> Last updated: Phase 9 — Launch Readiness (March 2026)  
> Use this checklist for manual QA before each release.

---

## 1. Authentication

### Registration
- [ ] Register with valid data → account created, redirected to login
- [ ] Register with existing email → error "Email is already registered"
- [ ] Register with weak password (< 8 chars, missing uppercase/digit/special) → validation errors
- [ ] Password toggle button shows/hides password (both fields)
- [ ] All form fields have proper labels and error states

### Login
- [ ] Login with valid credentials → redirected to home (or redirect param)
- [ ] Login with wrong password → error message, no technical details leaked
- [ ] Login with non-existent email → generic error message
- [ ] Password toggle button works
- [ ] Redirect after login works: visit `/rooms/1` as guest → redirected to login → after login, returns to `/rooms/1`

### Session
- [ ] Token persists across page refresh (localStorage)
- [ ] Navbar shows user name + role when logged in
- [ ] Logout clears token and redirects to home
- [ ] Expired token: API returns 401 → user sees appropriate feedback

---

## 2. Rooms (Public)

### Room Listing
- [ ] Rooms page loads and shows available rooms
- [ ] Room cards display images, price, type name, max guests
- [ ] Pagination controls work (if enough rooms)
- [ ] Loading spinner shows while fetching

### Room Detail
- [ ] Room detail page loads with full info, image gallery, amenities
- [ ] Date picker shows unavailable dates as disabled
- [ ] Guest counter respects max guests limit
- [ ] Price calculation updates dynamically (nights × rate)
- [ ] "Reserve Now" creates booking and redirects to booking detail
- [ ] Reserve button shows loading state during submission (no double-submit)
- [ ] Unauthenticated user: "Sign In to Reserve" → redirects to login
- [ ] Booking with invalid dates → toast error

---

## 3. Customer Bookings

### My Bookings List
- [ ] Shows all bookings for the logged-in customer
- [ ] Empty state shown when no bookings exist
- [ ] Loading state shown while fetching
- [ ] Pagination works if multiple bookings

### Booking Detail
- [ ] All booking info displayed: room, dates, guests, price, status, timeline
- [ ] Receipt section shows full breakdown with hotel info
- [ ] Payment status displays correctly (Awaiting / Paid / Failed)

### Cancel Booking
- [ ] "Cancel Booking" button visible only when `canCancel` is true
- [ ] Clicking shows confirmation dialog
- [ ] "Yes, Cancel Booking" button shows loading state (no double-submit)
- [ ] Successful cancel → toast + status updates to Cancelled
- [ ] Already-paid booking shows refund notice in cancel dialog
- [ ] Cancel button hidden after cancellation

### Payment
- [ ] "Pay Now" visible for unpaid/failed bookings
- [ ] Button shows loading state → redirects to iCORE gateway
- [ ] Successful payment → callback updates status, return URL shows success page
- [ ] Failed payment → callback updates status, retry available
- [ ] Double-callback with same terminal status → idempotently ignored (no error)

---

## 4. Dashboard — Bookings (Staff/Admin)

### Booking List
- [ ] Shows all bookings with server-side pagination
- [ ] Status filter works
- [ ] Search by guest name works
- [ ] Status badges display correct colors

### Booking Detail
- [ ] Full booking info: guest details, room, dates, payment, special requests
- [ ] Refund section visible for admins on paid bookings
- [ ] Refund request form submits with loading state
- [ ] Refund list shows status (Pending/Approved/Rejected/Processed)

### Walk-in Booking (New)
- [ ] Form validates all required fields (guest name, room, dates)
- [ ] Room availability auto-checked when dates change
- [ ] Availability error blocks submission
- [ ] Submit button shows loading state (no double-submit)
- [ ] Successful creation → toast + redirect to bookings list

### Status Updates
- [ ] Booking status transitions follow valid paths only
- [ ] Invalid transition → API returns error

---

## 5. Dashboard — Rooms (Admin)

### Room Management
- [ ] Room list loads with pagination
- [ ] Create room: form validates, submits with loading state
- [ ] Edit room: form pre-fills, updates on submit
- [ ] Delete room: confirmation dialog, loading state on confirm button
- [ ] Room images display correctly

---

## 6. Dashboard — Maintenance (Admin/FrontDesk)

### Maintenance Requests
- [ ] List loads with proper pagination
- [ ] Create request: form validates, submits with loading state
- [ ] Status update: dropdown + button with loading state
- [ ] Cancel request: confirmation with loading state
- [ ] Priority and status badges show correct colors

---

## 7. Payment Flow (End-to-End)

- [ ] Customer creates booking → status Pending, payment Pending
- [ ] Customer clicks Pay Now → redirected to iCORE
- [ ] iCORE callback (success) → payment Completed, booking still Pending (admin confirms later)
- [ ] iCORE callback (failure) → payment Failed, retry available
- [ ] Customer returns to success/failed page with booking link
- [ ] Payment success page → shows confirmation with "View Booking" link
- [ ] Payment failed page → shows error with "View Booking" link

---

## 8. Accessibility

- [ ] All dialogs: `role="dialog"`, `aria-modal="true"`, `aria-label` set
- [ ] Navigation: `aria-label="Main navigation"` / `"Mobile navigation"`
- [ ] Mobile menu toggle: `aria-expanded` toggles, `aria-label` updates
- [ ] Pagination: `<nav>` wrapper, `aria-label` on buttons, `aria-current="page"` on active
- [ ] Password toggle buttons: `aria-label` shows "Show password" / "Hide password"
- [ ] Error page: no technical error details shown to user
- [ ] Focus-visible rings on all interactive elements (buttons, links, inputs)
- [ ] Tab navigation works logically through all pages

---

## 9. Error Handling

- [ ] Network error → toast "An unexpected network error occurred."
- [ ] 401 Unauthorized → user sees auth-related feedback
- [ ] 404 page → custom "not found" page with navigation back
- [ ] 500 error → global error boundary with safe message, "Try Again" button
- [ ] API validation errors → displayed inline or via toast
- [ ] Backend: `GlobalExceptionMiddleware` returns safe generic message for unhandled exceptions

---

## 10. Security

- [ ] Admin-only endpoints (room CRUD, refunds, status updates) reject non-admin users
- [ ] Customer endpoints (my bookings, cancel) reject unauthenticated requests
- [ ] Payment callback is `[AllowAnonymous]` but validates HMAC signature
- [ ] Auth endpoints are rate-limited
- [ ] CORS rejects requests from unlisted origins
- [ ] JWT tokens expire after configured time
- [ ] Error responses never include stack traces or internal details
- [ ] Login redirect uses safe prefix whitelist (`/rooms`, `/bookings`, `/dashboard`)

---

## 11. Performance & Reliability

- [ ] All list pages use server-side pagination (no full-table loads)
- [ ] All forms disable submit button during async operations (loading prop)
- [ ] Loading spinners shown during data fetches
- [ ] Empty states shown when no data exists
- [ ] Serilog file logs written to `logs/` directory with daily rotation

---

## 12. Build Verification

- [ ] `dotnet build HotelBooking.API.csproj` → 0 errors, 0 warnings
- [ ] `cd frontend && npx tsc --noEmit` → 0 errors
- [ ] `docker-compose up` → API starts, connects to DB, migrations applied
- [ ] Frontend `pnpm build` → builds successfully with no errors
