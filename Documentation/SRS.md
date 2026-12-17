# Bonga LMS — Software Requirements Specification

**Version:** 1.0
**Date:** 17 December 2026
**Platform:** C# Windows Forms, .NET Framework 4.8, MySQL 8.4
**Status:** Implementation-aligned specification

## 1. Introduction

### 1.1 Purpose

This document defines the implemented requirements and behavior of Bonga LMS, a desktop Library Management System. It is intended to support development, testing, maintenance, and project documentation.

### 1.2 Scope

Bonga LMS supports:

- Authentication and authorization
- Book catalog management
- Physical book-copy management
- Category, author, and publisher management
- Library-member management
- Borrowing and returns
- Overdue penalty assessment
- Fine and payment management
- Reports
- User management
- System settings
- Activity logging

### 1.3 Intended Users

| User | Responsibilities |
|---|---|
| Administrator | Manage users, permissions, settings, reports, activity logs, catalog, members, circulation, fines, and payments according to assigned permissions. |
| Librarian | Manage catalog and members, process borrowing and returns, view fines, record payments, and view permitted reports. |
| Member | A library patron recorded in the system. Members do not have a direct application login in the implemented system. |

### 1.4 Definitions

- **Book:** Bibliographic title-level record.
- **Book copy:** A physical item belonging to a book title.
- **Accession number:** Identifier assigned to a physical book copy.
- **Loan:** A database record representing one physical copy borrowed by one member.
- **Return:** A completed return record connected to a loan.
- **Penalty:** An overdue charge connected to a loan.
- **Payment:** A financial payment allocated to one or more penalties.
- **Activity log:** An audit record of an important system action.

## 2. Product Description

### 2.1 Product Perspective

Bonga LMS is a Windows desktop application implemented with C# Windows Forms on .NET Framework 4.8. It uses MySQL for persistent storage and follows this application structure:

```text
Forms
  -> Services
      -> Repository Interfaces
          -> Repository Implementations
              -> MySqlLibraryContext
                  -> MySQL database
```

### 2.2 Operating Environment

- Windows desktop operating system
- .NET Framework 4.8
- MySQL Server 8.4 or compatible supported version
- MySQL Connector/NET configured by the project
- Visual Studio 2022 for development

### 2.3 Constraints

- Access is controlled using database roles and permissions.
- Physical copies are tracked separately from book titles.
- A loan represents one physical copy.
- Historical records are protected through foreign keys and status/deactivation rules.
- Database credentials must be supplied through the configured connection string or environment configuration and must not be committed as plaintext secrets.
- The application requires the `bonga_lms` database schema and required seed settings.

## 3. Functional Requirements

### 3.1 Authentication and Authorization

- **FR-001:** The system shall allow an authenticated staff user to log in with a valid username and password.
- **FR-002:** The system shall verify the stored password hash rather than compare plaintext passwords.
- **FR-003:** The system shall reject inactive or invalid accounts.
- **FR-004:** The system shall load the authenticated user's role and permissions.
- **FR-005:** The system shall restrict navigation and operations according to permissions.
- **FR-006:** The system shall allow the authenticated user to log out.
- **FR-007:** The system shall support secure first-administrator setup when no user account exists.

### 3.2 User Management

- **FR-008:** An authorized Administrator shall be able to create user accounts.
- **FR-009:** An authorized Administrator shall be able to view and update user account details.
- **FR-010:** User creation shall validate username, display name, email, role, password, and password confirmation.
- **FR-011:** Passwords shall be hashed before being stored.
- **FR-012:** An authorized Administrator shall be able to deactivate and reactivate eligible accounts.
- **FR-013:** The system shall prevent unsafe changes to the currently signed-in Administrator account.
- **FR-014:** User-management operations shall create activity-log entries.
- **FR-015:** Role and permission definitions are database-backed, but a separate role/permission administration screen is not implemented.

### 3.3 Catalog Management

- **FR-016:** An authorized user shall be able to add, view, search, update, and deactivate book records.
- **FR-017:** A book shall support ISBN, title, category, authors, publisher, publication year, edition, description, and status.
- **FR-018:** An authorized user shall be able to add, search, update, and deactivate categories.
- **FR-019:** An authorized user shall be able to add, search, update, and deactivate authors.
- **FR-020:** An authorized user shall be able to add, search, update, and deactivate publishers.
- **FR-021:** The system shall prevent invalid or incomplete catalog records through service validation and database constraints.

### 3.4 Physical Copy Management

- **FR-022:** An authorized user shall be able to add physical copies to a book title.
- **FR-023:** Each physical copy shall have an accession number.
- **FR-024:** Each physical copy shall have a condition and availability status.
- **FR-025:** The system shall support the following copy conditions where applicable: `Good`, `Fair`, `Damaged`, and `Lost`.
- **FR-026:** The system shall support the following copy statuses where applicable: `Available`, `Borrowed`, `Lost`, `Maintenance`, and `Retired`.
- **FR-027:** The system shall prevent invalid combinations such as a `Damaged` copy marked `Available`.
- **FR-028:** Condition changes may be recorded in book-condition history.

### 3.5 Member Management

- **FR-029:** An authorized user shall be able to add, search, view, update, and deactivate members.
- **FR-030:** A member shall support member number, name, gender, member type, department, email, contact number, address, registration date, and status where applicable.
- **FR-031:** The system shall validate required member fields and email format.
- **FR-032:** Member type and department are currently stored as validated text values and may be selected or entered through the member form.
- **FR-033:** The system shall maintain member status for eligibility checks.

### 3.6 Borrowing

- **FR-034:** An authorized Librarian or Administrator shall be able to create a loan for an eligible member.
- **FR-035:** Each loan shall relate one member to one physical book copy.
- **FR-036:** The system shall verify that the selected copy is available.
- **FR-037:** The system shall prevent a physical copy from having overlapping active loans.
- **FR-038:** The system shall prevent borrowing when the member has an outstanding unpaid fine balance.
- **FR-039:** The system shall calculate the due date using the configured default loan-period setting.
- **FR-040:** The system shall record the borrowing date, due date, processing user, status, and notes.
- **FR-041:** A successful loan shall update the copy availability to `Borrowed`.
- **FR-042:** Loan creation shall be transactional and shall record an activity log.

### 3.7 Returns and Overdue Monitoring

- **FR-043:** An authorized user shall be able to view returnable loans.
- **FR-044:** The system shall reject returns for missing, already returned, or otherwise ineligible loans.
- **FR-045:** The system shall record return date, returning user, condition, and notes.
- **FR-046:** The system shall update the loan status after a return.
- **FR-047:** The system shall update copy condition and availability based on the returned condition.
- **FR-048:** The system shall calculate overdue days from the due date and return date.
- **FR-049:** The system shall read the daily overdue rate from `system_settings`.
- **FR-050:** The system shall create a penalty when the calculated overdue amount is greater than zero.
- **FR-051:** Return processing shall be transactional and shall record an activity log.

### 3.8 Fine Management

- **FR-052:** The system shall store penalties related to overdue loans.
- **FR-053:** A penalty shall record daily rate, overdue days, assessed amount, paid amount, waived amount, status, and assessment date.
- **FR-054:** The outstanding balance shall be calculated as:

```text
assessed_amount - paid_amount - waived_amount
```

- **FR-055:** The system shall display open and partially paid penalties to authorized users.
- **FR-056:** The implemented application does not provide a separate manual fine-assessment or waiver workflow; these values are maintained through the database transaction model and payment process.

### 3.9 Payment Management

- **FR-057:** An authorized user shall be able to record a payment against an outstanding penalty.
- **FR-058:** A payment shall record member, amount, payment method, reference, date, notes, and receiving user.
- **FR-059:** The system shall reject zero or negative payments.
- **FR-060:** The system shall reject payments greater than the outstanding balance.
- **FR-061:** The system shall support full and partial payments.
- **FR-062:** Payment allocation shall update the related penalty balance and status.
- **FR-063:** Payment recording shall be transactional and shall create an activity log.
- **FR-064:** A separate printed receipt workflow is not assumed unless verified in the implemented application.

### 3.10 Reports and Dashboard

- **FR-065:** The Dashboard shall display database-backed book, copy, member, loan, overdue, and unpaid-fine metrics where the current user has permission.
- **FR-066:** The system shall provide database-backed reports for implemented books, copies, members, loans, returns, and book conditions.
- **FR-067:** The system shall provide database-backed fines and payment information through the Fines & Payments module.
- **FR-068:** Report results shall reflect current database records rather than hard-coded operational records.

### 3.11 Activity Logs

- **FR-069:** The system shall record relevant authentication, user-management, circulation, payment, and settings actions.
- **FR-070:** An authorized user shall be able to search and review activity logs.
- **FR-071:** An activity log shall identify the user where available, action code, entity, entity identifier, description, and timestamp.

### 3.12 Settings

- **FR-072:** An authorized Administrator shall be able to view and update the library name.
- **FR-073:** An authorized Administrator shall be able to view and update the default loan period.
- **FR-074:** An authorized Administrator shall be able to view and update the daily overdue penalty rate.
- **FR-075:** Settings updates shall be persisted to `system_settings` and recorded in the activity log.
- **FR-076:** Settings updates shall be transactional.

## 4. External Interface Requirements

### 4.1 User Interface

- The application shall provide Windows Forms screens for authorized functions.
- The MainShell shall provide permission-based navigation.
- Forms shall provide labels, data-entry controls, grids, validation feedback, and refresh behavior.
- Create and edit workflows may use modal dialogs where implemented.
- The UI shall preserve the implemented navigation, colors, fonts, and control behavior unless a confirmed defect requires correction.

### 4.2 Database Interface

The application shall communicate with MySQL through the configured MySQL provider and `MySqlLibraryContext`.

Database access shall use:

- Parameterized SQL
- Repository classes
- Foreign keys
- Transactions for multi-table operations
- Database triggers where defined by the schema

## 5. Non-Functional Requirements

- **NFR-001 Security:** Passwords shall be stored using one-way password hashing.
- **NFR-002 Authorization:** Restricted operations shall require the appropriate permission.
- **NFR-003 Data integrity:** Primary keys, foreign keys, unique constraints, validation, and transactions shall protect relationships and records.
- **NFR-004 Reliability:** Database failures and validation failures shall be reported without silently losing transaction data.
- **NFR-005 Transaction safety:** Borrowing, returns, payments, book creation with copies, and settings updates shall roll back on failure.
- **NFR-006 Auditability:** Important administrative, circulation, payment, and settings operations shall be traceable through activity logs.
- **NFR-007 Usability:** Forms shall provide understandable labels, usable navigation, clear validation, and readable data presentation.
- **NFR-008 Maintainability:** UI, business logic, and database access shall remain separated into forms, services, interfaces, repositories, and models.
- **NFR-009 Compatibility:** The system shall run in the supported Windows environment with .NET Framework 4.8.
- **NFR-010 Configuration:** Database credentials shall not be committed as plaintext production secrets.

## 6. Implemented Data Entities

The implemented database includes the following principal tables:

- `roles`
- `permissions`
- `role_permissions`
- `users`
- `members`
- `categories`
- `authors`
- `publishers`
- `books`
- `book_authors`
- `book_copies`
- `book_condition_history`
- `loans`
- `returns`
- `penalties`
- `payments`
- `payment_allocations`
- `activity_logs`
- `system_settings`
- `notifications`
- `inventory_audits`
- `inventory_audit_items`

Important relationships:

```text
roles 1 ??? * users
roles * ??? * permissions through role_permissions
users 1 ??? * activity_logs
users 1 ??? * loans
users 1 ??? * returns
users 1 ??? * payments
categories 1 ??? * books
publishers 1 ??? * books
books * ??? * authors through book_authors
books 1 ??? * book_copies
book_copies 1 ??? * loans
book_copies 1 ??? * book_condition_history
members 1 ??? * loans
members 1 ??? * payments
loans 1 ??? 0..1 returns
loans 1 ??? * penalties
penalties * ??? * payments through payment_allocations
```

## 7. Key Use Cases

1. A staff user logs in using a valid account.
2. The system loads the user's role and permissions.
3. An authorized user maintains books and physical copies.
4. An authorized user maintains categories, authors, and publishers.
5. An authorized user registers and maintains members.
6. A Librarian or Administrator checks member eligibility and copy availability.
7. The system creates a loan for one member and one physical copy.
8. A Librarian or Administrator processes a return and records the condition.
9. The system calculates overdue days and creates a penalty when required.
10. An authorized user records full or partial payment.
11. An Administrator manages user accounts and settings.
12. Authorized users review reports and activity logs.

## 8. Acceptance Criteria

- Authorized users can log in and log out.
- Unauthorized users cannot access restricted modules.
- Books, categories, authors, publishers, and physical copies can be maintained.
- Members can be registered, searched, updated, and deactivated.
- Borrowing cannot issue an unavailable copy.
- Borrowing cannot proceed for a member with an outstanding unpaid balance.
- Returns update loan and copy records correctly.
- Overdue days and penalties use the configured database daily rate.
- Full and partial payments maintain correct penalty balances.
- User-management operations persist and record activity logs.
- Settings persist the library name, loan period, and daily rate.
- Reports and dashboard metrics use database records.
- Database transactions roll back on failure.
- The application builds and runs without blocking errors.

## 9. Confirmed Limitations and Future Enhancements

The following are not currently implemented as independent workflows or require further confirmation:

1. Direct member login or member self-service portal.
2. Borrowing multiple copies in one loan transaction.
3. A separate manual fine-waiver interface.
4. A separate role and permission administration screen.
5. Printed receipts or payment export formats.
6. Shelf-location management for physical copies.
7. Automated backup and recovery procedures.
8. Automated unit and integration test project.
9. Formal report export formats.

These items should not be represented as implemented requirements until they are added and tested.
