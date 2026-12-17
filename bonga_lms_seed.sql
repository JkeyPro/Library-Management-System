-- BONGA_LMS seed data
-- Run bonga_lms_schema.sql before this file.
-- No application user is created here because no production password is supplied.

USE bonga_lms;

INSERT INTO roles (role_name, description)
VALUES
    ('Admin', 'Full system administration and library management access.'),
    ('Librarian', 'Daily library catalog, member, loan, return, and payment operations.');

INSERT INTO permissions (permission_code, permission_name, description)
VALUES
    ('BOOK_VIEW', 'View books', 'View book titles and physical copies.'),
    ('BOOK_CREATE', 'Create books', 'Create book catalog records and physical copies.'),
    ('BOOK_UPDATE', 'Update books', 'Update book catalog and inventory records.'),
    ('BOOK_DELETE', 'Delete books', 'Deactivate or remove eligible book records.'),
    ('MEMBER_VIEW', 'View members', 'View library member records.'),
    ('MEMBER_CREATE', 'Create members', 'Create member records.'),
    ('MEMBER_UPDATE', 'Update members', 'Update member records.'),
    ('MEMBER_DELETE', 'Delete members', 'Deactivate or remove eligible member records.'),
    ('LOAN_CREATE', 'Create loans', 'Borrow available physical book copies.'),
    ('LOAN_RETURN', 'Return loans', 'Process book returns and condition changes.'),
    ('PENALTY_VIEW', 'View penalties', 'View overdue penalties and balances.'),
    ('PAYMENT_CREATE', 'Record payments', 'Record and allocate partial or complete payments.'),
    ('REPORT_VIEW', 'View reports', 'View operational and historical reports.'),
    ('USER_MANAGE', 'Manage users', 'Create, deactivate, and manage application users.'),
    ('SETTINGS_MANAGE', 'Manage settings', 'Update system settings and penalty configuration.'),
    ('ACTIVITY_LOG_VIEW', 'View activity logs', 'View audit and activity history.');

INSERT INTO role_permissions (role_id, permission_id)
SELECT r.role_id, p.permission_id
  FROM roles r
  CROSS JOIN permissions p
 WHERE r.role_name = 'Admin'
ON DUPLICATE KEY UPDATE created_at = created_at;

-- Ensure existing Librarian roles receive the existing return permission without
-- replacing or removing any other role-permission relationships.
INSERT INTO role_permissions (role_id, permission_id)
SELECT r.role_id, p.permission_id
  FROM roles r
  INNER JOIN permissions p ON p.permission_code = 'LOAN_RETURN'
 WHERE r.role_name = 'Librarian'
   AND NOT EXISTS (
       SELECT 1
         FROM role_permissions existing
        WHERE existing.role_id = r.role_id
          AND existing.permission_id = p.permission_id
   );

INSERT INTO role_permissions (role_id, permission_id)
SELECT r.role_id, p.permission_id
  FROM roles r
  INNER JOIN permissions p
    ON p.permission_code IN (
        'BOOK_VIEW',
        'BOOK_CREATE',
        'BOOK_UPDATE',
        'MEMBER_VIEW',
        'MEMBER_CREATE',
        'MEMBER_UPDATE',
        'LOAN_CREATE',
        'LOAN_RETURN',
        'PENALTY_VIEW',
        'PAYMENT_CREATE',
        'REPORT_VIEW'
    )
 WHERE r.role_name = 'Librarian'
ON DUPLICATE KEY UPDATE created_at = created_at;

INSERT INTO system_settings (setting_key, setting_value, value_type)
VALUES
    ('library_name', 'Bonga Library', 'String'),
    ('default_loan_period_days', '14', 'Integer'),
    ('daily_overdue_penalty_rate', '4.00', 'Decimal')
ON DUPLICATE KEY UPDATE
    value_type = VALUES(value_type);

-- No users are seeded intentionally.
-- Create the first Admin account through a secure setup process using a generated password hash.
-- Never insert a plaintext password into users.password_hash.
