-- BONGA_LMS database schema
-- Target: MySQL 8.0.16 or later (CHECK constraints and SIGNAL are used).
-- This script creates schema only. It does not create application users or passwords.

CREATE DATABASE IF NOT EXISTS bonga_lms
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE bonga_lms;

SET FOREIGN_KEY_CHECKS = 0;
DROP TRIGGER IF EXISTS trg_book_condition_history_after_insert;
DROP TRIGGER IF EXISTS trg_returns_before_insert;
DROP TRIGGER IF EXISTS trg_returns_after_insert;
DROP TRIGGER IF EXISTS trg_payment_allocations_before_insert;
DROP TRIGGER IF EXISTS trg_payment_allocations_before_update;
DROP TRIGGER IF EXISTS trg_payment_allocations_before_delete;
DROP TRIGGER IF EXISTS trg_payment_allocations_after_insert;
DROP TRIGGER IF EXISTS trg_payment_allocations_after_update;
DROP TRIGGER IF EXISTS trg_payment_allocations_after_delete;
DROP TABLE IF EXISTS payment_allocations;
DROP TABLE IF EXISTS payments;
DROP TABLE IF EXISTS penalties;
DROP TABLE IF EXISTS returns;
DROP TABLE IF EXISTS loans;
DROP TABLE IF EXISTS inventory_audit_items;
DROP TABLE IF EXISTS inventory_audits;
DROP TABLE IF EXISTS book_condition_history;
DROP TABLE IF EXISTS book_copies;
DROP TABLE IF EXISTS book_authors;
DROP TABLE IF EXISTS books;
DROP TABLE IF EXISTS publishers;
DROP TABLE IF EXISTS authors;
DROP TABLE IF EXISTS categories;
DROP TABLE IF EXISTS notifications;
DROP TABLE IF EXISTS activity_logs;
DROP TABLE IF EXISTS system_settings;
DROP TABLE IF EXISTS role_permissions;
DROP TABLE IF EXISTS permissions;
DROP TABLE IF EXISTS users;
DROP TABLE IF EXISTS roles;
SET FOREIGN_KEY_CHECKS = 1;

CREATE TABLE roles (
    role_id INT UNSIGNED NOT NULL AUTO_INCREMENT,
    role_name VARCHAR(30) NOT NULL,
    description VARCHAR(255) NULL,
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (role_id),
    UNIQUE KEY uq_roles_name (role_name)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE permissions (
    permission_id INT UNSIGNED NOT NULL AUTO_INCREMENT,
    permission_code VARCHAR(100) NOT NULL,
    permission_name VARCHAR(150) NOT NULL,
    description VARCHAR(255) NULL,
    PRIMARY KEY (permission_id),
    UNIQUE KEY uq_permissions_code (permission_code)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE role_permissions (
    role_id INT UNSIGNED NOT NULL,
    permission_id INT UNSIGNED NOT NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (role_id, permission_id),
    CONSTRAINT fk_role_permissions_role FOREIGN KEY (role_id) REFERENCES roles(role_id)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT fk_role_permissions_permission FOREIGN KEY (permission_id) REFERENCES permissions(permission_id)
        ON UPDATE CASCADE ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE users (
    user_id INT UNSIGNED NOT NULL AUTO_INCREMENT,
    role_id INT UNSIGNED NOT NULL,
    username VARCHAR(100) NOT NULL,
    password_hash VARCHAR(255) NOT NULL,
    display_name VARCHAR(200) NOT NULL,
    email VARCHAR(254) NULL,
    status VARCHAR(30) NOT NULL DEFAULT 'Active',
    last_login_at DATETIME NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (user_id),
    UNIQUE KEY uq_users_username (username),
    UNIQUE KEY uq_users_email (email),
    KEY ix_users_role_status (role_id, status),
    CONSTRAINT fk_users_role FOREIGN KEY (role_id) REFERENCES roles(role_id)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT chk_users_status CHECK (status IN ('Active', 'Inactive', 'Suspended'))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE categories (
    category_id INT UNSIGNED NOT NULL AUTO_INCREMENT,
    category_name VARCHAR(150) NOT NULL,
    description TEXT NULL,
    status VARCHAR(30) NOT NULL DEFAULT 'Active',
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (category_id),
    UNIQUE KEY uq_categories_name (category_name),
    KEY ix_categories_status (status),
    CONSTRAINT chk_categories_status CHECK (status IN ('Active', 'Inactive'))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE authors (
    author_id INT UNSIGNED NOT NULL AUTO_INCREMENT,
    first_name VARCHAR(100) NOT NULL,
    middle_name VARCHAR(100) NULL,
    last_name VARCHAR(100) NOT NULL,
    biography TEXT NULL,
    status VARCHAR(30) NOT NULL DEFAULT 'Active',
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (author_id),
    KEY ix_authors_name (last_name, first_name),
    KEY ix_authors_status (status),
    CONSTRAINT chk_authors_status CHECK (status IN ('Active', 'Inactive'))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE publishers (
    publisher_id INT UNSIGNED NOT NULL AUTO_INCREMENT,
    publisher_name VARCHAR(200) NOT NULL,
    contact_person VARCHAR(200) NULL,
    email VARCHAR(254) NULL,
    phone VARCHAR(30) NULL,
    address VARCHAR(500) NULL,
    website VARCHAR(500) NULL,
    status VARCHAR(30) NOT NULL DEFAULT 'Active',
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (publisher_id),
    UNIQUE KEY uq_publishers_name (publisher_name),
    KEY ix_publishers_status (status),
    CONSTRAINT chk_publishers_status CHECK (status IN ('Active', 'Inactive'))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE books (
    book_id INT UNSIGNED NOT NULL AUTO_INCREMENT,
    category_id INT UNSIGNED NOT NULL,
    publisher_id INT UNSIGNED NULL,
    isbn VARCHAR(20) NOT NULL,
    title VARCHAR(255) NOT NULL,
    publication_year SMALLINT UNSIGNED NULL,
    edition VARCHAR(100) NULL,
    description TEXT NULL,
    status VARCHAR(30) NOT NULL DEFAULT 'Active',
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (book_id),
    UNIQUE KEY uq_books_isbn (isbn),
    KEY ix_books_category (category_id),
    KEY ix_books_publisher (publisher_id),
    KEY ix_books_title (title),
    CONSTRAINT fk_books_category FOREIGN KEY (category_id) REFERENCES categories(category_id)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT fk_books_publisher FOREIGN KEY (publisher_id) REFERENCES publishers(publisher_id)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT chk_books_status CHECK (status IN ('Active', 'Inactive')),
    CONSTRAINT chk_books_year CHECK (publication_year IS NULL OR publication_year BETWEEN 1000 AND 9999)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE book_authors (
    book_id INT UNSIGNED NOT NULL,
    author_id INT UNSIGNED NOT NULL,
    author_order TINYINT UNSIGNED NOT NULL DEFAULT 1,
    PRIMARY KEY (book_id, author_id),
    KEY ix_book_authors_author (author_id),
    CONSTRAINT fk_book_authors_book FOREIGN KEY (book_id) REFERENCES books(book_id)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT fk_book_authors_author FOREIGN KEY (author_id) REFERENCES authors(author_id)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT chk_book_authors_order CHECK (author_order >= 1)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE book_copies (
    book_copy_id INT UNSIGNED NOT NULL AUTO_INCREMENT,
    book_id INT UNSIGNED NOT NULL,
    accession_number VARCHAR(50) NOT NULL,
    condition_code VARCHAR(20) NOT NULL DEFAULT 'Good',
    availability_status VARCHAR(30) NOT NULL DEFAULT 'Available',
    acquisition_date DATE NULL,
    shelf_location VARCHAR(100) NULL,
    notes VARCHAR(500) NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (book_copy_id),
    UNIQUE KEY uq_book_copies_accession (accession_number),
    KEY ix_book_copies_book_status (book_id, availability_status),
    KEY ix_book_copies_condition (condition_code),
    CONSTRAINT fk_book_copies_book FOREIGN KEY (book_id) REFERENCES books(book_id)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT chk_book_copies_condition CHECK (condition_code IN ('Good', 'Fair', 'Damaged', 'Lost')),
    CONSTRAINT chk_book_copies_status CHECK (availability_status IN ('Available', 'Borrowed', 'Lost', 'Maintenance', 'Retired'))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE book_condition_history (
    condition_history_id INT UNSIGNED NOT NULL AUTO_INCREMENT,
    book_copy_id INT UNSIGNED NOT NULL,
    condition_code VARCHAR(20) NOT NULL,
    condition_date DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    recorded_by_user_id INT UNSIGNED NOT NULL,
    notes VARCHAR(500) NULL,
    PRIMARY KEY (condition_history_id),
    KEY ix_condition_history_copy_date (book_copy_id, condition_date),
    KEY ix_condition_history_user (recorded_by_user_id),
    CONSTRAINT fk_condition_history_copy FOREIGN KEY (book_copy_id) REFERENCES book_copies(book_copy_id)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT fk_condition_history_user FOREIGN KEY (recorded_by_user_id) REFERENCES users(user_id)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT chk_condition_history_condition CHECK (condition_code IN ('Good', 'Fair', 'Damaged', 'Lost'))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE members (
    member_id INT UNSIGNED NOT NULL AUTO_INCREMENT,
    member_number VARCHAR(50) NOT NULL,
    first_name VARCHAR(100) NOT NULL,
    middle_name VARCHAR(100) NULL,
    last_name VARCHAR(100) NOT NULL,
    gender VARCHAR(30) NULL,
    member_type VARCHAR(50) NOT NULL,
    department VARCHAR(150) NULL,
    email VARCHAR(254) NULL,
    contact_number VARCHAR(30) NULL,
    address VARCHAR(500) NULL,
    registration_date DATE NOT NULL,
    status VARCHAR(30) NOT NULL DEFAULT 'Active',
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (member_id),
    UNIQUE KEY uq_members_number (member_number),
    KEY ix_members_name (last_name, first_name),
    KEY ix_members_status (status),
    KEY ix_members_email (email),
    CONSTRAINT chk_members_status CHECK (status IN ('Active', 'Inactive', 'Suspended'))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE loans (
    loan_id INT UNSIGNED NOT NULL AUTO_INCREMENT,
    book_copy_id INT UNSIGNED NOT NULL,
    member_id INT UNSIGNED NOT NULL,
    processed_by_user_id INT UNSIGNED NOT NULL,
    borrow_date DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    due_date DATETIME NOT NULL,
    status VARCHAR(30) NOT NULL DEFAULT 'Active',
    notes VARCHAR(500) NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    active_copy_key TINYINT GENERATED ALWAYS AS (
        CASE WHEN status IN ('Active', 'Overdue') THEN 1 ELSE NULL END
    ) STORED,
    PRIMARY KEY (loan_id),
    UNIQUE KEY uq_loans_one_active_copy (book_copy_id, active_copy_key),
    KEY ix_loans_member_status (member_id, status),
    KEY ix_loans_due_status (due_date, status),
    KEY ix_loans_user (processed_by_user_id),
    CONSTRAINT fk_loans_copy FOREIGN KEY (book_copy_id) REFERENCES book_copies(book_copy_id)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT fk_loans_member FOREIGN KEY (member_id) REFERENCES members(member_id)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT fk_loans_user FOREIGN KEY (processed_by_user_id) REFERENCES users(user_id)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT chk_loans_status CHECK (status IN ('Active', 'Returned', 'Overdue', 'Lost', 'Closed')),
    CONSTRAINT chk_loans_dates CHECK (due_date >= borrow_date)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE returns (
    return_id INT UNSIGNED NOT NULL AUTO_INCREMENT,
    loan_id INT UNSIGNED NOT NULL,
    returned_by_user_id INT UNSIGNED NOT NULL,
    return_date DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    condition_code VARCHAR(20) NOT NULL,
    notes VARCHAR(500) NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (return_id),
    UNIQUE KEY uq_returns_loan (loan_id),
    KEY ix_returns_user_date (returned_by_user_id, return_date),
    CONSTRAINT fk_returns_loan FOREIGN KEY (loan_id) REFERENCES loans(loan_id)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT fk_returns_user FOREIGN KEY (returned_by_user_id) REFERENCES users(user_id)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT chk_returns_condition CHECK (condition_code IN ('Good', 'Fair', 'Damaged', 'Lost'))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE penalties (
    penalty_id INT UNSIGNED NOT NULL AUTO_INCREMENT,
    loan_id INT UNSIGNED NOT NULL,
    daily_rate DECIMAL(10,2) NOT NULL,
    overdue_days INT UNSIGNED NOT NULL,
    assessed_amount DECIMAL(10,2) NOT NULL,
    paid_amount DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    waived_amount DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    status VARCHAR(30) NOT NULL DEFAULT 'Open',
    assessed_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (penalty_id),
    UNIQUE KEY uq_penalties_loan (loan_id),
    KEY ix_penalties_status (status),
    CONSTRAINT fk_penalties_loan FOREIGN KEY (loan_id) REFERENCES loans(loan_id)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT chk_penalties_rate CHECK (daily_rate >= 0),
    CONSTRAINT chk_penalties_days CHECK (overdue_days >= 0),
    CONSTRAINT chk_penalties_amounts CHECK (assessed_amount >= 0 AND paid_amount >= 0 AND waived_amount >= 0),
    CONSTRAINT chk_penalties_balance CHECK (paid_amount + waived_amount <= assessed_amount),
    CONSTRAINT chk_penalties_status CHECK (status IN ('Open', 'PartiallyPaid', 'Paid', 'Waived', 'Cancelled'))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE payments (
    payment_id INT UNSIGNED NOT NULL AUTO_INCREMENT,
    member_id INT UNSIGNED NOT NULL,
    received_by_user_id INT UNSIGNED NOT NULL,
    payment_reference VARCHAR(100) NOT NULL,
    amount DECIMAL(10,2) NOT NULL,
    payment_method VARCHAR(30) NOT NULL,
    payment_date DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    notes VARCHAR(500) NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (payment_id),
    UNIQUE KEY uq_payments_reference (payment_reference),
    KEY ix_payments_member_date (member_id, payment_date),
    KEY ix_payments_user (received_by_user_id),
    CONSTRAINT fk_payments_member FOREIGN KEY (member_id) REFERENCES members(member_id)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT fk_payments_user FOREIGN KEY (received_by_user_id) REFERENCES users(user_id)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT chk_payments_amount CHECK (amount > 0),
    CONSTRAINT chk_payments_method CHECK (payment_method IN ('Cash', 'BankTransfer', 'Other'))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE payment_allocations (
    payment_id INT UNSIGNED NOT NULL,
    penalty_id INT UNSIGNED NOT NULL,
    allocated_amount DECIMAL(10,2) NOT NULL,
    PRIMARY KEY (payment_id, penalty_id),
    KEY ix_payment_allocations_penalty (penalty_id),
    CONSTRAINT fk_payment_allocations_payment FOREIGN KEY (payment_id) REFERENCES payments(payment_id)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT fk_payment_allocations_penalty FOREIGN KEY (penalty_id) REFERENCES penalties(penalty_id)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT chk_payment_allocations_amount CHECK (allocated_amount > 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE inventory_audits (
    inventory_audit_id INT UNSIGNED NOT NULL AUTO_INCREMENT,
    audit_name VARCHAR(150) NOT NULL,
    started_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    completed_at DATETIME NULL,
    performed_by_user_id INT UNSIGNED NOT NULL,
    status VARCHAR(30) NOT NULL DEFAULT 'Open',
    notes VARCHAR(500) NULL,
    PRIMARY KEY (inventory_audit_id),
    KEY ix_inventory_audits_status (status),
    KEY ix_inventory_audits_user (performed_by_user_id),
    CONSTRAINT fk_inventory_audits_user FOREIGN KEY (performed_by_user_id) REFERENCES users(user_id)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT chk_inventory_audits_status CHECK (status IN ('Open', 'Completed', 'Cancelled')),
    CONSTRAINT chk_inventory_audits_dates CHECK (completed_at IS NULL OR completed_at >= started_at)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE inventory_audit_items (
    inventory_audit_item_id INT UNSIGNED NOT NULL AUTO_INCREMENT,
    inventory_audit_id INT UNSIGNED NOT NULL,
    book_copy_id INT UNSIGNED NOT NULL,
    expected_status VARCHAR(30) NOT NULL,
    actual_status VARCHAR(30) NOT NULL,
    expected_condition_code VARCHAR(20) NOT NULL,
    actual_condition_code VARCHAR(20) NOT NULL,
    notes VARCHAR(500) NULL,
    PRIMARY KEY (inventory_audit_item_id),
    UNIQUE KEY uq_inventory_audit_copy (inventory_audit_id, book_copy_id),
    KEY ix_inventory_audit_items_copy (book_copy_id),
    CONSTRAINT fk_inventory_audit_items_audit FOREIGN KEY (inventory_audit_id) REFERENCES inventory_audits(inventory_audit_id)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT fk_inventory_audit_items_copy FOREIGN KEY (book_copy_id) REFERENCES book_copies(book_copy_id)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT chk_inventory_expected_condition CHECK (expected_condition_code IN ('Good', 'Fair', 'Damaged', 'Lost')),
    CONSTRAINT chk_inventory_actual_condition CHECK (actual_condition_code IN ('Good', 'Fair', 'Damaged', 'Lost')),
    CONSTRAINT chk_inventory_expected_status CHECK (expected_status IN ('Available', 'Borrowed', 'Lost', 'Maintenance', 'Retired')),
    CONSTRAINT chk_inventory_actual_status CHECK (actual_status IN ('Available', 'Borrowed', 'Lost', 'Maintenance', 'Retired'))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE notifications (
    notification_id INT UNSIGNED NOT NULL AUTO_INCREMENT,
    user_id INT UNSIGNED NULL,
    member_id INT UNSIGNED NULL,
    notification_type VARCHAR(50) NOT NULL,
    title VARCHAR(200) NOT NULL,
    message TEXT NOT NULL,
    is_read BOOLEAN NOT NULL DEFAULT FALSE,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    read_at DATETIME NULL,
    PRIMARY KEY (notification_id),
    KEY ix_notifications_user_read (user_id, is_read),
    KEY ix_notifications_member_read (member_id, is_read),
    CONSTRAINT fk_notifications_user FOREIGN KEY (user_id) REFERENCES users(user_id)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT fk_notifications_member FOREIGN KEY (member_id) REFERENCES members(member_id)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT chk_notifications_recipient CHECK (user_id IS NOT NULL OR member_id IS NOT NULL),
    CONSTRAINT chk_notifications_read_date CHECK (is_read = FALSE OR read_at IS NOT NULL)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE activity_logs (
    activity_log_id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    user_id INT UNSIGNED NULL,
    action_code VARCHAR(100) NOT NULL,
    entity_name VARCHAR(100) NULL,
    entity_id VARCHAR(50) NULL,
    description TEXT NULL,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (activity_log_id),
    KEY ix_activity_logs_user_date (user_id, created_at),
    KEY ix_activity_logs_action_date (action_code, created_at),
    KEY ix_activity_logs_entity (entity_name, entity_id),
    CONSTRAINT fk_activity_logs_user FOREIGN KEY (user_id) REFERENCES users(user_id)
        ON UPDATE CASCADE ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE system_settings (
    setting_id INT UNSIGNED NOT NULL AUTO_INCREMENT,
    setting_key VARCHAR(100) NOT NULL,
    setting_value VARCHAR(500) NOT NULL,
    value_type VARCHAR(30) NOT NULL,
    updated_by_user_id INT UNSIGNED NULL,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (setting_id),
    UNIQUE KEY uq_system_settings_key (setting_key),
    CONSTRAINT fk_system_settings_user FOREIGN KEY (updated_by_user_id) REFERENCES users(user_id)
        ON UPDATE CASCADE ON DELETE SET NULL,
    CONSTRAINT chk_system_settings_type CHECK (value_type IN ('String', 'Integer', 'Decimal', 'Boolean'))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

DELIMITER $$

CREATE TRIGGER trg_book_condition_history_after_insert
AFTER INSERT ON book_condition_history
FOR EACH ROW
BEGIN
    UPDATE book_copies
       SET condition_code = NEW.condition_code
     WHERE book_copy_id = NEW.book_copy_id;
END$$

CREATE TRIGGER trg_returns_before_insert
BEFORE INSERT ON returns
FOR EACH ROW
BEGIN
    DECLARE current_status VARCHAR(30);
    DECLARE loan_borrow_date DATETIME;

    SELECT status, borrow_date
      INTO current_status, loan_borrow_date
      FROM loans
     WHERE loan_id = NEW.loan_id;

    IF current_status IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'The loan does not exist.';
    END IF;

    IF current_status NOT IN ('Active', 'Overdue') THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Only active or overdue loans can be returned.';
    END IF;

    IF NEW.return_date < loan_borrow_date THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Return date cannot precede borrow date.';
    END IF;
END$$

CREATE TRIGGER trg_returns_after_insert
AFTER INSERT ON returns
FOR EACH ROW
BEGIN
    DECLARE copy_id INT UNSIGNED;

    SELECT book_copy_id INTO copy_id FROM loans WHERE loan_id = NEW.loan_id;

    UPDATE loans
       SET status = CASE WHEN NEW.condition_code = 'Lost' THEN 'Lost' ELSE 'Returned' END
     WHERE loan_id = NEW.loan_id;

    UPDATE book_copies
       SET availability_status = CASE WHEN NEW.condition_code = 'Lost' THEN 'Lost' ELSE 'Available' END,
           condition_code = NEW.condition_code
     WHERE book_copy_id = copy_id;

    INSERT INTO book_condition_history
        (book_copy_id, condition_code, condition_date, recorded_by_user_id, notes)
    VALUES
        (copy_id, NEW.condition_code, NEW.return_date, NEW.returned_by_user_id, NEW.notes);
END$$

CREATE TRIGGER trg_payment_allocations_before_insert
BEFORE INSERT ON payment_allocations
FOR EACH ROW
BEGIN
    DECLARE payment_total DECIMAL(10,2);
    DECLARE payment_allocated DECIMAL(10,2);
    DECLARE penalty_assessed DECIMAL(10,2);
    DECLARE penalty_waived DECIMAL(10,2);
    DECLARE penalty_allocated DECIMAL(10,2);
    DECLARE payment_member INT UNSIGNED;
    DECLARE penalty_member INT UNSIGNED;

    SELECT amount, member_id INTO payment_total, payment_member
      FROM payments WHERE payment_id = NEW.payment_id;
    SELECT p.assessed_amount, p.waived_amount, m.member_id
      INTO penalty_assessed, penalty_waived, penalty_member
      FROM penalties p
      INNER JOIN loans l ON l.loan_id = p.loan_id
      INNER JOIN members m ON m.member_id = l.member_id
     WHERE p.penalty_id = NEW.penalty_id;

    SELECT COALESCE(SUM(allocated_amount), 0.00) INTO payment_allocated
      FROM payment_allocations WHERE payment_id = NEW.payment_id;
    SELECT COALESCE(SUM(allocated_amount), 0.00) INTO penalty_allocated
      FROM payment_allocations WHERE penalty_id = NEW.penalty_id;

    IF payment_member <> penalty_member THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Payment member does not match penalty member.';
    END IF;
    IF payment_allocated + NEW.allocated_amount > payment_total THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Payment allocations exceed the payment amount.';
    END IF;
    IF penalty_allocated + NEW.allocated_amount > penalty_assessed - penalty_waived THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Payment allocation exceeds the outstanding penalty balance.';
    END IF;
END$$

CREATE TRIGGER trg_payment_allocations_before_update
BEFORE UPDATE ON payment_allocations
FOR EACH ROW
BEGIN
    DECLARE payment_total DECIMAL(10,2);
    DECLARE payment_allocated DECIMAL(10,2);
    DECLARE penalty_assessed DECIMAL(10,2);
    DECLARE penalty_waived DECIMAL(10,2);
    DECLARE penalty_allocated DECIMAL(10,2);
    DECLARE payment_member INT UNSIGNED;
    DECLARE penalty_member INT UNSIGNED;

    SELECT amount, member_id INTO payment_total, payment_member
      FROM payments WHERE payment_id = NEW.payment_id;
    SELECT p.assessed_amount, p.waived_amount, m.member_id
      INTO penalty_assessed, penalty_waived, penalty_member
      FROM penalties p
      INNER JOIN loans l ON l.loan_id = p.loan_id
      INNER JOIN members m ON m.member_id = l.member_id
     WHERE p.penalty_id = NEW.penalty_id;

    SELECT COALESCE(SUM(allocated_amount), 0.00) INTO payment_allocated
      FROM payment_allocations
     WHERE payment_id = NEW.payment_id
       AND NOT (payment_id = OLD.payment_id AND penalty_id = OLD.penalty_id);
    SELECT COALESCE(SUM(allocated_amount), 0.00) INTO penalty_allocated
      FROM payment_allocations
     WHERE penalty_id = NEW.penalty_id
       AND NOT (payment_id = OLD.payment_id AND penalty_id = OLD.penalty_id);

    IF payment_member <> penalty_member THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Payment member does not match penalty member.';
    END IF;
    IF payment_allocated + NEW.allocated_amount > payment_total THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Payment allocations exceed the payment amount.';
    END IF;
    IF penalty_allocated + NEW.allocated_amount > penalty_assessed - penalty_waived THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Payment allocation exceeds the outstanding penalty balance.';
    END IF;
END$$

CREATE TRIGGER trg_payment_allocations_before_delete
BEFORE DELETE ON payment_allocations
FOR EACH ROW
BEGIN
    IF EXISTS (SELECT 1 FROM penalties WHERE penalty_id = OLD.penalty_id AND status = 'Cancelled') THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Allocations for a cancelled penalty cannot be changed.';
    END IF;
END$$

CREATE TRIGGER trg_payment_allocations_after_insert
AFTER INSERT ON payment_allocations
FOR EACH ROW
BEGIN
    UPDATE penalties
       SET paid_amount = (SELECT COALESCE(SUM(allocated_amount), 0.00) FROM payment_allocations WHERE penalty_id = NEW.penalty_id),
           status = CASE
               WHEN paid_amount + waived_amount >= assessed_amount THEN 'Paid'
               WHEN paid_amount > 0 THEN 'PartiallyPaid'
               ELSE 'Open'
           END
     WHERE penalty_id = NEW.penalty_id;
END$$

CREATE TRIGGER trg_payment_allocations_after_update
AFTER UPDATE ON payment_allocations
FOR EACH ROW
BEGIN
    UPDATE penalties
       SET paid_amount = (SELECT COALESCE(SUM(allocated_amount), 0.00) FROM payment_allocations WHERE penalty_id = OLD.penalty_id),
           status = CASE
               WHEN paid_amount + waived_amount >= assessed_amount THEN 'Paid'
               WHEN paid_amount > 0 THEN 'PartiallyPaid'
               ELSE 'Open'
           END
     WHERE penalty_id = OLD.penalty_id;

    UPDATE penalties
       SET paid_amount = (SELECT COALESCE(SUM(allocated_amount), 0.00) FROM payment_allocations WHERE penalty_id = NEW.penalty_id),
           status = CASE
               WHEN paid_amount + waived_amount >= assessed_amount THEN 'Paid'
               WHEN paid_amount > 0 THEN 'PartiallyPaid'
               ELSE 'Open'
           END
     WHERE penalty_id = NEW.penalty_id;
END$$

CREATE TRIGGER trg_payment_allocations_after_delete
AFTER DELETE ON payment_allocations
FOR EACH ROW
BEGIN
    UPDATE penalties
       SET paid_amount = (SELECT COALESCE(SUM(allocated_amount), 0.00) FROM payment_allocations WHERE penalty_id = OLD.penalty_id),
           status = CASE
               WHEN paid_amount + waived_amount >= assessed_amount THEN 'Paid'
               WHEN paid_amount > 0 THEN 'PartiallyPaid'
               ELSE 'Open'
           END
     WHERE penalty_id = OLD.penalty_id;
END$$

DELIMITER ;

-- Historical transaction protection is provided by RESTRICT foreign keys.
-- Application code should use status changes or deactivation instead of deleting referenced records.
-- A physical copy cannot have multiple Active or Overdue loans because of uq_loans_one_active_copy.
-- Payment allocation limits are enforced by the payment allocation triggers above.
