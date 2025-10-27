create database projeto_login;

use projeto_login;

drop table if exists usuarios;

create table usuarios(
id int primary key identity,
nome varchar(50),
usuario varchar(150),
senha varchar(50),
tipo varchar(5),
ativo bit default 1
);

insert into usuarios(nome, usuario, senha, tipo) values 
('anderson', 'anderson', 'senha','admin'),
('usuario de teste', 'teste', 'senha','user');

select * from usuarios;
