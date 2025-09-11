Clone repository

git clone https://github.com/akshathabangera/Infotrack.Booking.git
cd infotrack-booking-api


Build & Run API

dotnet build
dotnet run --project src/Infotrack.Booking.Api


By default, the API runs at:

https://localhost:5001
http://localhost:5000

 Endpoint Details

Base URL: https://localhost:5001/api/bookings

POST /api/bookings

Request Example
{
  "bookingTime": "09:30",
  "name": "John Smith"
}

Success Response (200 OK)
{
  "bookingId": "d90f8c55-90a5-4537-a99d-c68242a6012b"
}

Validation Error (400 Bad Request)
{
  "error": "Name must be a non-empty string",
  "errorCode": "InvalidName"
}

Conflict (409 Conflict)
{
  "error": "All settlement slots are booked for this time",
  "errorCode": "FullyBooked"
}

**Business Rules Implemented**

Hours: 9:00 – 17:00, last booking at 16:00.

Duration: 1 hour per booking.

Up to 4 simultaneous bookings allowed.

Input validated:

name → non-empty string.

bookingTime → valid 24-hour HH:mm.

Thread safety with lock to prevent race conditions.

*** Additional Notes**

Storage: In-memory list of bookings (simplified for exercise).

Error Codes: Returned as enum values (InvalidName, InvalidTime, OutOfHours, FullyBooked).

Extensibility: Easily adaptable to database-backed persistence (EF Core).

Tests: Unit tests included for service layer (BookingServiceTests).
