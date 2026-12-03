
-- ==========================================
-- SAMPLE COURSES
-- ==========================================

INSERT INTO portfolio.course
    (code, title, term, description)
VALUES
    ('DBMS', 'Database Management Systems',
     '1st Semester SY 2026-2027',
     'Learning database design, SQL, and database management.'),

    ('WEBDEV', 'Web Development',
     '1st Semester SY 2026-2027',
     'Developing websites using ASP.NET Core MVC.'),

    ('SYSADM', 'Systems Administration',
     '1st Semester SY 2026-2027',
     'Managing Windows Server and enterprise services.'),

    ('NETWORK', 'Computer Networking',
     '1st Semester SY 2026-2027',
     'Learning network configuration and administration.');

-- ==========================================
-- SAMPLE PROJECTS
-- ==========================================

INSERT INTO portfolio.project
    (course_id, title, summary, year_completed,
     status, due_date, video_url)
VALUES
    (
        (SELECT course_id FROM portfolio.course
         WHERE code = 'DBMS'),
        'Library Management System',
        'A database-driven library management application.',
        2026,
        'Done',
        NULL,
        NULL
    ),
    (
        (SELECT course_id FROM portfolio.course
         WHERE code = 'WEBDEV'),
        'Personal Portfolio Website',
        'A personal website built using ASP.NET Core MVC.',
        2026,
        'In progress',
        '2026-12-15',
        NULL
    ),
    (
        (SELECT course_id FROM portfolio.course
         WHERE code = 'SYSADM'),
        'Enterprise Web Server Deployment',
        'A Windows Server intranet deployment project.',
        2026,
        'Done',
        NULL,
        NULL
    ),
    (
        (SELECT course_id FROM portfolio.course
         WHERE code = 'NETWORK'),
        'Network Configuration Laboratory',
        'A network topology configured using GNS3.',
        2026,
        'Done',
        NULL,
        NULL
    );

-- ==========================================
-- SAMPLE PROJECT IMAGES
-- Replace these example URLs with your
-- actual public image URLs.
-- ==========================================

INSERT INTO portfolio.project_image
    (project_id, url, sort_order)
VALUES
    (
        (SELECT project_id FROM portfolio.project
         WHERE title = 'Library Management System'),
        'https://placehold.co/800x450/png?text=Library+System',
        1
    ),
    (
        (SELECT project_id FROM portfolio.project
         WHERE title = 'Personal Portfolio Website'),
        'https://placehold.co/800x450/png?text=Portfolio+Website',
        1
    ),
    (
        (SELECT project_id FROM portfolio.project
         WHERE title = 'Enterprise Web Server Deployment'),
        'https://placehold.co/800x450/png?text=Web+Server',
        1
    );

-- ==========================================
-- VERIFY INSERTED RECORDS
-- ==========================================

SELECT * FROM portfolio.course;

SELECT * FROM portfolio.project;

SELECT * FROM portfolio.project_image;
