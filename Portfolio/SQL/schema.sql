
CREATE SCHEMA IF NOT EXISTS portfolio;

-- ==========================================
-- TABLE 1: COURSE
-- ==========================================

CREATE TABLE portfolio.course
(
    course_id BIGINT GENERATED ALWAYS AS IDENTITY,

    code VARCHAR(20) NOT NULL,
    title VARCHAR(120) NOT NULL,
    term VARCHAR(50) NOT NULL,
    description TEXT,

    CONSTRAINT pk_course
        PRIMARY KEY (course_id),

    CONSTRAINT uq_course_code
        UNIQUE (code),

    CONSTRAINT ck_course_code_not_empty
        CHECK (length(trim(code)) > 0),

    CONSTRAINT ck_course_title_not_empty
        CHECK (length(trim(title)) > 0)
);

-- ==========================================
-- TABLE 2: PROJECT
-- ==========================================

CREATE TABLE portfolio.project
(
    project_id BIGINT GENERATED ALWAYS AS IDENTITY,

    course_id BIGINT NOT NULL,
    title VARCHAR(150) NOT NULL,
    summary TEXT,
    year_completed INTEGER NOT NULL,
    status VARCHAR(20) NOT NULL DEFAULT 'Done',
    due_date DATE,
    video_url VARCHAR(500),

    CONSTRAINT pk_project
        PRIMARY KEY (project_id),

    CONSTRAINT fk_project_course
        FOREIGN KEY (course_id)
        REFERENCES portfolio.course(course_id)
        ON DELETE RESTRICT,

    CONSTRAINT ck_project_title_not_empty
        CHECK (length(trim(title)) > 0),

    CONSTRAINT ck_project_year
        CHECK (year_completed BETWEEN 2000 AND 2100),

    CONSTRAINT ck_project_status
        CHECK (status IN ('Done', 'In progress', 'Planned')),

    CONSTRAINT ck_project_video_url
        CHECK (
            video_url IS NULL
            OR video_url ~* '^https?://(www\.)?(youtube\.com|youtu\.be)/'
        )
);

-- ==========================================
-- TABLE 3: PROJECT_IMAGE
-- ==========================================

CREATE TABLE portfolio.project_image
(
    image_id BIGINT GENERATED ALWAYS AS IDENTITY,

    project_id BIGINT NOT NULL,
    url VARCHAR(500) NOT NULL,
    sort_order SMALLINT NOT NULL DEFAULT 0,

    CONSTRAINT pk_project_image
        PRIMARY KEY (image_id),

    CONSTRAINT fk_project_image_project
        FOREIGN KEY (project_id)
        REFERENCES portfolio.project(project_id)
        ON DELETE CASCADE,

    CONSTRAINT uq_project_image_url
        UNIQUE (project_id, url),

    CONSTRAINT ck_project_image_url
        CHECK (url ~* '^https?://'),

    CONSTRAINT ck_project_image_sort
        CHECK (sort_order >= 0)
);

-- ==========================================
-- INDEXES
-- ==========================================

CREATE INDEX ix_project_course_id
    ON portfolio.project(course_id);

CREATE INDEX ix_project_image_project_id
    ON portfolio.project_image(project_id);

-- ==========================================
-- END OF SCHEMA
-- ==========================================
