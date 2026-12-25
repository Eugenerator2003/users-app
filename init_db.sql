drop database if exists users_app;
create database users_app;
use users_app;
create table users(
	id int auto_increment primary key,
    name nvarchar(50) not null,
    email nvarchar(50) not null unique,
    last_login datetime, 
    password_hash nvarchar(256) not null,
    is_verified bit,
    is_blocked bit
);

create table verification_tokens(
	id int auto_increment primary key,
    user_id int not null,
    token BINARY(16) not null,
    expires datetime not null,
    foreign key (user_id) references users(id) on delete cascade
);

create table forgot_password_tokens(
	id int auto_increment primary key,
    user_id int not null,
    token BINARY(16) not null,
    expires datetime not null,
    foreign key (user_id) references users(id) on delete cascade
);

-- show index from users;
