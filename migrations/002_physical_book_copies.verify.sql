-- Read-only smoke checks for migration 002 and the physical-copy feature.
USE bonga_lms;

SELECT 'book_copies table' AS check_name,
       IF(COUNT(*) = 1, 'PASS', 'FAIL') AS result
FROM information_schema.tables
WHERE table_schema = DATABASE() AND table_name = 'book_copies';

SELECT 'copy numbers unique' AS check_name,
       IF(COUNT(*) = COUNT(DISTINCT accession_number), 'PASS', 'FAIL') AS result
FROM book_copies;

SELECT 'active copies are borrowable' AS check_name,
       IF(COUNT(*) = 0, 'PASS', 'FAIL') AS result
FROM book_copies
WHERE availability_status = 'Available'
  AND condition_code NOT IN ('Good', 'Fair');

SELECT 'active loans use borrowed copies' AS check_name,
       IF(COUNT(*) = 0, 'PASS', 'FAIL') AS result
FROM loans l
INNER JOIN book_copies bc ON bc.book_copy_id = l.book_copy_id
WHERE l.status IN ('Active', 'Overdue')
  AND bc.availability_status <> 'Borrowed';

SELECT 'returned copies are not left borrowed' AS check_name,
       IF(COUNT(*) = 0, 'PASS', 'FAIL') AS result
FROM returns r
INNER JOIN loans l ON l.loan_id = r.loan_id
INNER JOIN book_copies bc ON bc.book_copy_id = l.book_copy_id
WHERE l.status IN ('Returned', 'Lost')
  AND bc.availability_status = 'Borrowed';
