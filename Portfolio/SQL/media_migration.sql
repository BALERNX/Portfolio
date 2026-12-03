-- Run ONCE in the Supabase SQL Editor.
-- 1) Allow images uploaded to this site (stored as /uploads/images/<file>) besides http(s) URLs.
ALTER TABLE portfolio.project_image DROP CONSTRAINT ck_project_image_url;
ALTER TABLE portfolio.project_image
    ADD CONSTRAINT ck_project_image_url
    CHECK (url ~* '^https?://' OR url ~ https://cars.bonhams.com/_next/image.jpg?url=https%3A%2F%2Fimg2.bonhams.com%2Fimage%3Fsrc%3DImages%2Flive%2F2026-04%2F07%2F25837311-3-129.jpg&w=2400&q=75);

-- 2) A separate column for an uploaded video file (video_url stays YouTube-only).
ALTER TABLE portfolio.project ADD COLUMN video_file_url VARCHAR(500);
ALTER TABLE portfolio.project
    ADD CONSTRAINT ck_project_video_file_url
    CHECK (video_file_url IS NULL OR video_file_url ~ https://www.youtube.com/watch?v=G_FfByX4QBI);