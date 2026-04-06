# PROG1442 Mobile Project 2 - Weekly Report (Week 1)

**Student Name:** Ashish Tiwari 
**Project Title:** CareerFlow - Job Search and Application Tracking System  
**Week Covered:** [2026-04-05]  
**GitHub Repository:** [https://github.com/aaciistiwari23-spec/CareerFlow.git]

## Planned Work for the Week
Based on the approved proposal, the planned work for Week 1 was to create the project structure, finalize the overall workflow, select and test a third-party job API, design the database schema, define internal models and DTOs, plan the application stages, configure SQLite, and build the initial navigation and user interface structure.

## Work Completed
During Week 1, the CareerFlow .NET MAUI project was created and connected to a GitHub repository. The project structure was organized into folders for Models, DTOs, Data, Services, Utilities, and documentation. Internal model classes were created for job applications, reminders, interview notes, resume records, and portal account details. A DTO structure was also created for external API job results so that external API data remains separate from internal saved application records.

SQLite was configured as the local persistent storage solution, and a repository was created for job application records. Initial navigation pages were added, including the main page, job search page, saved jobs page, reminders page, and manual job entry page. A service layer was created for API communication, and the Adzuna Jobs API was selected, configured, and tested successfully. A manual job entry workflow was also implemented so that job records can be saved into the internal tracker database and viewed in the saved jobs page.

## Work Not Completed
The full job search workflow from API result to tracker save was not completed in Week 1. A full job details page was not completed. Update and delete operations for saved records were not added yet. Reminder management, interview notes workflow, resume management workflow, search/filter/sort, and dashboard summary features were also not completed in Week 1 because they are planned for later weeks.

## Problems Encountered
One challenge during Week 1 was keeping the implementation aligned with the approved proposal rather than building features planned for later weeks. Another issue was resolving XAML generation errors where `InitializeComponent()` was not being recognized because of incorrect XAML setup. There was also an API response issue during testing caused by an invalid character set in the response content type when reading the API response as a string.

## Steps Taken to Resolve Issues
To keep the project aligned with the proposal, the Week 1 implementation was narrowed to structure, architecture, SQLite setup, DTO planning, API selection/testing, and initial pages only. The XAML errors were resolved by correcting page setup and ensuring the XAML and code-behind files matched properly. The API issue was resolved by reading the API response as bytes and decoding it manually instead of relying on the invalid charset in the response header.

## Optional Time Tracking
Time spent this week was approximately 8.5 hours. This included project creation, structure planning, model and DTO setup, SQLite configuration, page creation, API research, API testing, and manual job entry workflow implementation.

## Summary
Week 1 established the foundation of the CareerFlow project. The application now has a proposal-aligned structure, local SQLite persistence, a tested third-party job API connection, initial navigation pages, and an internal manual job save workflow. This provides a strong base for implementing the core search and tracking functionality in Week 2.