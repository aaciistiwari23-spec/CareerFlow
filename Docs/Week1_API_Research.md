# Week 1 API Research

## Selected API
Adzuna Jobs API

## Reason for Selection
The Adzuna API was selected because it provides a documented REST job search endpoint, supports keyword and location search, and is suitable for use in a .NET MAUI application.

## Week 1 Work Completed
- Researched job API options
- Selected Adzuna as the supported third-party API
- Registered for developer access
- Obtained app_id and app_key
- Created API settings configuration
- Created DTOs for API response handling
- Built a service layer for API communication
- Tested the API successfully from the application

## Design Decision
API job results are kept separate from internal saved job application records. External job results are mapped into the application's own internal models rather than storing raw API responses directly.