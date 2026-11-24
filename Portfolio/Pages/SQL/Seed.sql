insert into portfolio.course (code, title, term, description) values
 ('PROGIT1', 'Programming 1', '2025 Term 1', 'Introduction to programming and problem solving.'),
 ('DBMWEB1', 'Database Management and Web Systems', '2026 Term 1', 'Relational design, PostgreSQL and ASP.NET Core MVC.');

insert into portfolio.project (course_id, title, summary, video_url, year_completed, due_date, status) values
 ((select course_id from portfolio.course where code = 'PROGIT1'), 'Grade Calculator',
  'A console app that computes weighted grades.', null, 2025, null, 'Done'),
 ((select course_id from portfolio.course where code = 'DBMWEB1'), 'Library System',
  'Borrowing and returning books with transactions.', 'https://www.youtube.com/watch?v=aqz-KE-bpKQ', 2026, null, 'Done'),
 ((select course_id from portfolio.course where code = 'DBMWEB1'), 'This Portfolio',
  'My courses and projects, with a viewer and an editor side.', null, 2026, current_date + 7, 'In progress');

insert into portfolio.project_image (project_id, url, sort_order) values
 ((select project_id from portfolio.project where title = 'Grade Calculator'), 'https://placehold.co/800x450.png?text=Grade+1', 0),
 ((select project_id from portfolio.project where title = 'Grade Calculator'), 'https://placehold.co/800x450.png?text=Grade+2', 1),
 ((select project_id from portfolio.project where title = 'Library System'),   'https://placehold.co/800x450.png?text=Library', 0),
 ((select project_id from portfolio.project where title = 'This Portfolio'),   'https://placehold.co/800x450.png?text=Portfolio+1', 0),
 ((select project_id from portfolio.project where title = 'This Portfolio'),   'https://placehold.co/800x450.png?text=Portfolio+2', 1);