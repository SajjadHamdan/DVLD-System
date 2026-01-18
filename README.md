# DVLD - Driving & Vehicles Licensing Department 

DVLD is a comprehensive Enterprise-level Desktop Application built with C# and SQL Server. It manages the full lifecycle of driving licenses, from personal identity management to testing and issuance.

##  Architecture & Design
This system follows a strict N-Tier Architecture to ensure clean code and separation of concerns:
- Presentation Layer (PL): Professional Windows Forms UI.
- Business Logic Layer (BLL): Core business rules and validation.
- Data Access Layer (DAL): Secure communication with SQL Server via ADO.NET.

##  Advanced Concepts Applied
- Events & Delegates: Used for seamless communication between User Controls and Parent Forms.
- User Controls: Reusable UI components (e.g., Person Card, License Info) to ensure DRY principles.
- SQL Server: Advanced Relational DB design, Stored Procedures, and Views.
- Registry Handling: Implemented "Remember Me" functionality using Windows Registry.

##  Core Modules
- Person & User Management: Comprehensive identity and permission system.
- Applications & Licenses: Local/International licenses, renewals, and replacements.
- Test Management: Integrated system for Vision, Written, and Street tests.
- License Detention: Management of violations and detained licenses
