# Bonga_LMS Database Setup

## Scope

This setup creates the approved Bonga_LMS MySQL database foundation for the existing C# Windows Forms application targeting .NET Framework 4.8.

Included:

- 22 normalized tables
- Book titles and physical book copies
- Authors, publishers, and categories
- Members, loans, and returns
- Book condition history
- Inventory audits
- Daily fixed-rate overdue penalties
- Partial payments and payment allocations
- Admin and Librarian roles
- Permissions
- Notifications
- Activity logs
- Persistent system settings

Excluded by design:

- Reservations
- Barcode functionality

## Files

- `bonga_lms_schema.sql`: Creates the database, tables, constraints, indexes, and integrity triggers.
- `bonga_lms_seed.sql`: Seeds roles, permissions, role permissions, and required settings.
- `migrations/002_physical_book_copies.sql`: Compatibility migration for installations created from an older schema. The full schema already includes physical copies.
- `migrations/002_physical_book_copies.verify.sql`: Read-only smoke checks for copy-number uniqueness and loan/return status integrity.

## Requirements

- MySQL 8.0.16 or later.
- A MySQL account with permission to create the `bonga_lms` database and its objects.
- MySQL client, MySQL Workbench, or another SQL tool.

MySQL 8.0.16 or later is required because the schema uses enforced CHECK constraints and SIGNAL in triggers.

## Installation

Run the schema first:

```text
mysql -u YOUR_USERNAME -p < bonga_lms_schema.sql
```

Then run the seed data:

```text
mysql -u YOUR_USERNAME -p < bonga_lms_seed.sql
```

Alternatively, open both files in MySQL Workbench, select the `bonga_lms` schema, and execute them in this order:

1. `bonga_lms_schema.sql`
2. `bonga_lms_seed.sql`

For an existing installation, run `migrations/002_physical_book_copies.sql` after
backing up the database. Do not drop or recreate the database; the migration is
designed to preserve existing books, copies, loans, and return history.
Run `migrations/002_physical_book_copies.verify.sql` afterward to perform the
read-only integrity smoke checks.

Do not run the seed file before the schema file.

## Verification queries

Select the database:

```sql
USE bonga_lms;
```

Check that all 22 tables exist:

```sql
SELECT COUNT(*) AS table_count
FROM information_schema.tables
WHERE table_schema = 'bonga_lms'
  AND table_type = 'BASE TABLE';
```

List the tables:

```sql
SHOW TABLES;
```

Check foreign keys:

```sql
SELECT
    table_name,
    constraint_name,
    column_name,
    referenced_table_name,
    referenced_column_name
FROM information_schema.key_column_usage
WHERE table_schema = 'bonga_lms'
  AND referenced_table_name IS NOT NULL
ORDER BY table_name, constraint_name, ordinal_position;
```

Check indexes:

```sql
SELECT
    table_name,
    index_name,
    column_name,
    non_unique,
    seq_in_index
FROM information_schema.statistics
WHERE table_schema = 'bonga_lms'
ORDER BY table_name, index_name, seq_in_index;
```

Check roles:

```sql
SELECT role_id, role_name, is_active
FROM roles
ORDER BY role_id;
```

Check permissions:

```sql
SELECT permission_id, permission_code
FROM permissions
ORDER BY permission_id;
```

Check role permissions:

```sql
SELECT r.role_name, p.permission_code
FROM role_permissions rp
INNER JOIN roles r ON r.role_id = rp.role_id
INNER JOIN permissions p ON p.permission_id = rp.permission_id
ORDER BY r.role_name, p.permission_code;
```

Check settings:

```sql
SELECT setting_key, setting_value, value_type
FROM system_settings
ORDER BY setting_key;
```

## Security requirements

The seed file intentionally does not create an Admin or Librarian user account.

No production password is included.

The application must create a user with a secure password hash. Never store a plaintext password in `users.password_hash`.

The database account used by the application should not be the MySQL root account. Create a dedicated MySQL account with only the permissions required by the application.

Do not commit production connection strings, passwords, or secret values to source control.

## Integrity protections

### Foreign keys

Foreign keys use `RESTRICT` where deletion could damage historical records. Referenced users in activity logs and system settings use `SET NULL` so historical records remain available after a user is deactivated or removed.

### Active loans

The `loans` table contains a generated active-loan key. A unique index on `(book_copy_id, active_copy_key)` prevents one physical copy from having more than one `Active` or `Overdue` loan.

### Returns

Each loan can have only one return because `returns.loan_id` is unique. Return triggers update the loan status, physical copy status, and condition history.

### Conditions

Allowed condition values are:

- Good
- Fair
- Damaged
- Lost

The condition history trigger updates the current condition of the physical copy when a history record is inserted.

### Payments

Payments use `DECIMAL(10,2)` amounts. Payment allocations use a junction table so a payment can be divided across multiple penalties and a penalty can be paid through multiple partial payments.

Triggers prevent:

- Allocations greater than the payment amount.
- Allocations greater than the outstanding penalty balance.
- Allocating a payment to a penalty belonging to another member.

Penalty `paid_amount` and `status` are recalculated after allocation changes.

## Application connection configuration

The current application uses the `LibraryConnection` connection string in `App.config`.

The connection should point to the database created by this setup:

```text
Server=localhost;Database=bonga_lms;Uid=APPLICATION_USER;Pwd=APPLICATION_PASSWORD;
```

Do not use the MySQL root account in the deployed application.

## Important application limitations

This phase creates the database files only. Existing C# code has not been changed.

The current application still uses `TemporaryLibraryData` and will not automatically use these tables until repositories and services are migrated.

The current login form does not authenticate against the `users` table until authentication code is implemented.

The current services do not yet persist members, loans, authors, publishers, categories, penalties, payments, notifications, settings, or activity logs.

## Seed data

The seed file creates:

- Admin role
- Librarian role
- Permission records
- Admin permission assignments
- Librarian operational permission assignments
- `library_name` setting
- `default_loan_period_days` setting
- `daily_overdue_penalty_rate` setting

It does not create application users.

The default penalty rate is seeded as `0.00` and must be configured before production use.

## Limitations and compatibility notes

1. The schema targets MySQL 8.0.16 or later.
2. The schema has not been executed against a live MySQL server in this phase.
3. Database compatibility has not been verified against the exact MySQL Connector/NET version installed in the project.
4. Existing C# repositories and services have not been migrated.
5. Existing forms still expect temporary in-memory records.
6. Application-level authorization is not implemented by the SQL files alone.
7. Daily penalty assessment requires a future service or scheduled process.
8. The database cannot independently verify every business rule, such as whether a member is allowed to borrow based on policy.
9. The schema uses triggers for cross-row payment and return integrity rules.
10. A backup and migration strategy should be created before deployment.

## Expected table count

The schema is intended to create exactly 22 base tables:

1. roles
2. permissions
3. role_permissions
4. users
5. categories
6. authors
7. publishers
8. books
9. book_authors
10. book_copies
11. book_condition_history
12. members
13. loans
14. returns
15. penalties
16. payments
17. payment_allocations
18. inventory_audits
19. inventory_audit_items
20. notifications
21. activity_logs
22. system_settings
