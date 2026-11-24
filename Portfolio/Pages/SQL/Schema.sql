-- Portfolio schema (PostgreSQL / Supabase). Run in the Supabase SQL editor.
create schema if not exists portfolio;

create table portfolio.course (
    course_id   integer generated always as identity,
    code        varchar(15)  not null,
    title       varchar(120) not null,
    term        varchar(30),
    description varchar(1000),
    constraint pk_course primary key (course_id),
    constraint uq_course_code unique (code),
    constraint ck_course_code_format check (code ~ '^[A-Z]{2,8} ?[0-9]{1,4}[A-Z]?$'),
    constraint ck_course_title_notblank check (length(btrim(title)) > 0)
);

create table portfolio.project (
    project_id     integer generated always as identity,
    course_id      integer      not null,
    title          varchar(120) not null,
    summary        varchar(1000),
    video_url      varchar(200),
    year_completed smallint     not null,
    due_date       date,
    status         varchar(20)  not null default 'Not started',
    constraint pk_project primary key (project_id),
    -- RESTRICT: a course that still has projects cannot be deleted (23503)
    constraint fk_project_course foreign key (course_id)
        references portfolio.course (course_id) on delete restrict,
    constraint uq_project_course_title unique (course_id, title),
    constraint ck_project_year check (year_completed between 2015 and 2100),
    constraint ck_project_status check (status in ('Not started', 'In progress', 'Done')),
    constraint ck_project_video_url check (video_url is null or video_url ~
        '(?i)^https?://(www\.)?(youtube\.com/(watch\?v=|shorts/)|youtu\.be/)[A-Za-z0-9_\-]{11}\S*$')
);

create table portfolio.project_image (
    image_id   integer generated always as identity,
    project_id integer      not null,
    url        varchar(500) not null,
    sort_order smallint     not null default 0,
    constraint pk_project_image primary key (image_id),
    -- CASCADE: deleting a project deletes its images
    constraint fk_image_project foreign key (project_id)
        references portfolio.project (project_id) on delete cascade,
    constraint uq_image_project_url unique (project_id, url),
    constraint ck_image_sort check (sort_order >= 0),
    constraint ck_image_url check (url ~ '(?i)^https?://\S+\.(png|jpe?g|gif|webp|svg)(\?\S*)?$')
);

create index ix_project_course on portfolio.project (course_id);
create index ix_image_project on portfolio.project_image (project_id);